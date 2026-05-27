using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.DTOs
{
    // ── Sales DTOs ────────────────────────────────────────────────────────────

    public class CreateSaleDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue,
            ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Region { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string CustomerUserId { get; set; } = string.Empty;

        /// <summary>
        /// The employee who is making/recording this sale.
        /// Resolved on the Blazor side from the logged-in user's linked employee record.
        /// </summary>
        [Required]
        public int EmployeeId { get; set; }
    }

    public class UpdateSaleDto
    {
        [MaxLength(200)]
        public string? ProductName { get; set; }

        [Range(1, int.MaxValue)]
        public int? Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal? UnitPrice { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; }

        [MaxLength(100)]
        public string? Region { get; set; }
    }

    public class SaleResponseDto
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

    public class SaleFilterDto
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

}