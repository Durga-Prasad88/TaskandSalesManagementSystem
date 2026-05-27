using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [EnableRateLimiting("generalPolicy")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMongoService _mongoService;

        public ProductsController(
            IProductService productService,
            IMongoService mongoService)
        {
            _productService = productService;
            _mongoService = mongoService;
        }

        // GET: api/products
        [HttpGet]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        // GET: api/products/active
        [HttpGet("active")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetActive()
        {
            var products = await _productService.GetActiveAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound(new
                {
                    Message = "Product not found"
                });

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(
            [FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var product =
                    await _productService.CreateAsync(dto);

                await _mongoService.AddLogAsync(
                    "Info",
                    $"Product created: {product.Name}",
                    "ProductsController",
                    null,
                    "CreateProduct");

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    product);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        // PUT: api/products/5
        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product =
                await _productService.UpdateAsync(id, dto);

            if (product == null)
                return NotFound(new
                {
                    Message = "Product not found"
                });

            return Ok(product);
        }

        // DELETE: api/products/5
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    Message = "Product not found"
                });

            return NoContent();
        }
    }
}