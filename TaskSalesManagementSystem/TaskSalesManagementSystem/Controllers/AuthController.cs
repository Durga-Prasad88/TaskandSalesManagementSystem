// Week 9 Day 2 - Authentication Controller with Role-Based Registration
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.RateLimiting;


namespace TaskSalesManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableRateLimiting("generalPolicy")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMongoService _mongoService;

        public AuthController(IAuthService authService, IMongoService mongoService)
        {
            _authService = authService;
            _mongoService = mongoService;
        }

        // POST api/auth/register - Admin only for elevated roles
        // CONTROLLER
        [HttpPost("register")]
        [AllowAnonymous]
        [EnableRateLimiting("loginPolicy")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _authService.RegisterAsync(dto);

                // MongoDB Logging
                try
                {
                    await _mongoService.AddLogAsync(
                        "Info",
                        $"New user registered: {dto.Email}",
                        "AuthController",
                        null,
                        "Register"
                    );
                }
                catch
                {
                    // Ignore MongoDB errors
                }

                return Ok(new
                {
                    success = true,
                    message = "User registered successfully",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Something went wrong.",
                    error = ex.Message
                });
            }
        }

        // POST api/auth/register-employee - Public self-registration as Employee
        [HttpPost("register-employee")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterEmployee([FromBody] RegisterDto dto)
        {
            dto.Role = "Employee"; // Force Employee role for self-registration
            var result = await _authService.RegisterAsync(dto);
            return Ok(result);
        }

        // POST api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("loginPolicy")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);

                if (result == null)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });
                }

                // Prevent crash if MongoDB logging fails
                try
                {
                    await _mongoService.AddLogAsync(
                        "Info",
                        $"User logged in: {dto.Email}",
                        "AuthController",
                        result.UserId,
                        "Login");
                }
                catch
                {
                    // Ignore Mongo logging errors
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        // PUT api/auth/change-password
        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _authService.ChangePasswordAsync(userId, dto);
            if (!result) return BadRequest("Password change failed.");
            return Ok(new { message = "Password changed successfully." });
        }

        // POST api/auth/assign-role - Admin only
        [HttpPost("assign-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> AssignRole([FromBody] RoleAssignmentDto dto)
        {
            var result = await _authService.AssignRoleAsync(dto);
            if (!result) return NotFound();
            return Ok(new { message = $"Role '{dto.Role}' assigned successfully." });
        }

        // DELETE api/auth/revoke-role - Admin only
        [HttpDelete("revoke-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> RevokeRole([FromBody] RoleAssignmentDto dto)
        {
            var result = await _authService.RevokeRoleAsync(dto.UserId, dto.Role);
            if (!result) return NotFound();
            return Ok(new { message = $"Role '{dto.Role}' revoked successfully." });
        }

        // GET api/auth/me
        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Name = User.FindFirstValue(ClaimTypes.Name),
                Roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)
            });
        }

        [HttpGet("users")]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _authService.GetAllUsersAsync();

            return Ok(users);
        }
    }



    public class RoleAssignmentDto
    {
        public string UserId { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public decimal Salary { get; set; }
    }
}