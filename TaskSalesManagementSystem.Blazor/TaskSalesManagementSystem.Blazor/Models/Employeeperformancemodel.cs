// Week 9 Day 4 - Employee Performance Model (Blazor client)
namespace TaskSalesManagementSystem.Blazor.Models
{
    /// <summary>
    /// Maps the response from GET api/employees/{id}/performance.
    /// </summary>
    public class EmployeePerformance
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }

        public int CompletedSales { get; set; }

        public int TotalSalesCount { get; set; }

        public int TotalItemsSold { get; set; }

        public int UniqueProducts { get; set; }

        public decimal AveragePerSale { get; set; }

        public List<TaskStatusCount> TaskBreakdown { get; set; } = new();

        public List<MonthlyBreakdownItem> MonthlyBreakdown { get; set; } = new();
    }

    public class TaskStatusCount
    {
        public string Status { get; set; } = string.Empty;

        public int Count { get; set; }
    }

    public class MonthlyBreakdownItem
    {
        public string Month { get; set; } = string.Empty;

        public decimal Revenue { get; set; }

        public int ItemsSold { get; set; }

        public int OrderCount { get; set; }
    }
}