using Microsoft.AspNetCore.Mvc;
using livedemomvc.ViewModels;

namespace livedemomvc.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login", new LoginViewModel());
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Username))
            {
                ViewBag.ErrorMessage = "Please enter a username.";
                return View(model);
            }

            string username = model.Username.Trim().ToLower();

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
            return View(model);
        }
    }
}
