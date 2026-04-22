using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";
            return View();
        }
    }
}