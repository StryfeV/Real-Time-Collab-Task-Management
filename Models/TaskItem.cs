using System.ComponentModel.DataAnnotations;

namespace Course_Management_System.Models
{

    // Model representing a task item in the system
    public class TaskItem
    {
        public int Id { get; set; }

        // Task title
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Task description
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        // Email of task creator
        [EmailAddress]
        public string CreatedByEmail { get; set; } = string.Empty;

        // Email of assigned user
        [Required]
        [EmailAddress]
        public string AssignedToEmail { get; set; } = string.Empty;

        // When task was created
        public DateTime CreatedAtUtc { get; set; }

        // When task is due
        [Required]
        public DateTime DueDateUtc { get; set; }

        // Priority level
        [Required]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Medium";

        // Status
        [Required]
        [RegularExpression("^(Pending|In Progress|Completed)$", ErrorMessage = "Status must be Pending, In Progress, or Completed.")]
        public string Status { get; set; } = "Pending";
    }
}
