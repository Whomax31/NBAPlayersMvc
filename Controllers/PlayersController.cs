using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NBAPlayersMvc.Data;
using NBAPlayersMvc.Models;

namespace NBAPlayersMvc.Controllers
{
    public class PlayersController : Controller
    {
        private readonly AppDbContext _context;

        public PlayersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string team, string position, string sortOrder)
        {
            var playersQuery = _context.Players
                .Include(p => p.Team)
                .Include(p => p.Position)
                .AsQueryable();

            if (!string.IsNullOrEmpty(team))
            {
                playersQuery = playersQuery
                    .Where(p => p.Team != null && p.Team.Name.Contains(team));
            }

            if (!string.IsNullOrEmpty(position))
            {
                playersQuery = playersQuery
                    .Where(p => p.Position != null && p.Position.Name.Contains(position));
            }

            playersQuery = sortOrder switch
            {
                "age_asc" => playersQuery.OrderBy(p => p.Age),
                "age_desc" => playersQuery.OrderByDescending(p => p.Age),
                "name_desc" => playersQuery.OrderByDescending(p => p.Name),
                _ => playersQuery.OrderBy(p => p.Name)
            };

            ViewBag.Team = team;
            ViewBag.Position = position;
            ViewBag.SortOrder = sortOrder;

            return View(playersQuery.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Player player)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(player);
            }

            _context.Players.Add(player);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var player = _context.Players.FirstOrDefault(p => p.Id == id);
            if (player == null)
                return NotFound();

            LoadDropdowns();
            return View(player);
        }

        [HttpPost]
        public IActionResult Edit(Player player)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(player);
            }

            _context.Players.Update(player);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var player = _context.Players
                .Include(p => p.Team)
                .Include(p => p.Position)
                .FirstOrDefault(p => p.Id == id);

            if (player == null)
                return NotFound();

            return View(player);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var player = _context.Players.FirstOrDefault(p => p.Id == id);
            if (player == null)
                return NotFound();

            _context.Players.Remove(player);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Teams = new SelectList(_context.Teams.ToList(), "Id", "Name");
            ViewBag.Positions = new SelectList(_context.Positions.ToList(), "Id", "Name");
        }
    }
}