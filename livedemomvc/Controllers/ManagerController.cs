using livedemomvc.Data;
using livedemomvc.Models;
using livedemomvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace livedemomvc.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            var currentUser = User.Identity?.Name ?? string.Empty;

            var allTicketsQuery = _context.Tickets.AsQueryable();
            var myTicketsQuery = _context.Tickets.Where(t => t.RequestedBy == currentUser);

            ViewBag.TeamTotalTickets = await allTicketsQuery.CountAsync();
            ViewBag.TeamOpenTickets = await allTicketsQuery.CountAsync(t => t.Status == "Open");
            ViewBag.TeamInProgressTickets = await allTicketsQuery.CountAsync(t => t.Status == "In Progress");
            ViewBag.TeamResolvedTickets = await allTicketsQuery.CountAsync(t => t.Status == "Resolved");
            ViewBag.TeamUnassignedTickets = await allTicketsQuery.CountAsync(t => t.AssignedTo == "Unassigned");
            ViewBag.TeamHighPriorityTickets = await allTicketsQuery.CountAsync(t => t.Priority == "High" || t.Priority == "Critical");

            ViewBag.MyTotalTickets = await myTicketsQuery.CountAsync();
            ViewBag.MyOpenTickets = await myTicketsQuery.CountAsync(t => t.Status == "Open");
            ViewBag.MyInProgressTickets = await myTicketsQuery.CountAsync(t => t.Status == "In Progress");
            ViewBag.MyResolvedTickets = await myTicketsQuery.CountAsync(t => t.Status == "Resolved");
            ViewBag.MyUnassignedTickets = await myTicketsQuery.CountAsync(t => t.AssignedTo == "Unassigned");

            ViewBag.RecentTeamTickets = await allTicketsQuery
                .OrderByDescending(t => t.DateCreated)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentMyTickets = await myTicketsQuery
                .OrderByDescending(t => t.DateCreated)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToListAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Tickets(
            string searchTerm = "",
            string filterCategory = "",
            string filterPriority = "",
            string filterStatus = "",
            string filterAssignedTo = "")
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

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

        [HttpGet]
        public async Task<IActionResult> MyTickets(
            string searchTerm = "",
            string filterStatus = "",
            string filterAssignedTo = "")
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            var currentUser = User.Identity?.Name ?? string.Empty;

            var query = _context.Tickets
                .Where(t => t.RequestedBy == currentUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(search) ||
                    t.Description.ToLower().Contains(search) ||
                    t.TicketNumber.ToLower().Contains(search));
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
                var currentUser = User.Identity?.Name ?? string.Empty;

                var query = _context.Tickets
                    .Where(t => t.RequestedBy == currentUser)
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
        public async Task<IActionResult> AssignTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return RedirectToAction("Tickets");
            }

            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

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

            ViewBag.OpenAssignModal = true;
            return View("Tickets", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAssignedTicket(TicketManagementViewModel model)
        {
            ViewBag.UserInfo = $"Welcome, {User.Identity?.Name}";

            ModelState.Remove(nameof(TicketManagementViewModel.TicketNumber));
            ModelState.Remove(nameof(TicketManagementViewModel.Title));
            ModelState.Remove(nameof(TicketManagementViewModel.Description));
            ModelState.Remove(nameof(TicketManagementViewModel.Category));
            ModelState.Remove(nameof(TicketManagementViewModel.Priority));
            ModelState.Remove(nameof(TicketManagementViewModel.RequestedBy));
            ModelState.Remove(nameof(TicketManagementViewModel.DateCreated));
            ModelState.Remove(nameof(TicketManagementViewModel.SearchTerm));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterCategory));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterPriority));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterStatus));
            ModelState.Remove(nameof(TicketManagementViewModel.FilterAssignedTo));
            ModelState.Remove(nameof(TicketManagementViewModel.Tickets));
            ModelState.Remove(nameof(TicketManagementViewModel.EmployeeOptions));

            if (model.Id == null)
            {
                TempData["ErrorMessage"] = "Ticket ID is missing.";
                return RedirectToAction("Tickets");
            }

            var ticket = await _context.Tickets.FindAsync(model.Id.Value);

            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Ticket not found.";
                return RedirectToAction("Tickets");
            }

            var validEmployees = await _context.Employees
                .Select(e => e.FullName)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(model.AssignedTo) &&
                model.AssignedTo != "Unassigned" &&
                !validEmployees.Contains(model.AssignedTo))
            {
                ModelState.AddModelError(nameof(model.AssignedTo), "Assigned To must be a valid employee or Unassigned.");
            }

            if (!ModelState.IsValid)
            {
                var vm = await BuildTicketViewModelAsync(model);
                ViewBag.OpenAssignModal = true;
                return View("Tickets", vm);
            }

            ticket.AssignedTo = string.IsNullOrWhiteSpace(model.AssignedTo)
                ? "Unassigned"
                : model.AssignedTo;

            ticket.Status = model.Status;
            ticket.DateUpdated = DateTime.Now;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket assigned successfully.";
            return RedirectToAction("Tickets");
        }

        private async Task<TicketManagementViewModel> BuildTicketViewModelAsync(TicketManagementViewModel model)
        {
            var query = _context.Tickets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var s = model.SearchTerm.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(s) ||
                    t.Description.ToLower().Contains(s) ||
                    t.TicketNumber.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(model.FilterCategory))
            {
                query = query.Where(t => t.Category == model.FilterCategory);
            }

            if (!string.IsNullOrWhiteSpace(model.FilterPriority))
            {
                query = query.Where(t => t.Priority == model.FilterPriority);
            }

            if (!string.IsNullOrWhiteSpace(model.FilterStatus))
            {
                query = query.Where(t => t.Status == model.FilterStatus);
            }

            if (!string.IsNullOrWhiteSpace(model.FilterAssignedTo))
            {
                query = query.Where(t => t.AssignedTo == model.FilterAssignedTo);
            }

            model.Tickets = await query
                .OrderByDescending(t => t.DateCreated)
                .ToListAsync();

            model.EmployeeOptions = await _context.Employees
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .ToListAsync();

            return model;
        }
    }
}