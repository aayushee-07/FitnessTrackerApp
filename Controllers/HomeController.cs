using Microsoft.AspNetCore.Mvc;

namespace _fitnesstrackerApp441.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
