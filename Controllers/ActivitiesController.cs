using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _fitnesstrackerApp441.Data;
using _fitnesstrackerApp441.Models;
using System.Linq;
using System.Threading.Tasks;

namespace _fitnesstrackerApp441.Controllers
{
    public class ActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Index with search + category filter
        public async Task<IActionResult> Index(string searchString, string category)
        {
            // Base query
            var activities = from a in _context.Activities
                             select a;

            // ✅ Filter by category
            if (!string.IsNullOrEmpty(category))
            {
                activities = activities.Where(a => a.Category == category);
            }

            // ✅ Search by name
            if (!string.IsNullOrEmpty(searchString))
            {
                activities = activities.Where(a => a.Name.Contains(searchString));
            }

            // ✅ Sort by date (latest first)
            activities = activities.OrderByDescending(a => a.Date);

            // ✅ Pass categories to dropdown (Male/Female)
            ViewBag.Categories = new List<string> { "Male", "Female" };

            return View(await activities.ToListAsync());
        }

        // ✅ Create (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ✅ Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Category,Age,Duration,Date")] Activity activity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(activity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(activity);
        }

        // ✅ Edit (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null) return NotFound();
            return View(activity);
        }

        // ✅ Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Category,Age,Duration,Date")] Activity activity)
        {
            if (id != activity.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(activity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Activities.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(activity);
        }

        // ✅ Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var activity = await _context.Activities.FirstOrDefaultAsync(m => m.Id == id);
            if (activity == null) return NotFound();
            return View(activity);
        }

        // ✅ Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var activity = await _context.Activities.FirstOrDefaultAsync(m => m.Id == id);
            if (activity == null) return NotFound();
            return View(activity);
        }

        // ✅ Confirm Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity != null)
            {
                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
