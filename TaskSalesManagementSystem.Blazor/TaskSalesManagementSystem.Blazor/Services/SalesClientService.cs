using TaskSalesManagementSystem.Blazor.Models;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    // Week 9 Day 2 - Sales Client Service
    public interface ISalesClientService
    {
        Task<PagedResult<SaleRecord>?> GetAllAsync(SaleFilter filter);

        Task<SaleRecord?> GetByIdAsync(int id);

        Task<SaleRecord?> CreateAsync(CreateSaleModel model);

        Task<SaleRecord?> UpdateAsync(int id, UpdateSaleModel model);

        Task<bool> DeleteAsync(int id);

        Task<decimal> GetTotalRevenueAsync(
            DateTime? from = null,
            DateTime? to = null);

        Task<List<MonthlySalesTrend>?> GetMonthlySalesTrendAsync(int year);

        Task<List<TopEmployee>?> GetTopEmployeesAsync(int top = 5);

        Task<List<RegionSale>?> GetSalesByRegionAsync();
    }

    public class SalesClientService : ISalesClientService
    {
        private readonly IApiService _api;

        public SalesClientService(IApiService api)
        {
            _api = api;
        }

        public async Task<PagedResult<SaleRecord>?> GetAllAsync(
            SaleFilter filter)
        {
            var q =
                $"api/sales?Page={filter.Page}&PageSize={filter.PageSize}";

            if (!string.IsNullOrWhiteSpace(filter.Category))
                q += $"&Category={Uri.EscapeDataString(filter.Category)}";

            if (!string.IsNullOrWhiteSpace(filter.Status))
                q += $"&Status={Uri.EscapeDataString(filter.Status)}";

            if (!string.IsNullOrWhiteSpace(filter.Region))
                q += $"&Region={Uri.EscapeDataString(filter.Region)}";

            if (!string.IsNullOrWhiteSpace(
    filter.CustomerUserId))
            {
                q += $"&CustomerUserId=" +
                     $"{Uri.EscapeDataString(
                         filter.CustomerUserId)}";
            }
            if (filter.FromDate.HasValue)
                q += $"&FromDate={filter.FromDate.Value:yyyy-MM-dd}";

            if (filter.ToDate.HasValue)
                q += $"&ToDate={filter.ToDate.Value:yyyy-MM-dd}";

            return await _api.GetAsync<PagedResult<SaleRecord>>(q);
        }

        public Task<SaleRecord?> GetByIdAsync(int id)
        {
            return _api.GetAsync<SaleRecord>(
                $"api/sales/{id}");
        }

        public Task<SaleRecord?> CreateAsync(CreateSaleModel model)
        {
            return _api.PostAsync<SaleRecord>(
                "api/sales",
                model);
        }

        public Task<SaleRecord?> UpdateAsync(
            int id,
            UpdateSaleModel model)
        {
            return _api.PutAsync<SaleRecord>(
                $"api/sales/{id}",
                model);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _api.DeleteAsync(
                $"api/sales/{id}");
        }

        public async Task<decimal> GetTotalRevenueAsync(
            DateTime? from = null,
            DateTime? to = null)
        {
            var q = "api/sales/analytics/revenue";

            if (from.HasValue)
                q += $"?from={from.Value:yyyy-MM-dd}";

            if (to.HasValue)
            {
                q += from.HasValue
                    ? $"&to={to.Value:yyyy-MM-dd}"
                    : $"?to={to.Value:yyyy-MM-dd}";
            }

            var result =
                await _api.GetAsync<RevenueResult>(q);

            return result?.TotalRevenue ?? 0;
        }

        public Task<List<MonthlySalesTrend>?> GetMonthlySalesTrendAsync(
            int year)
        {
            return _api.GetAsync<List<MonthlySalesTrend>>(
                $"api/sales/analytics/monthly-trend?year={year}");
        }

        public Task<List<TopEmployee>?> GetTopEmployeesAsync(
            int top = 5)
        {
            return _api.GetAsync<List<TopEmployee>>(
                $"api/sales/analytics/top-employees?top={top}");
        }

        public Task<List<RegionSale>?> GetSalesByRegionAsync()
        {
            return _api.GetAsync<List<RegionSale>>(
                "api/sales/analytics/by-region");
        }

        private class RevenueResult
        {
            public decimal TotalRevenue { get; set; }
        }
    }
}