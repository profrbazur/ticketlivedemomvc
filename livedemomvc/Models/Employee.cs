using System.ComponentModel.DataAnnotations;

namespace livedemomvc.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Role { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active";

        [StringLength(255)]
        public string? ProfilePicturePath { get; set; }

        [StringLength(255)]
        public string? ContractFilePath { get; set; }

        [StringLength(255)]
        public string? ContractOriginalFileName { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}