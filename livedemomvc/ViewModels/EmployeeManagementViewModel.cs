using livedemomvc.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace livedemomvc.ViewModels
{
    public class EmployeeManagementViewModel
    {
        public List<Employee> Employees { get; set; } = new();

        public int? Id { get; set; }

        [Required]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        // NEW
        [Required]
        public string LoginRole { get; set; } = "Employee";

        // NEW
        [Required]
        public string Username { get; set; } = string.Empty;

        // NEW
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active";

        public IFormFile? ProfilePictureFile { get; set; }
        public IFormFile? ContractFile { get; set; }

        public string? ExistingProfilePicturePath { get; set; }
        public string? ExistingContractFilePath { get; set; }
        public string? ExistingContractOriginalFileName { get; set; }
    }
}