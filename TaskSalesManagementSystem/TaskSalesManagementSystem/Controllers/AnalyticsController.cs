// Week 9 Day 3 - Analytics Controller for Dashboard Data
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TaskSalesManagementSystem.Models.MongoDB;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOrManager")]
    [EnableRateLimiting("analyticsPolicy")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IMongoService _mongoService;
        private readonly ISalesService _salesService;
        private readonly ITaskService _taskService;

        public AnalyticsController(IMongoService mongoService,
            ISalesService salesService, ITaskService taskService)
        {
            _mongoService = mongoService;
            _salesService = salesService;
            _taskService = taskService;
        }

        // GET api/analytics/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var currentYear = DateTime.UtcNow.Year;
            var monthlySales = await _salesService.GetMonthlySalesTrendAsync(currentYear);
            var taskStats = await _taskService.GetTaskStatisticsAsync();
            var topEmployees = await _salesService.GetTopEmployeesAsync(5);
            var salesByRegion = await _salesService.GetSalesByRegionAsync();

            return Ok(new
            {
                MonthlySalesTrend = monthlySales,
                TaskStatistics = taskStats,
                TopEmployees = topEmployees,
                SalesByRegion = salesByRegion,
                GeneratedAt = DateTime.UtcNow
            });
        }

        // POST api/analytics/record
        [HttpPost("record")]
        public async Task<IActionResult> RecordAnalytics([FromBody] AnalyticsData data)
        {
            await _mongoService.RecordAnalyticsAsync(data);
            return Ok(new { message = "Analytics recorded." });
        }

        // GET api/analytics/{category}/{period}
        [HttpGet("{category}/{period}")]
        public async Task<IActionResult> GetAnalytics(string category, string period)
        {
            var data = await _mongoService.GetAnalyticsAsync(category, period);
            return Ok(data);
        }

        // GET api/analytics/aggregated/{metricName}
        [HttpGet("aggregated/{metricName}")]
        public async Task<IActionResult> GetAggregated(string metricName)
        {
            return Ok(await _mongoService.GetAggregatedAnalyticsAsync(metricName));
        }
    }
}