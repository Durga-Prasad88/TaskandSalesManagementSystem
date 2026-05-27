// Week 9 Day 4 - Task Service Implementation
using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.SQL;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskFilterDto filter)
        {
            var query = _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(t => t.Status == filter.Status);
            if (!string.IsNullOrEmpty(filter.Priority))
                query = query.Where(t => t.Priority == filter.Priority);
            if (filter.EmployeeId.HasValue)
                query = query.Where(t => t.AssignedToEmployeeId == filter.EmployeeId);
            if (filter.DueBefore.HasValue)
                query = query.Where(t => t.DueDate <= filter.DueBefore);

            return await query
                .OrderBy(t => t.DueDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => MapToDto(t))
                .ToListAsync();
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .FirstOrDefaultAsync(t => t.Id == id);
            return task == null ? null : MapToDto(task);
        }

        public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, string userId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Category = dto.Category,
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                AssignedToEmployeeId = dto.AssignedToEmployeeId,
                AssignedByUserId = userId,
                Status = "Pending"
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            await _context.Entry(task).Reference(t => t.AssignedTo).LoadAsync();
            await _context.Entry(task).Reference(t => t.AssignedBy).LoadAsync();
            return MapToDto(task);
        }

        public async Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return null;

            if (dto.Title != null) task.Title = dto.Title;
            if (dto.Description != null) task.Description = dto.Description;
            if (dto.Status != null) task.Status = dto.Status;
            if (dto.Priority != null) task.Priority = dto.Priority;
            if (dto.Category != null) task.Category = dto.Category;
            if (dto.DueDate.HasValue) task.DueDate = dto.DueDate.Value;
            if (dto.AssignedToEmployeeId.HasValue) task.AssignedToEmployeeId = dto.AssignedToEmployeeId.Value;
            if (dto.CompletedDate.HasValue) task.CompletedDate = dto.CompletedDate;

            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapToDto(task);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetTotalCountAsync(TaskFilterDto filter)
        {
            var query = _context.Tasks.AsQueryable();
            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(t => t.Status == filter.Status);
            if (!string.IsNullOrEmpty(filter.Priority))
                query = query.Where(t => t.Priority == filter.Priority);
            return await query.CountAsync();
        }

        public async Task<IEnumerable<TaskResponseDto>> GetByEmployeeAsync(int employeeId)
        {
            return await _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .Where(t => t.AssignedToEmployeeId == employeeId)
                .Select(t => MapToDto(t))
                .ToListAsync();
        }

        // Week 9 Day 3 - Task Statistics for Dashboard Charts
        public async Task<object> GetTaskStatisticsAsync()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return new
            {
                Total = tasks.Count,
                Pending = tasks.Count(t => t.Status == "Pending"),
                InProgress = tasks.Count(t => t.Status == "InProgress"),
                Completed = tasks.Count(t => t.Status == "Completed"),
                Cancelled = tasks.Count(t => t.Status == "Cancelled"),
                Overdue = tasks.Count(t => t.DueDate < DateTime.UtcNow && t.Status != "Completed")
            };
        }

        private static TaskResponseDto MapToDto(TaskItem t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Category = t.Category,
            StartDate = t.StartDate,
            DueDate = t.DueDate,
            CompletedDate = t.CompletedDate,
            AssignedToEmployeeId = t.AssignedToEmployeeId,
            AssignedToName = t.AssignedTo != null ? $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}" : "",
            AssignedByName = t.AssignedBy != null ? $"{t.AssignedBy.FirstName} {t.AssignedBy.LastName}" : ""
        };
    }
}