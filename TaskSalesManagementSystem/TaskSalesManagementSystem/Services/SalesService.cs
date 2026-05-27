using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.SQL;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    public class SalesService : ISalesService
    {
        private readonly ApplicationDbContext _context;

        public SalesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleResponseDto>>
            GetAllAsync(SaleFilterDto filter)
        {
            var query = _context.Sales
                .Include(s => s.CustomerUser)
                .Include(s => s.Product)
                .Include(s => s.Employee)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Category))
                query = query.Where(s =>
                    s.Category == filter.Category);

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(s =>
                    s.Status == filter.Status);

            if (!string.IsNullOrEmpty(filter.Region))
                query = query.Where(s =>
                    s.Region == filter.Region);

            if (!string.IsNullOrEmpty(filter.CustomerUserId))
                query = query.Where(s =>
                    s.CustomerUserId == filter.CustomerUserId);

            if (filter.FromDate.HasValue)
                query = query.Where(s =>
                    s.SaleDate >= filter.FromDate);

            if (filter.ToDate.HasValue)
                query = query.Where(s =>
                    s.SaleDate <= filter.ToDate);

            return await query
                .OrderByDescending(s => s.SaleDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => MapToDto(s))
                .ToListAsync();
        }

        public async Task<SaleResponseDto?> GetByIdAsync(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.CustomerUser)
                .Include(s => s.Product)
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);

            return sale == null ? null : MapToDto(sale);
        }

        public async Task<SaleResponseDto> CreateAsync(
            CreateSaleDto dto,
            string userId)
        {
            // 1. Validate product
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

            if (product == null)
                throw new InvalidOperationException(
                    "Selected product not found.");

            if (!product.IsActive)
                throw new InvalidOperationException(
                    "This product is not currently active.");

            if (product.Stock < dto.Quantity)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.Stock}, Requested: {dto.Quantity}.");

            // 2. Validate employee
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId);

            if (employee == null)
                throw new InvalidOperationException(
                    "Employee not found.");

            // 3. Validate customer user exists
            var customerExists = await _context.Users
                .AnyAsync(u => u.Id == dto.CustomerUserId);

            if (!customerExists)
                throw new InvalidOperationException(
                    "Customer user not found.");

            // 4. Deduct stock
            product.Stock -= dto.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            // 5. Build sale record
            var sale = new SaleRecord
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.Quantity * dto.UnitPrice,
                Category = dto.Category,
                Region = dto.Region,
                SaleDate = dto.SaleDate,
                CustomerUserId = dto.CustomerUserId,
                EmployeeId = employee.Id,
                UserId = userId,          // staff who created
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // 6. Load navigation props for response
            await _context.Entry(sale)
                .Reference(s => s.CustomerUser).LoadAsync();
            await _context.Entry(sale)
                .Reference(s => s.Employee).LoadAsync();

            return MapToDto(sale);
        }

        public async Task<SaleResponseDto?> UpdateAsync(
            int id,
            UpdateSaleDto dto)
        {
            var sale = await _context.Sales
                .Include(s => s.CustomerUser)
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return null;

            if (dto.ProductName != null)
                sale.ProductName = dto.ProductName;

            if (dto.Quantity.HasValue)
                sale.Quantity = dto.Quantity.Value;

            if (dto.UnitPrice.HasValue)
                sale.UnitPrice = dto.UnitPrice.Value;

            if (dto.Category != null)
                sale.Category = dto.Category;

            if (dto.Status != null)
                sale.Status = dto.Status;

            if (dto.Region != null)
                sale.Region = dto.Region;

            sale.TotalAmount = sale.Quantity * sale.UnitPrice;
            sale.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(sale);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sale = await _context.Sales.FindAsync(id);

            if (sale == null)
                return false;

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetTotalCountAsync(SaleFilterDto filter)
        {
            var query = _context.Sales.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Category))
                query = query.Where(s => s.Category == filter.Category);

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(s => s.Status == filter.Status);

            if (!string.IsNullOrEmpty(filter.Region))
                query = query.Where(s => s.Region == filter.Region);

            if (!string.IsNullOrEmpty(filter.CustomerUserId))
                query = query.Where(s =>
                    s.CustomerUserId == filter.CustomerUserId);

            if (filter.FromDate.HasValue)
                query = query.Where(s => s.SaleDate >= filter.FromDate);

            if (filter.ToDate.HasValue)
                query = query.Where(s => s.SaleDate <= filter.ToDate);

            return await query.CountAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync(
            DateTime? from,
            DateTime? to)
        {
            var query = _context.Sales
                .Where(s => s.Status == "Completed");

            if (from.HasValue)
                query = query.Where(s => s.SaleDate >= from);

            if (to.HasValue)
                query = query.Where(s => s.SaleDate <= to);

            return await query.SumAsync(s => s.TotalAmount);
        }

        public async Task<IEnumerable<object>> GetSalesByRegionAsync()
        {
            return await _context.Sales
                .Where(s => s.Status == "Completed"
                         && !string.IsNullOrEmpty(s.Region))
                .GroupBy(s => s.Region)
                .Select(g => new
                {
                    Region = g.Key,
                    Total = g.Sum(s => s.TotalAmount),
                    Count = g.Count()
                })
                .ToListAsync<object>();
        }

        public async Task<IEnumerable<object>> GetMonthlySalesTrendAsync(int year)
        {
            return await _context.Sales
                .Where(s => s.SaleDate.Year == year
                         && s.Status == "Completed")
                .GroupBy(s => s.SaleDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(s => s.TotalAmount),
                    Count = g.Count()
                })
                .OrderBy(x => x.Month)
                .ToListAsync<object>();
        }

        // ─── TOP EMPLOYEES ────────────────────────────────────────────────────
        // Returns employees ranked by total completed-sale revenue.
        // Includes: total revenue, number of sales, number of unique products sold.
        public async Task<IEnumerable<TopEmployee>> GetTopEmployeesAsync(
            int top = 5)
        {
            return await _context.Employees
                .Select(e => new TopEmployee
                {
                    EmployeeId = e.Id,
                    EmployeeName = e.FirstName + " " + e.LastName,
                    Department = e.Department,
                    Position = e.Position,

                    TotalSales = e.Sales
                        .Where(s => s.Status == "Completed")
                        .Sum(s => (decimal?)s.TotalAmount) ?? 0,

                    SalesCount = e.Sales
                        .Count(s => s.Status == "Completed"),

                    TotalItemsSold = e.Sales
                        .Where(s => s.Status == "Completed")
                        .Sum(s => (int?)s.Quantity) ?? 0,

                    UniqueProducts = e.Sales
                        .Where(s => s.Status == "Completed")
                        .Select(s => s.ProductId)
                        .Distinct()
                        .Count()
                })
                .Where(x => x.SalesCount > 0)
                .OrderByDescending(x => x.TotalSales)
                .Take(top)
                .ToListAsync();
        }

        // ─── MAPPER ───────────────────────────────────────────────────────────
        private static SaleResponseDto MapToDto(SaleRecord s)
        {
            return new SaleResponseDto
            {
                Id = s.Id,
                ProductId = s.ProductId,
                ProductName = s.ProductName,
                Quantity = s.Quantity,
                UnitPrice = s.UnitPrice,
                TotalAmount = s.TotalAmount,
                Category = s.Category,
                Status = s.Status,
                Region = s.Region,
                SaleDate = s.SaleDate,
                CustomerUserId = s.CustomerUserId,

                CustomerName = s.CustomerUser != null
                    ? $"{s.CustomerUser.FirstName} {s.CustomerUser.LastName}"
                    : string.Empty,

                EmployeeId = s.EmployeeId,
                EmployeeName = s.Employee != null
                    ? $"{s.Employee.FirstName} {s.Employee.LastName}"
                    : string.Empty
            };
        }
    }
}