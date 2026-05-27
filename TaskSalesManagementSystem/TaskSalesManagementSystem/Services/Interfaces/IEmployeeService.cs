// Week 9 Day 4 - Employee Service Interface
using TaskSalesManagementSystem.DTOs;

namespace TaskSalesManagementSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllAsync();
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<EmployeeResponseDto>> GetByDepartmentAsync(string department);
        Task<object> GetPerformanceSummaryAsync(int employeeId);

        Task<EmployeeResponseDto?> GetByEmailAsync(string email);
    }
}