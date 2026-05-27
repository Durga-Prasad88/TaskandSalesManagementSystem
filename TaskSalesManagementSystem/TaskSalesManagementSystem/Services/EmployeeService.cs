// Week 9 Day 4 - Employee Service Implementation
using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.SQL;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
        {
            // Load sales + task counts in one query via projection
            return await _context.Employees
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Department = e.Department,
                    Position = e.Position,
                    Salary = e.Salary,
                    Role = e.Role,
                    HireDate = e.HireDate,

                    TotalSales = e.Sales
                        .Count(s => s.Status == "Completed"),

                    TotalTasks = e.Tasks.Count()
                })
                .ToListAsync();
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            var emp = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (emp == null)
                return null;

            var salesCount = await _context.Sales
                .CountAsync(s =>
                    s.EmployeeId == id &&
                    s.Status == "Completed");

            var tasksCount = await _context.Tasks
                .CountAsync(t => t.AssignedToEmployeeId == id);

            return MapToDto(emp, salesCount, tasksCount);
        }

        public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            if (await _context.Employees
                    .AnyAsync(e => e.Email == dto.Email))
            {
                throw new InvalidOperationException(
                    "Employee with this email already exists.");
            }

            var emp = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Department = dto.Department,
                Position = dto.Position,
                Salary = dto.Salary,
                Role = dto.Role,
                HireDate = dto.HireDate
            };

            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();

            return MapToDto(emp, 0, 0);
        }

        public async Task<EmployeeResponseDto?> UpdateAsync(
            int id,
            UpdateEmployeeDto dto)
        {
            var emp = await _context.Employees.FindAsync(id);

            if (emp == null)
                return null;

            if (dto.FirstName != null)
                emp.FirstName = dto.FirstName;

            if (dto.LastName != null)
                emp.LastName = dto.LastName;

            if (dto.Department != null)
                emp.Department = dto.Department;

            if (dto.Position != null)
                emp.Position = dto.Position;

            if (dto.Salary.HasValue)
                emp.Salary = dto.Salary.Value;

            if (dto.Role != null)
                emp.Role = dto.Role;

            await _context.SaveChangesAsync();

            var salesCount = await _context.Sales
                .CountAsync(s =>
                    s.EmployeeId == id &&
                    s.Status == "Completed");

            var tasksCount = await _context.Tasks
                .CountAsync(t => t.AssignedToEmployeeId == id);

            return MapToDto(emp, salesCount, tasksCount);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var emp = await _context.Employees.FindAsync(id);

            if (emp == null)
                return false;

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetByDepartmentAsync(
            string department)
        {
            return await _context.Employees
                .Where(e => e.Department == department)
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Department = e.Department,
                    Position = e.Position,
                    Salary = e.Salary,
                    Role = e.Role,
                    HireDate = e.HireDate,

                    TotalSales = e.Sales
                        .Count(s => s.Status == "Completed"),

                    TotalTasks = e.Tasks.Count()
                })
                .ToListAsync();
        }

        // ── Extended performance summary ───────────────────────────────────────
        public async Task<object> GetPerformanceSummaryAsync(int employeeId)
        {
            var emp = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (emp == null)
                throw new InvalidOperationException("Employee not found.");

            var completedSales = await _context.Sales
                .Where(s =>
                    s.EmployeeId == employeeId &&
                    s.Status == "Completed")
                .ToListAsync();

            var allSalesCount = await _context.Sales
                .CountAsync(s => s.EmployeeId == employeeId);

            var taskStats = await _context.Tasks
                .Where(t => t.AssignedToEmployeeId == employeeId)
                .GroupBy(t => t.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            decimal totalRevenue = completedSales.Sum(s => s.TotalAmount);
            int totalItems = completedSales.Sum(s => s.Quantity);
            int uniqueProds = completedSales.Select(s => s.ProductId).Distinct().Count();
            decimal averagePerSale = completedSales.Count > 0
                ? Math.Round(totalRevenue / completedSales.Count, 2)
                : 0;

            // Month-by-month breakdown for the current year
            int currentYear = DateTime.UtcNow.Year;
            var monthlyBreakdown = completedSales
                .Where(s => s.SaleDate.Year == currentYear)
                .GroupBy(s => s.SaleDate.Month)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Month = new DateTime(2000, g.Key, 1).ToString("MMM"),
                    Revenue = g.Sum(s => s.TotalAmount),
                    ItemsSold = g.Sum(s => s.Quantity),
                    OrderCount = g.Count()
                })
                .ToList();

            return new
            {
                EmployeeId = employeeId,
                EmployeeName = $"{emp.FirstName} {emp.LastName}",
                Department = emp.Department,
                Position = emp.Position,

                // Revenue metrics
                TotalRevenue = totalRevenue,
                CompletedSales = completedSales.Count,
                TotalSalesCount = allSalesCount,
                TotalItemsSold = totalItems,
                UniqueProducts = uniqueProds,
                AveragePerSale = averagePerSale,

                // Task metrics
                TaskBreakdown = taskStats,

                // Monthly trend
                MonthlyBreakdown = monthlyBreakdown
            };
        }

        // ── Helper ────────────────────────────────────────────────────────────
        private static EmployeeResponseDto MapToDto(
            Employee e,
            int salesCount,
            int tasksCount) => new()
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Department = e.Department,
                Position = e.Position,
                Salary = e.Salary,
                Role = e.Role,
                HireDate = e.HireDate,
                TotalSales = salesCount,
                TotalTasks = tasksCount
            };

        public async Task<EmployeeResponseDto?> GetByEmailAsync(string email)
        {
            var emp = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email);

            if (emp == null)
                return null;

            var salesCount = await _context.Sales
                .CountAsync(s =>
                    s.EmployeeId == emp.Id &&
                    s.Status == "Completed");

            var tasksCount = await _context.Tasks
                .CountAsync(t => t.AssignedToEmployeeId == emp.Id);

            return MapToDto(emp, salesCount, tasksCount);
        }
    }
}