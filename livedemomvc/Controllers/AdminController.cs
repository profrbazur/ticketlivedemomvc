using livedemomvc.Data;
using livedemomvc.Models;
using livedemomvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace livedemomvc.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            ViewBag.UserInfo = "Welcome, Admin";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Employee()
        {
            ViewBag.UserInfo = "Welcome, Admin";

            var viewModel = new EmployeeManagementViewModel
            {
                Employees = await _context.Employees
                    .OrderBy(e => e.Id)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(EmployeeManagementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UserInfo = "Welcome, Admin";
                model.Employees = await _context.Employees
                    .OrderBy(e => e.Id)
                    .ToListAsync();

                ViewBag.OpenAddModal = true;
                return View("Employee", model);
            }

            var employee = new Employee
            {
                EmployeeCode = model.EmployeeCode,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Department = model.Department,
                Role = model.Role,
                Status = model.Status
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Employee added successfully.";
            return RedirectToAction("Employee");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee deleted successfully.";
            }

            return RedirectToAction("Employee");
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return RedirectToAction("Employee");
            }

            ViewBag.UserInfo = "Welcome, Admin";

            var viewModel = new EmployeeManagementViewModel
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Role = employee.Role,
                Status = employee.Status,
                Employees = await _context.Employees.OrderBy(e => e.Id).ToListAsync()
            };

            ViewBag.OpenEditModal = true;
            return View("Employee", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateEmployee(EmployeeManagementViewModel model)
        {
            if (!ModelState.IsValid || model.Id == null)
            {
                ViewBag.UserInfo = "Welcome, Admin";
                model.Employees = await _context.Employees
                    .OrderBy(e => e.Id)
                    .ToListAsync();

                ViewBag.OpenEditModal = true;
                return View("Employee", model);
            }

            var employee = await _context.Employees.FindAsync(model.Id.Value);

            if (employee == null)
            {
                return RedirectToAction("Employee");
            }

            employee.EmployeeCode = model.EmployeeCode;
            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.Email = model.Email;
            employee.Department = model.Department;
            employee.Role = model.Role;
            employee.Status = model.Status;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Employee updated successfully.";
            return RedirectToAction("Employee");
        }

        public IActionResult Tickets()
        {
            ViewBag.UserInfo = "Welcome, Admin";
            return View();
        }

        public IActionResult SystemSettings()
        {
            ViewBag.UserInfo = "Welcome, Admin";
            return View();
        }

        public IActionResult Reports()
        {
            ViewBag.UserInfo = "Welcome, Admin";
            return View();
        }
    }
}