using Microsoft.AspNetCore.Mvc;
using NBAPlayersMvc.Data;
using NBAPlayersMvc.Models;

namespace NBAPlayersMvc.Controllers
{
    public class PlayersController : Controller
    {
        public IActionResult Index(string team, string position, string sortOrder)
        {
            var players = PlayersRepository.GetAll();

            // ФІЛЬТРАЦІЯ
            if (!string.IsNullOrEmpty(team))
            {
                players = players
                    .Where(p => p.Team.Contains(team, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(position))
            {
                players = players
                    .Where(p => p.Position.Contains(position, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // СОРТУВАННЯ
            players = sortOrder switch
            {
                "age_asc" => players.OrderBy(p => p.Age).ToList(),
                "age_desc" => players.OrderByDescending(p => p.Age).ToList(),
                "name_desc" => players.OrderByDescending(p => p.Name).ToList(),
                _ => players.OrderBy(p => p.Name).ToList() 
            };

            ViewBag.Team = team;
            ViewBag.Position = position;
            ViewBag.SortOrder = sortOrder;

            return View(players);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Player player)
        {
            if (!ModelState.IsValid)
                return View(player);

            PlayersRepository.Add(player);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var player = PlayersRepository.GetById(id);
            if (player == null)
                return NotFound();

            return View(player);
        }

        [HttpPost]
        public IActionResult Edit(Player player)
        {
            if (!ModelState.IsValid)
                return View(player);

            PlayersRepository.Update(player);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var player = PlayersRepository.GetById(id);
            if (player == null)
                return NotFound();

            return View(player);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            PlayersRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

