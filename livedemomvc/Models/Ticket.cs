using System.ComponentModel.DataAnnotations;

namespace livedemomvc.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string TicketNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Priority { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string RequestedBy { get; set; } = string.Empty;

        [StringLength(100)]
        public string AssignedTo { get; set; } = "Unassigned";

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Open";

        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public DateTime? DateUpdated { get; set; }
    }
}