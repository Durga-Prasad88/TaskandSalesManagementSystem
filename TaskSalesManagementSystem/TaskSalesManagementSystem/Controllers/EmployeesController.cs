// Week 9 Day 4 - Employees Controller with Role-Based Access Control
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [EnableRateLimiting("generalPolicy")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IMongoService _mongoService;

        public EmployeesController(
            IEmployeeService employeeService,
            IMongoService mongoService
        )
        {
            _employeeService = employeeService;
            _mongoService = mongoService;
        }

        // GET api/employees
        [HttpGet]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _employeeService.GetAllAsync());
        }

        // GET api/employees/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);

            return employee == null
                ? NotFound()
                : Ok(employee);
        }

        // GET api/employees/department/{dept}
        [HttpGet("department/{dept}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetByDepartment(string dept)
        {
            return Ok(await _employeeService.GetByDepartmentAsync(dept));
        }

        // GET api/employees/{id}/performance
        [HttpGet("{id}/performance")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetPerformance(int id)
        {
            return Ok(await _employeeService.GetPerformanceSummaryAsync(id));
        }

        // POST api/employees
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
        {
            var employee = await _employeeService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee
            );
        }

        // PUT api/employees/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateEmployeeDto dto
        )
        {
            var employee = await _employeeService.UpdateAsync(id, dto);

            return employee == null
                ? NotFound()
                : Ok(employee);
        }

        // DELETE api/employees/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _employeeService.DeleteAsync(id);

            return result
                ? NoContent()
                : NotFound();
        }

        [HttpGet("by-email/{email}")]
        [Authorize(Policy = "AllUsers")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var employee = await _employeeService
                .GetByEmailAsync(email);

            return employee == null
                ? NotFound()
                : Ok(employee);
        }
    }
}