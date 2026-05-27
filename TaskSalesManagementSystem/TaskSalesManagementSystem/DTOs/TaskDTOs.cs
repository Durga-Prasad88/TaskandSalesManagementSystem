// Week 9 Day 4 - Task Data Transfer Objects
using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.DTOs
{
    public class CreateTaskDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = "Medium";

        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int AssignedToEmployeeId { get; set; }
    }

    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Category { get; set; }
        public DateTime? DueDate { get; set; }
        public int? AssignedToEmployeeId { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string AssignedToName { get; set; } = string.Empty;
        public int AssignedToEmployeeId { get; set; }
        public string AssignedByName { get; set; } = string.Empty;
    }

    public class TaskFilterDto
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? DueBefore { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}