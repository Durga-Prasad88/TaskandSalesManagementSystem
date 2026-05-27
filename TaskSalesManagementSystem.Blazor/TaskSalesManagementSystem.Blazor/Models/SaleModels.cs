using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.Blazor.Models
{
    // ── Sale Models ───────────────────────────────────────────────────────────

    public class SaleRecord
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerUserId { get; set; } = string.Empty;

        // Employee who made the sale
        public int? EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;
    }

    public class CreateSaleModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; } = DateTime.Today;

        public string CustomerUserId { get; set; } = string.Empty;

        /// <summary>
        /// Resolved automatically from the logged-in employee's record.
        /// </summary>
        [Required]
        public int EmployeeId { get; set; }
    }

    public class UpdateSaleModel
    {
        public string? ProductName { get; set; }

        public int? Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public string? Category { get; set; }

        public string? Status { get; set; }

        public string? Region { get; set; }
    }

    public class SaleFilter
    {
        public string? Category { get; set; }

        public string? Status { get; set; }

        public string? Region { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string? CustomerUserId { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class PagedResult<T>
    {
        public List<T> Data { get; set; } = new();

        public int Total { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }
    }

    public class MonthlySalesTrend
    {
        public int Month { get; set; }

        public decimal Revenue { get; set; }

        public int Count { get; set; }

        public string MonthName
        {
            get
            {
                if (Month < 1 || Month > 12)
                    return "N/A";

                return new DateTime(2000, Month, 1)
                    .ToString("MMM");
            }
        }
    }

    public class RegionSale
    {
        public string Region { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public int Count { get; set; }
    }

    /// <summary>
    /// Extended top-employee model — mirrors the server-side DTO
    /// so the leaderboard can show revenue, item count, and averages.
    /// </summary>
    public class TopEmployee
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public decimal TotalSales { get; set; }

        public int SalesCount { get; set; }

        public int TotalItemsSold { get; set; }

        public int UniqueProducts { get; set; }

        public decimal AveragePerSale =>
            SalesCount > 0
                ? Math.Round(TotalSales / SalesCount, 2)
                : 0;
    }

}