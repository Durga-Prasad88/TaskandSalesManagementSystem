using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagementSystem.Models.SQL
{
    // Week 9 Day 1 - Product Entity
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [MaxLength(50)]
        public string Sku { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Property
        public ICollection<SaleRecord> Sales { get; set; }
            = new List<SaleRecord>();
    }
}