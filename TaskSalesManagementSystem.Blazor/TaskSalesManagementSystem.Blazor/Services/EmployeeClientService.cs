// Week 9 Day 4 - Employee client service
using TaskSalesManagementSystem.Blazor.Models;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    public interface IEmployeeClientService
    {
        Task<List<Employee>?> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task<Employee?> CreateAsync(CreateEmployeeModel model);

        Task<Employee?> UpdateAsync(int id, UpdateEmployeeModel model);

        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Returns the full performance summary for one employee:
        /// revenue, items sold, task breakdown, monthly trend.
        /// </summary>
        Task<EmployeePerformance?> GetPerformanceAsync(int id);
        Task<Employee?> GetByEmailAsync(string email);
    }

    public class EmployeeClientService : IEmployeeClientService
    {
        private readonly IApiService _api;

        public EmployeeClientService(IApiService api) => _api = api;

        public Task<List<Employee>?> GetAllAsync()
            => _api.GetAsync<List<Employee>>("api/employees");

        public Task<Employee?> GetByIdAsync(int id)
            => _api.GetAsync<Employee>($"api/employees/{id}");

        public Task<Employee?> CreateAsync(CreateEmployeeModel model)
            => _api.PostAsync<Employee>("api/employees", model);

        public Task<Employee?> UpdateAsync(int id, UpdateEmployeeModel model)
            => _api.PutAsync<Employee>($"api/employees/{id}", model);

        public Task<bool> DeleteAsync(int id)
            => _api.DeleteAsync($"api/employees/{id}");

        public Task<EmployeePerformance?> GetPerformanceAsync(int id)
            => _api.GetAsync<EmployeePerformance>(
                $"api/employees/{id}/performance");
        public async Task<Employee?> GetByEmailAsync(string email)
        {
            return await _api.GetAsync<Employee>(
                $"api/employees/by-email/{email}");
        }
    }
}