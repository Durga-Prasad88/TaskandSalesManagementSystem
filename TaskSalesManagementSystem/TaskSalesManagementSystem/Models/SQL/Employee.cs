// Week 9 Day 4 - Employee Model for Role-Based Management
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskSalesManagementSystem.Models.SQL
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Position { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        public string Role { get; set; } = "Employee"; // Admin, Manager, Employee
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
        
        // Navigation Properties
        public ICollection<SaleRecord> Sales { get; set; } = new List<SaleRecord>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}