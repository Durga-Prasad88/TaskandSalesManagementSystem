// Week 9 Day 4 - Task Models
namespace TaskSalesManagementSystem.Blazor.Models
{
    public class TaskItem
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

    public class CreateTaskModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = "Medium";
        public string Category { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
        public int AssignedToEmployeeId { get; set; }
    }

    public class UpdateTaskModel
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

    public class TaskFilter
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? EmployeeId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class TaskStatistics
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public int Overdue { get; set; }
    }

    public class SchedulerTask
    {
        public int Id { get; set; }

        public string Subject { get; set; }
            = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public bool IsAllDay { get; set; }

        public string CategoryColor { get; set; }
            = "#4f46e5";

        // REQUIRED FOR TASK ASSIGNMENT
        public int EmployeeId { get; set; }

        // REQUIRED FOR PRIORITY
        public string Priority { get; set; }
            = "Medium";
    }

    public class TaskFeedbackModel
    {
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public string Category { get; set; } = "TaskQuality";
    }
}