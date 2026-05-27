// Week 9 Day 4 - Task Model with Scheduler Integration
using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.Models.SQL
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Cancelled

        [Required, MaxLength(50)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Foreign Keys
        public int AssignedToEmployeeId { get; set; }
        public Employee? AssignedTo { get; set; }

        public string? AssignedByUserId { get; set; }
        public ApplicationUser? AssignedBy { get; set; }
    }
}