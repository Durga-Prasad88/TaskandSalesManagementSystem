// Week 9 Day 2 - Sales Service Interface
using TaskSalesManagementSystem.DTOs;

namespace TaskSalesManagementSystem.Services.Interfaces
{
    public interface ISalesService
    {
        Task<IEnumerable<SaleResponseDto>> GetAllAsync(SaleFilterDto filter);
        Task<SaleResponseDto?> GetByIdAsync(int id);
        Task<SaleResponseDto> CreateAsync(CreateSaleDto dto, string userId);
        Task<SaleResponseDto?> UpdateAsync(int id, UpdateSaleDto dto);
        Task<bool> DeleteAsync(int id);
        Task<int> GetTotalCountAsync(SaleFilterDto filter);
        Task<decimal> GetTotalRevenueAsync(DateTime? from, DateTime? to);
        Task<IEnumerable<object>> GetSalesByRegionAsync();
        Task<IEnumerable<TopEmployee>> GetTopEmployeesAsync(int top = 5);
        Task<IEnumerable<object>> GetMonthlySalesTrendAsync(int year);
    }
}