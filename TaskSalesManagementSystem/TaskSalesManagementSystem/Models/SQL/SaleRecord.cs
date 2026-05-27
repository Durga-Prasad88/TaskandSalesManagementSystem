using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskSalesManagementSystem.Models.SQL
{
    public class SaleRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        // CUSTOMER USER
        [Required]
        public string CustomerUserId { get; set; }
            = string.Empty;

        public ApplicationUser? CustomerUser { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; }
            = string.Empty;

        [Required]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(50)]
        public string Category { get; set; }
            = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; }
            = "Completed";

        public string Region { get; set; }
            = string.Empty;

        public DateTime SaleDate { get; set; }
            = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // STAFF WHO CREATED SALE
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        // EMPLOYEE RELATION
        public int? EmployeeId { get; set; }

        public Employee? Employee { get; set; }
    }
}