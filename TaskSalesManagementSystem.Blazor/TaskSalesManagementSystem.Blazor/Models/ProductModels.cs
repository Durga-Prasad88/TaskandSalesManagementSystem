// Week 9 Day 4 - Product Models
namespace TaskSalesManagementSystem.Blazor.Models
{
    // ── Product Models ────────────────────────────────────────────────────────

    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string Sku { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateProductModel
    {
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string Sku { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class UpdateProductModel
    {
        public string? Name { get; set; }

        public string? Category { get; set; }

        public decimal? Price { get; set; }

        public int? Stock { get; set; }

        public string? Sku { get; set; }

        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }
}