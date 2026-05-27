// Week 9 Day 1 - Authentication Service with JWT Token Generation
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskSalesManagementSystem.Controllers;
using TaskSalesManagementSystem.Data;
using TaskSalesManagementSystem.DTOs;
using TaskSalesManagementSystem.Models.SQL;
using TaskSalesManagementSystem.Services.Interfaces;

namespace TaskSalesManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public AuthService(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, IConfiguration config, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _config = config;
            _context = context;
        }

        // AUTH SERVICE
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);

            if (existing != null)
            {
                throw new InvalidOperationException("Email already in use.");
            }

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }

            // EVERY NEW USER GETS ONLY "User" ROLE
            var roleExists = await _roleManager.RoleExistsAsync("User");

            if (!roleExists)
            {
                throw new InvalidOperationException("Default role 'User' does not exist.");
            }

            await _userManager.AddToRoleAsync(user, "User");

            return await GenerateTokenResponseAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new UnauthorizedAccessException("Invalid email or password.");

            return await GenerateTokenResponseAsync(user);
        }

        public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            return result.Succeeded;
        }

        public async Task<bool>
    AssignRoleAsync(RoleAssignmentDto dto)
        {
            var user = await _userManager
                .FindByIdAsync(dto.UserId);

            if (user == null)
                return false;

            // REMOVE OLD ROLES
            var currentRoles =
                await _userManager.GetRolesAsync(user);

            if (currentRoles.Any())
            {
                await _userManager
                    .RemoveFromRolesAsync(
                        user,
                        currentRoles);
            }

            // ADD NEW ROLE
            var result =
                await _userManager
                    .AddToRoleAsync(user, dto.Role);

            if (!result.Succeeded)
                return false;

            // CHECK EMPLOYEE
            var existingEmployee =
                await _context.Employees
                    .FirstOrDefaultAsync(e =>
                        e.Email == user.Email);

            // EMPLOYEE ROLE
            if (dto.Role == "Employee")
            {
                if (existingEmployee == null)
                {
                    var employee = new Employee
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email ?? "",

                        Department = dto.Department,

                        Position = dto.Position,

                        Salary = dto.Salary,

                        Role = dto.Role,

                        HireDate = DateTime.UtcNow
                    };

                    _context.Employees.Add(employee);
                }
                else
                {
                    existingEmployee.Department =
                        dto.Department;

                    existingEmployee.Position =
                        dto.Position;

                    existingEmployee.Salary =
                        dto.Salary;

                    existingEmployee.Role =
                        dto.Role;
                }
            }
            else
            {
                // IMPORTANT FIX
                // DO NOT DELETE EMPLOYEE

                if (existingEmployee != null)
                {
                    existingEmployee.Role =
                        dto.Role;
                }
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RevokeRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var result = await _userManager.RemoveFromRoleAsync(user, role);
            return result.Succeeded;
        }

        // Week 9 Day 1 - JWT Token Generation
        private async Task<AuthResponseDto> GenerateTokenResponseAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var expiry = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpiryInMinutes"]!));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = Guid.NewGuid().ToString(),
                Expiry = expiry,
                UserId = user.Id,
                Email = user.Email!,
                FullName = $"{user.FirstName} {user.LastName}",
                Roles = roles
            };
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserResponseDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new UserResponseDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    Roles = roles
                });
            }

            return result;
        }
    }
}