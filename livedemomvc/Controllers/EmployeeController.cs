using Microsoft.AspNetCore.Mvc;

namespace livedemomvc.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}

