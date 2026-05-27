using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.SQL;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    // Week 9 Day 1 - Product Service
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            return await _context.Products
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductResponseDto>> GetActiveAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive && p.Stock > 0)
                .OrderBy(p => p.Name)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            return product == null
                ? null
                : MapToDto(product);
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.Sku))
            {
                bool exists = await _context.Products
                    .AnyAsync(p => p.Sku == dto.Sku);

                if (exists)
                {
                    throw new InvalidOperationException(
                        "A product with this SKU already exists.");
                }
            }

            var product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Stock = dto.Stock,
                Sku = dto.Sku,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<ProductResponseDto?> UpdateAsync(
            int id,
            UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return null;

            if (dto.Name != null)
                product.Name = dto.Name;

            if (dto.Category != null)
                product.Category = dto.Category;

            if (dto.Price.HasValue)
                product.Price = dto.Price.Value;

            if (dto.Stock.HasValue)
                product.Stock = dto.Stock.Value;

            if (dto.Sku != null)
                product.Sku = dto.Sku;

            if (dto.Description != null)
                product.Description = dto.Description;

            if (dto.IsActive.HasValue)
                product.IsActive = dto.IsActive.Value;

            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return false;

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }

        private static ProductResponseDto MapToDto(Product p)
        {
            return new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                Stock = p.Stock,
                Sku = p.Sku,
                Description = p.Description,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            };
        }
    }
}