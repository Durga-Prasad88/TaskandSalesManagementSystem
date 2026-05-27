// Week 9 Day 4 - Tasks Controller with Scheduler Integration
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.MongoDB;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IMongoService _mongoService;

        public TasksController(ITaskService taskService, IMongoService mongoService)
        {
            _taskService = taskService;
            _mongoService = mongoService;
        }

        // GET api/tasks
        [HttpGet]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetAll([FromQuery] TaskFilterDto filter)
        {
            var tasks = await _taskService.GetAllAsync(filter);
            var total = await _taskService.GetTotalCountAsync(filter);
            return Ok(new { Data = tasks, Total = total });
        }

        // GET api/tasks/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            return task == null ? NotFound() : Ok(task);
        }

        // GET api/tasks/employee/{employeeId}
        [HttpGet("employee/{employeeId}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            return Ok(await _taskService.GetByEmployeeAsync(employeeId));
        }

        // GET api/tasks/statistics
        [HttpGet("statistics")]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<IActionResult> GetStatistics()
        {
            return Ok(await _taskService.GetTaskStatisticsAsync());
        }

        // POST api/tasks
        [HttpPost]
        [Authorize(Policy = "AdminOrManager")]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var task = await _taskService.CreateAsync(dto, userId);
            await _mongoService.AddLogAsync("Info", $"Task created: {task.Title}",
                "TasksController", userId, "CreateTask");
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        // PUT api/tasks/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            var task = await _taskService.UpdateAsync(id, dto);
            return task == null ? NotFound() : Ok(task);
        }

        // DELETE api/tasks/{id} - Admin only
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        // POST api/tasks/{id}/feedback
        [HttpPost("{id}/feedback")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> AddFeedback(int id, [FromBody] FeedbackDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var feedback = new UserFeedback
            {
                TaskId = id,
                UserId = userId,
                UserName = User.FindFirstValue(ClaimTypes.Name) ?? "",
                Rating = dto.Rating,
                Comment = dto.Comment,
                Category = dto.Category
            };
            await _mongoService.AddFeedbackAsync(feedback);
            return Ok(new { message = "Feedback submitted." });
        }

        // GET api/tasks/{id}/feedback
        [HttpGet("{id}/feedback")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetFeedback(int id)
        {
            var feedbacks = await _mongoService.GetFeedbackByTaskAsync(id);
            var avgRating = await _mongoService.GetAverageRatingByTaskAsync(id);
            return Ok(new { Feedbacks = feedbacks, AverageRating = avgRating });
        }
    }

    public class FeedbackDto
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }
}