// Week 9 Day 4 - Employee Models
namespace TaskSalesManagementSystem.Blazor.Models
{
    // ── Employee Models ───────────────────────────────────────────────────────

    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public string Email { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public string Role { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        public int TotalSales { get; set; }

        public int TotalTasks { get; set; }
    }

    public class CreateEmployeeModel
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public string Role { get; set; } = "Employee";

        public DateTime HireDate { get; set; } = DateTime.Today;
    }

    public class UpdateEmployeeModel
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Department { get; set; }

        public string? Position { get; set; }

        public decimal? Salary { get; set; }

        public string? Role { get; set; }
    }
}