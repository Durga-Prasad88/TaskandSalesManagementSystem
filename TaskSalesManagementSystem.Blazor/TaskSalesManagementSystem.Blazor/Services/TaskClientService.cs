// Week 9 Day 4 - Task client service
using TaskSalesManagementSystem.Blazor.Models;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    public interface ITaskClientService
    {
        Task<PagedResult<TaskItem>?> GetAllAsync(TaskFilter filter);
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem?> CreateAsync(CreateTaskModel model);
        Task<TaskItem?> UpdateAsync(int id, UpdateTaskModel model);
        Task<bool> DeleteAsync(int id);
        Task<List<TaskItem>?> GetByEmployeeAsync(int employeeId);
        Task<TaskStatistics?> GetStatisticsAsync();
        Task<bool> AddFeedbackAsync(int taskId, TaskFeedbackModel model);
    }

    public class TaskClientService : ITaskClientService
    {
        private readonly IApiService _api;
        public TaskClientService(IApiService api) => _api = api;

        public async Task<PagedResult<TaskItem>?> GetAllAsync(TaskFilter filter)
        {
            var q = $"api/tasks?Page={filter.Page}&PageSize={filter.PageSize}";
            if (!string.IsNullOrEmpty(filter.Status)) q += $"&Status={filter.Status}";
            if (!string.IsNullOrEmpty(filter.Priority)) q += $"&Priority={filter.Priority}";
            if (filter.EmployeeId.HasValue) q += $"&EmployeeId={filter.EmployeeId}";
            return await _api.GetAsync<PagedResult<TaskItem>>(q);
        }

        public Task<TaskItem?> GetByIdAsync(int id)
            => _api.GetAsync<TaskItem>($"api/tasks/{id}");

        public Task<TaskItem?> CreateAsync(CreateTaskModel model)
            => _api.PostAsync<TaskItem>("api/tasks", model);

        public Task<TaskItem?> UpdateAsync(int id, UpdateTaskModel model)
            => _api.PutAsync<TaskItem>($"api/tasks/{id}", model);

        public Task<bool> DeleteAsync(int id)
            => _api.DeleteAsync($"api/tasks/{id}");

        public Task<List<TaskItem>?> GetByEmployeeAsync(int employeeId)
            => _api.GetAsync<List<TaskItem>>($"api/tasks/employee/{employeeId}");

        public Task<TaskStatistics?> GetStatisticsAsync()
            => _api.GetAsync<TaskStatistics>("api/tasks/statistics");

        public async Task<bool> AddFeedbackAsync(int taskId, TaskFeedbackModel model)
        {
            var r = await _api.PostAsync<object>($"api/tasks/{taskId}/feedback", model);
            return r != null;
        }
    }
}