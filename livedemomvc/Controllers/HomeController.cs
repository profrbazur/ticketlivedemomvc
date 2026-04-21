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

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.ErrorMessage = "Please enter a username.";
                return View();
            }

            username = username.Trim().ToLower();

            if (username == "admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else if (username == "employee")
            {
                return RedirectToAction("Dashboard", "Employee");
            }
            else if (username == "manager")
            {
                return RedirectToAction("Dashboard", "Manager");
            }

            ViewBag.ErrorMessage = "Invalid demo username. Use admin, employee, or manager.";
            return View();
        }
    }
}
