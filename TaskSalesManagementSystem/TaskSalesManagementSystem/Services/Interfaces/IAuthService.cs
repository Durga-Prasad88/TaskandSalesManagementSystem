// Week 9 Day 1 - Auth Service Interface
using TaskSalesManagementSystem.Controllers;
using TaskSalesManagementSystem.DTOs;

namespace TaskSalesManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        // Every newly registered user will get default "User" role
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto);

        // Admin role management
        Task<bool> AssignRoleAsync(RoleAssignmentDto dto);


        Task<bool> RevokeRoleAsync(string userId, string role);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    }
}