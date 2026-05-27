using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [EnableRateLimiting("generalPolicy")]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;
        private readonly IMongoService _mongoService;

        public SalesController(
            ISalesService salesService,
            IMongoService mongoService)
        {
            _salesService = salesService;
            _mongoService = mongoService;
        }

        // GET: api/sales
        [HttpGet]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetAll(
            [FromQuery] SaleFilterDto filter)
        {
            var sales =
                await _salesService.GetAllAsync(filter);

            var total =
                await _salesService.GetTotalCountAsync(filter);

            return Ok(new
            {
                Data = sales,
                Total = total,
                Page = filter.Page,
                PageSize = filter.PageSize
            });
        }

        // GET: api/sales/5
        [HttpGet("{id:int}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale =
                await _salesService.GetByIdAsync(id);

            if (sale == null)
                return NotFound(new
                {
                    Message = "Sale record not found"
                });

            return Ok(sale);
        }

        // POST: api/sales
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> Create(
            [FromBody] CreateSaleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId =
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                var sale =
                    await _salesService.CreateAsync(dto, userId);

                await _mongoService.AddLogAsync(
                    "Info",
                    $"Sale created: {sale.ProductName}",
                    "SalesController",
                    userId,
                    "CreateSale");

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = sale.Id },
                    sale);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        // PUT: api/sales/5
        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSaleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sale =
                await _salesService.UpdateAsync(id, dto);

            if (sale == null)
                return NotFound(new
                {
                    Message = "Sale record not found"
                });

            return Ok(sale);
        }

        // DELETE: api/sales/5
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _salesService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    Message = "Sale record not found"
                });

            return NoContent();
        }

        // GET: api/sales/analytics/revenue
        [HttpGet("analytics/revenue")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> GetRevenue(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var revenue =
                await _salesService.GetTotalRevenueAsync(from, to);

            return Ok(new
            {
                TotalRevenue = revenue,
                From = from,
                To = to
            });
        }

        // GET: api/sales/analytics/by-region
        [HttpGet("analytics/by-region")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> GetByRegion()
        {
            var data =
                await _salesService.GetSalesByRegionAsync();

            return Ok(data);
        }

        // GET: api/sales/analytics/top-employees
        [HttpGet("analytics/top-employees")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> GetTopEmployees(
            [FromQuery] int top = 5)
        {
            var data =
                await _salesService.GetTopEmployeesAsync(top);

            return Ok(data);
        }

        // GET: api/sales/analytics/monthly-trend
        [HttpGet("analytics/monthly-trend")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> GetMonthlyTrend(
            [FromQuery] int year = 0)
        {
            if (year == 0)
                year = DateTime.UtcNow.Year;

            var data =
                await _salesService.GetMonthlySalesTrendAsync(year);

            return Ok(data);
        }
    }
}