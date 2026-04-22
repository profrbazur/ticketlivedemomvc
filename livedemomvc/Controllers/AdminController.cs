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
                model.Employees = await _context.Employees.OrderBy(e => e.Id).ToListAsync();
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
        public async Task<IActionResult> Tickets(
            string searchTerm = "",
            string filterCategory = "",
            string filterPriority = "",
            string filterStatus = "",
            string filterAssignedTo = "")
        {
            ViewBag.UserInfo = "Welcome, Admin";

            var viewModel = new TicketManagementViewModel
            {
                SearchTerm = searchTerm,
                FilterCategory = filterCategory,
                FilterPriority = filterPriority,
                FilterStatus = filterStatus,
                FilterAssignedTo = filterAssignedTo
            };

            viewModel = await BuildTicketViewModelAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTicket(TicketManagementViewModel model)
        {
            await ValidateTicketEmployeeNamesAsync(model);

            if (!ModelState.IsValid)
            {
                ViewBag.UserInfo = "Welcome, Admin";
                var viewModel = await BuildTicketViewModelAsync(model);
                ViewBag.OpenAddTicketModal = true;
                return View("Tickets", viewModel);
            }

            var ticket = new Ticket
            {
                TicketNumber = model.TicketNumber,
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                Priority = model.Priority,
                RequestedBy = model.RequestedBy,
                AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo) ? "Unassigned" : model.AssignedTo,
                Status = model.Status,
                DateCreated = model.DateCreated,
                DateUpdated = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket added successfully.";
            return RedirectToAction("Tickets");
        }

        [HttpGet]
        public async Task<IActionResult> EditTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return RedirectToAction("Tickets");
            }

            ViewBag.UserInfo = "Welcome, Admin";

            var viewModel = new TicketManagementViewModel
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Title = ticket.Title,
                Description = ticket.Description,
                Category = ticket.Category,
                Priority = ticket.Priority,
                RequestedBy = ticket.RequestedBy,
                AssignedTo = ticket.AssignedTo,
                Status = ticket.Status,
                DateCreated = ticket.DateCreated
            };

            viewModel = await BuildTicketViewModelAsync(viewModel);

            ViewBag.OpenEditTicketModal = true;
            return View("Tickets", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTicket(TicketManagementViewModel model)
        {
            await ValidateTicketEmployeeNamesAsync(model);

            if (!ModelState.IsValid || model.Id == null)
            {
                ViewBag.UserInfo = "Welcome, Admin";
                var viewModel = await BuildTicketViewModelAsync(model);
                ViewBag.OpenEditTicketModal = true;
                return View("Tickets", viewModel);
            }

            var ticket = await _context.Tickets.FindAsync(model.Id.Value);

            if (ticket == null)
            {
                return RedirectToAction("Tickets");
            }

            ticket.TicketNumber = model.TicketNumber;
            ticket.Title = model.Title;
            ticket.Description = model.Description;
            ticket.Category = model.Category;
            ticket.Priority = model.Priority;
            ticket.RequestedBy = model.RequestedBy;
            ticket.AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo) ? "Unassigned" : model.AssignedTo;
            ticket.Status = model.Status;
            ticket.DateCreated = model.DateCreated;
            ticket.DateUpdated = DateTime.Now;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket updated successfully.";
            return RedirectToAction("Tickets");
        }

        [HttpGet]
        public async Task<IActionResult> AssignTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return RedirectToAction("Tickets");
            }

            ViewBag.UserInfo = "Welcome, Admin";

            var viewModel = new TicketManagementViewModel
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Title = ticket.Title,
                Description = ticket.Description,
                Category = ticket.Category,
                Priority = ticket.Priority,
                RequestedBy = ticket.RequestedBy,
                AssignedTo = ticket.AssignedTo,
                Status = ticket.Status,
                DateCreated = ticket.DateCreated
            };

            viewModel = await BuildTicketViewModelAsync(viewModel);

            ViewBag.OpenAssignTicketModal = true;
            return View("Tickets", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAssignedTicket(TicketManagementViewModel model)
        {
            await ValidateAssignedEmployeeOnlyAsync(model);

            if (!ModelState.IsValid || model.Id == null)
            {
                ViewBag.UserInfo = "Welcome, Admin";
                var viewModel = await BuildTicketViewModelAsync(model);
                ViewBag.OpenAssignTicketModal = true;
                return View("Tickets", viewModel);
            }

            var ticket = await _context.Tickets.FindAsync(model.Id.Value);

            if (ticket == null)
            {
                return RedirectToAction("Tickets");
            }

            ticket.AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo) ? "Unassigned" : model.AssignedTo;
            ticket.Status = model.Status;
            ticket.DateUpdated = DateTime.Now;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket assigned successfully.";
            return RedirectToAction("Tickets");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Ticket deleted successfully.";
            }

            return RedirectToAction("Tickets");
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

        private async Task<TicketManagementViewModel> BuildTicketViewModelAsync(TicketManagementViewModel? model = null)
        {
            var viewModel = model ?? new TicketManagementViewModel();

            var ticketQuery = _context.Tickets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(viewModel.SearchTerm))
            {
                var search = viewModel.SearchTerm.Trim();

                ticketQuery = ticketQuery.Where(t =>
                    t.TicketNumber.Contains(search) ||
                    t.Title.Contains(search) ||
                    t.Description.Contains(search) ||
                    t.RequestedBy.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(viewModel.FilterCategory))
            {
                ticketQuery = ticketQuery.Where(t => t.Category == viewModel.FilterCategory);
            }

            if (!string.IsNullOrWhiteSpace(viewModel.FilterPriority))
            {
                ticketQuery = ticketQuery.Where(t => t.Priority == viewModel.FilterPriority);
            }

            if (!string.IsNullOrWhiteSpace(viewModel.FilterStatus))
            {
                ticketQuery = ticketQuery.Where(t => t.Status == viewModel.FilterStatus);
            }

            if (!string.IsNullOrWhiteSpace(viewModel.FilterAssignedTo))
            {
                ticketQuery = ticketQuery.Where(t => t.AssignedTo == viewModel.FilterAssignedTo);
            }

            viewModel.Tickets = await ticketQuery
                .OrderByDescending(t => t.DateCreated)
                .ThenByDescending(t => t.Id)
                .ToListAsync();

            viewModel.EmployeeOptions = await _context.Employees
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .ToListAsync();

            return viewModel;
        }

        private async Task ValidateTicketEmployeeNamesAsync(TicketManagementViewModel model)
        {
            var validEmployeeNames = await _context.Employees
                .Select(e => e.FullName)
                .ToListAsync();

            if (string.IsNullOrWhiteSpace(model.RequestedBy) || !validEmployeeNames.Contains(model.RequestedBy))
            {
                ModelState.AddModelError(nameof(model.RequestedBy), "Requested By must be a valid employee.");
            }

            if (!string.IsNullOrWhiteSpace(model.AssignedTo) &&
                model.AssignedTo != "Unassigned" &&
                !validEmployeeNames.Contains(model.AssignedTo))
            {
                ModelState.AddModelError(nameof(model.AssignedTo), "Assigned To must be a valid employee or Unassigned.");
            }
        }

        private async Task ValidateAssignedEmployeeOnlyAsync(TicketManagementViewModel model)
        {
            var validEmployeeNames = await _context.Employees
                .Select(e => e.FullName)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(model.AssignedTo) &&
                model.AssignedTo != "Unassigned" &&
                !validEmployeeNames.Contains(model.AssignedTo))
            {
                ModelState.AddModelError(nameof(model.AssignedTo), "Assigned To must be a valid employee or Unassigned.");
            }
        }
    }
}