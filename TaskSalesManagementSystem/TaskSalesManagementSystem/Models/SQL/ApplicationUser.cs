// Week 9 Day 1 - Microsoft Identity User Model with Role-Based Auth
using Microsoft.AspNetCore.Identity;

namespace TaskSalesManagementSystem.Models.SQL
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Navigation Properties
        public ICollection<SaleRecord> Sales { get; set; } = new List<SaleRecord>();
        public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    }
}