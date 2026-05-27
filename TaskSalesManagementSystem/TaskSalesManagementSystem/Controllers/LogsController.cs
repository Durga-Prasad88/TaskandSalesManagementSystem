// Week 9 Day 3 - Logs Controller for MongoDB Log Retrieval (Admin Only)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    [EnableRateLimiting("analyticsPolicy")]
    public class LogsController : ControllerBase
    {
        private readonly IMongoService _mongoService;

        public LogsController(IMongoService mongoService)
        {
            _mongoService = mongoService;
        }

        // GET api/logs
        [HttpGet]
        public async Task<IActionResult> GetLogs(
            [FromQuery] string? level,
            [FromQuery] DateTime? from,
            [FromQuery] int limit = 100)
        {
            var logs = await _mongoService.GetLogsAsync(level, from, limit);
            return Ok(logs);
        }

        // GET api/logs/activity-report
        [HttpGet("activity-report")]
        public async Task<IActionResult> GetActivityReport(
            [FromQuery] string userId,
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            var report = await _mongoService.GetUserActivityReportAsync(userId, from, to);
            return Ok(report);
        }
    }
}