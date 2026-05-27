// Week 9 Day 4 - Employee Data Transfer Objects
using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.DTOs
{

    // ── Employee DTOs ─────────────────────────────────────────────────────────

    public class CreateEmployeeDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        public string Role { get; set; } = "Employee";

        public DateTime HireDate { get; set; } = DateTime.UtcNow;
    }

    public class UpdateEmployeeDto
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Department { get; set; }

        public string? Position { get; set; }

        public decimal? Salary { get; set; }

        public string? Role { get; set; }
    }

    public class EmployeeResponseDto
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

    /// <summary>
    /// Used by GetTopEmployeesAsync — extended with item count and department info
    /// so the leaderboard can display full performance details.
    /// </summary>
    public class TopEmployee
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        /// <summary>Total revenue from completed sales.</summary>
        public decimal TotalSales { get; set; }

        /// <summary>Number of completed sale transactions.</summary>
        public int SalesCount { get; set; }

        /// <summary>Total product units sold across all completed sales.</summary>
        public int TotalItemsSold { get; set; }

        /// <summary>Number of distinct products sold.</summary>
        public int UniqueProducts { get; set; }

        /// <summary>Average revenue per sale.</summary>
        public decimal AveragePerSale =>
            SalesCount > 0
                ? Math.Round(TotalSales / SalesCount, 2)
                : 0;
    }
}

