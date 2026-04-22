using System.ComponentModel.DataAnnotations;

namespace livedemomvc.Models
{
    public class Employee
    {
        public int Id { get; set; }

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

        // Job Role (Business role)
        [Required]
        public string Role { get; set; } = string.Empty;

        // NEW: Login Role (System role)
        [Required]
        public string LoginRole { get; set; } = "Employee";

        // NEW: Username
        [Required]
        public string Username { get; set; } = string.Empty;

        // NEW: Password (plain text for demo only)
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active";

        public string? ProfilePicturePath { get; set; }
        public string? ContractFilePath { get; set; }
        public string? ContractOriginalFileName { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}