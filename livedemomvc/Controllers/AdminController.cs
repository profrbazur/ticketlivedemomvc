using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Tickets()
        {
            return View();
        }

        public IActionResult Employee()
        {
            return View();
        }

        public IActionResult SystemSettings()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

    }
}

