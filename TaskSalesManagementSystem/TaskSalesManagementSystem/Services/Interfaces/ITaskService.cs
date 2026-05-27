// Week 9 Day 4 - Task Service Interface
using TaskSalesManagementSystem.DTOs;

namespace TaskSalesManagementSystem.Services.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskFilterDto filter);
        Task<TaskResponseDto?> GetByIdAsync(int id);
        Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, string userId);
        Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteAsync(int id);
        Task<int> GetTotalCountAsync(TaskFilterDto filter);
        Task<IEnumerable<TaskResponseDto>> GetByEmployeeAsync(int employeeId);
        Task<object> GetTaskStatisticsAsync();
    }
}