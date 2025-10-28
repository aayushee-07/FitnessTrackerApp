using Microsoft.AspNetCore.Mvc;
using _fitnesstrackerApp441.Data;
using Microsoft.EntityFrameworkCore;

namespace _fitnesstrackerApp441.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalActivities = await _context.Activities.CountAsync();
            ViewBag.TotalDuration = await _context.Activities.SumAsync(a => (int?)a.Duration) ?? 0;

            ViewBag.Recent = await _context.Activities
                .OrderByDescending(a => a.Date)
                .Take(5)
                .ToListAsync();

            return View();
        }

        // For Chart: male vs female activity count
        [HttpGet]
        public async Task<IActionResult> GenderStats()
        {
            var data = await _context.Activities
                .GroupBy(a => a.Category)
                .Select(g => new { category = g.Key, count = g.Count() })
                .ToListAsync();

            return Json(data);
        }
    }
}
