using livedemomvc.Models;
using System.ComponentModel.DataAnnotations;

namespace livedemomvc.ViewModels
{
    public class TicketManagementViewModel
    {
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
        public List<Employee> EmployeeOptions { get; set; } = new List<Employee>();

        public int? Id { get; set; }

        [Required]
        [Display(Name = "Ticket Number")]
        public string TicketNumber { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Requested By")]
        public string RequestedBy { get; set; } = string.Empty;

        [Display(Name = "Assigned To")]
        public string AssignedTo { get; set; } = "Unassigned";

        [Required]
        public string Status { get; set; } = "Open";

        [Required]
        [Display(Name = "Date Created")]
        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; } = DateTime.Today;

        public string SearchTerm { get; set; } = string.Empty;
        public string FilterCategory { get; set; } = string.Empty;
        public string FilterPriority { get; set; } = string.Empty;
        public string FilterStatus { get; set; } = string.Empty;
        public string FilterAssignedTo { get; set; } = string.Empty;
    }
}