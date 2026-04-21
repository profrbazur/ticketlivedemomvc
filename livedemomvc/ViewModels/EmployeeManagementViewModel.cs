using livedemomvc.Models;
using System.ComponentModel.DataAnnotations;

namespace livedemomvc.ViewModels
{
    public class EmployeeManagementViewModel
    {
        public List<Employee> Employees { get; set; } = new List<Employee>();

        public int? Id { get; set; }

        [Required]
        [Display(Name = "Employee Code")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active";
    }
}