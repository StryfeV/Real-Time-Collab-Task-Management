using System.ComponentModel.DataAnnotations;

namespace Course_Management_System.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [EmailAddress]
        public string CreatedByEmail { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string AssignedToEmail { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        [Required]
        public DateTime DueDateUtc { get; set; }

        [Required]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Medium";

        [Required]
        [RegularExpression("^(Pending|In Progress|Completed)$", ErrorMessage = "Status must be Pending, In Progress, or Completed.")]
        public string Status { get; set; } = "Pending";
    }
}
