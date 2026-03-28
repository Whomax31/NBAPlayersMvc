using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NBAPlayersMvc.Data;

namespace NBAPlayersMvc.Controllers
{
    public class PositionsController : Controller
    {
        private readonly AppDbContext _context;

        public PositionsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var positions = _context.Positions
                .Include(p => p.Players)
                .OrderBy(p => p.Name)
                .ToList();

            return View(positions);
        }
    }
}