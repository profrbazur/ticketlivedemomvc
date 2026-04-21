using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}

