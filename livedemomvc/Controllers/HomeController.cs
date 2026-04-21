using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View("Login");
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}

