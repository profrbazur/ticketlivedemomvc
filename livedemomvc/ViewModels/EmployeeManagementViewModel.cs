using livedemomvc.Models;
using Microsoft.AspNetCore.Http;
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

        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePictureFile { get; set; }

        [Display(Name = "Letter of Appointment / Contract")]
        public IFormFile? ContractFile { get; set; }

        public string? ExistingProfilePicturePath { get; set; }
        public string? ExistingContractFilePath { get; set; }
        public string? ExistingContractOriginalFileName { get; set; }
    }
}