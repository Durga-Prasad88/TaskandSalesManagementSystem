// Week 7 Day 1 - Entity Framework Core DbContext Configuration
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.Models.SQL;

namespace TaskSalesManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<SaleRecord> Sales { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Week 7 Day 4 - SQL Advanced Queries - Configuring relationships
            builder.Entity<SaleRecord>(entity =>
            {
                entity.HasOne(s => s.CustomerUser)
      .WithMany()
      .HasForeignKey(s => s.CustomerUserId)
      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.User)
                      .WithMany(u => u.Sales)
                      .HasForeignKey(s => s.UserId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(s => s.SaleDate);
                entity.HasIndex(s => s.CustomerUserId);
            });

            builder.Entity<TaskItem>(entity =>
            {
                entity.HasOne(t => t.AssignedTo)
                      .WithMany(e => e.Tasks)
                      .HasForeignKey(t => t.AssignedToEmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.AssignedBy)
                      .WithMany(u => u.AssignedTasks)
                      .HasForeignKey(t => t.AssignedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(t => t.Status);
                entity.HasIndex(t => t.DueDate);
            });

            builder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
            });

            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)");

                entity.HasIndex(p => p.Name);

                entity.HasIndex(p => p.Category);
            });

        }
    }
}