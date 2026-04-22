using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";
            return View();
        }
    }
}