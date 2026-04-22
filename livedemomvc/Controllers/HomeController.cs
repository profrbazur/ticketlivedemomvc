using System.Security.Claims;
using livedemomvc.Data;
using livedemomvc.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace livedemomvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToRoleDashboard(User.FindFirst(ClaimTypes.Role)?.Value);
            }

            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Please complete both username and password.";
                return View(model);
            }

            var username = model.Username.Trim();
            var password = model.Password;

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e =>
                    e.Username == username &&
                    e.Password == password &&
                    e.Status == "Active");

            if (employee == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password, or the account is inactive.";
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.FullName),
                new Claim("Username", employee.Username),
                new Claim("EmployeeCode", employee.EmployeeCode),
                new Claim("Department", employee.Department),
                new Claim("JobRole", employee.Role),
                new Claim(ClaimTypes.Role, employee.LoginRole)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            return RedirectToRoleDashboard(employee.LoginRole);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectToRoleDashboard(string? loginRole)
        {
            return loginRole switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Manager" => RedirectToAction("Dashboard", "Manager"),
                "Employee" => RedirectToAction("Dashboard", "Employee"),
                _ => RedirectToAction("Login")
            };
        }
    }
}