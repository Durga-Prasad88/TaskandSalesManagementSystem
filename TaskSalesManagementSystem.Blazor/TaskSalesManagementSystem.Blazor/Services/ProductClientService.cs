using TaskSalesManagementSystem.Blazor.Models;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    // Week 9 Day 1 - Product Client Service
    public interface IProductClientService
    {
        Task<List<Product>?> GetAllAsync();

        Task<List<Product>?> GetActiveAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product?> CreateAsync(CreateProductModel model);

        Task<Product?> UpdateAsync(
            int id,
            UpdateProductModel model);

        Task<bool> DeleteAsync(int id);
    }

    public class ProductClientService : IProductClientService
    {
        private readonly IApiService _api;

        public ProductClientService(IApiService api)
        {
            _api = api;
        }

        public Task<List<Product>?> GetAllAsync()
        {
            return _api.GetAsync<List<Product>>(
                "api/products");
        }

        public Task<List<Product>?> GetActiveAsync()
        {
            return _api.GetAsync<List<Product>>(
                "api/products/active");
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return _api.GetAsync<Product>(
                $"api/products/{id}");
        }

        public Task<Product?> CreateAsync(
            CreateProductModel model)
        {
            return _api.PostAsync<Product>(
                "api/products",
                model);
        }

        public Task<Product?> UpdateAsync(
            int id,
            UpdateProductModel model)
        {
            return _api.PutAsync<Product>(
                $"api/products/{id}",
                model);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _api.DeleteAsync(
                $"api/products/{id}");
        }
    }
}