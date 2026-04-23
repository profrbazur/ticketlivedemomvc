using System.Security.Claims;
using livedemomvc.Data;
using livedemomvc.Models;
using livedemomvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace livedemomvc.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            var currentUserFullName = User.Identity?.Name ?? string.Empty;

            var myTicketsQuery = _context.Tickets
                .Where(t => t.RequestedBy == currentUserFullName);

            var assignedToMeQuery = _context.Tickets
                .Where(t => t.AssignedTo == currentUserFullName);

            ViewBag.MyTotalTickets = await myTicketsQuery.CountAsync();
            ViewBag.MyOpenTickets = await myTicketsQuery.CountAsync(t => t.Status == "Open");
            ViewBag.MyInProgressTickets = await myTicketsQuery.CountAsync(t => t.Status == "In Progress");
            ViewBag.MyResolvedTickets = await myTicketsQuery.CountAsync(t => t.Status == "Resolved");
            ViewBag.MyUnassignedTickets = await myTicketsQuery.CountAsync(t => t.AssignedTo == "Unassigned");

            ViewBag.AssignedToMeTotal = await assignedToMeQuery.CountAsync();
            ViewBag.AssignedToMeOpen = await assignedToMeQuery.CountAsync(t => t.Status == "Open");
            ViewBag.AssignedToMeInProgress = await assignedToMeQuery.CountAsync(t => t.Status == "In Progress");
            ViewBag.AssignedToMeResolved = await assignedToMeQuery.CountAsync(t => t.Status == "Resolved");

            ViewBag.RecentMyTickets = await myTicketsQuery
                .OrderByDescending(t => t.DateCreated)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentAssignedTickets = await assignedToMeQuery
                .OrderByDescending(t => t.DateCreated)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToListAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MyTickets(
            string searchTerm = "",
            string filterStatus = "",
            string filterAssignedTo = "")
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            var currentUserFullName = User.Identity?.Name ?? string.Empty;

            var query = _context.Tickets
                .Where(t => t.RequestedBy == currentUserFullName)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.TicketNumber.ToLower().Contains(search) ||
                    t.Title.ToLower().Contains(search) ||
                    t.Description.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filterStatus))
            {
                query = query.Where(t => t.Status == filterStatus);
            }

            if (!string.IsNullOrWhiteSpace(filterAssignedTo))
            {
                query = query.Where(t => t.AssignedTo == filterAssignedTo);
            }

            var viewModel = new TicketManagementViewModel
            {
                SearchTerm = searchTerm,
                FilterStatus = filterStatus,
                FilterAssignedTo = filterAssignedTo,
                Tickets = await query
                    .OrderByDescending(t => t.DateCreated)
                    .ThenByDescending(t => t.Id)
                    .ToListAsync(),
                EmployeeOptions = await _context.Employees
                    .OrderBy(e => e.FirstName)
                    .ThenBy(e => e.LastName)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMyTicket(TicketManagementViewModel model)
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            ModelState.Remove(nameof(TicketManagementViewModel.TicketNumber));
            ModelState.Remove(nameof(TicketManagementViewModel.RequestedBy));
            ModelState.Remove(nameof(TicketManagementViewModel.AssignedTo));
            ModelState.Remove(nameof(TicketManagementViewModel.Status));
            ModelState.Remove(nameof(TicketManagementViewModel.DateCreated));
            ModelState.Remove(nameof(TicketManagementViewModel.SearchTerm));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterCategory));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterPriority));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterStatus));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterAssignedTo));
            ModelState.Remove(nameof(TicketManagementViewModel.Tickets));
            ModelState.Remove(nameof(TicketManagementViewModel.EmployeeOptions));

            if (!ModelState.IsValid)
            {
                var currentUserFullName = User.Identity?.Name ?? string.Empty;

                var query = _context.Tickets
                    .Where(t => t.RequestedBy == currentUserFullName)
                    .AsQueryable();

                var viewModel = new TicketManagementViewModel
                {
                    Title = model.Title,
                    Description = model.Description,
                    Category = model.Category,
                    Priority = model.Priority,
                    Tickets = await query
                        .OrderByDescending(t => t.DateCreated)
                        .ThenByDescending(t => t.Id)
                        .ToListAsync(),
                    EmployeeOptions = await _context.Employees
                        .OrderBy(e => e.FirstName)
                        .ThenBy(e => e.LastName)
                        .ToListAsync()
                };

                ViewBag.OpenCreateModal = true;
                return View("MyTickets", viewModel);
            }

            var ticket = new Ticket
            {
                TicketNumber = $"TKT-{DateTime.Now:yyyyMMddHHmmss}",
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                Priority = model.Priority,
                RequestedBy = User.Identity?.Name ?? "Unknown",
                AssignedTo = "Unassigned",
                Status = "Open",
                DateCreated = DateTime.Now,
                DateUpdated = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket created successfully.";
            return RedirectToAction("MyTickets");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            var usernameClaim = User.FindFirst("Username")?.Value;
            var currentFullName = User.Identity?.Name ?? string.Empty;

            Employee? employee = null;

            if (!string.IsNullOrWhiteSpace(usernameClaim))
            {
                employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Username == usernameClaim);
            }

            if (employee == null && !string.IsNullOrWhiteSpace(currentFullName))
            {
                employee = await _context.Employees
                    .FirstOrDefaultAsync(e => (e.FirstName + " " + e.LastName) == currentFullName);
            }

            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee profile not found.";
                return RedirectToAction("Dashboard");
            }

            return View(employee);
        }
    }
}