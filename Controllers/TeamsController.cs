using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NBAPlayersMvc.Data;

namespace NBAPlayersMvc.Controllers
{
    public class TeamsController : Controller
    {
        private readonly AppDbContext _context;

        public TeamsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var teams = _context.Teams
                .Include(t => t.Players)
                .OrderBy(t => t.Name)
                .ToList();

            return View(teams);
        }
    }
}