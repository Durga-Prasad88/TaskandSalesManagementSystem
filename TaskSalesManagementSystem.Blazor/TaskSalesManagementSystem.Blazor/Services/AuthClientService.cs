// Week 9 Day 2 - Auth client matching your backend endpoints
using TaskSalesManagementSystem.Blazor.Models;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    public interface IAuthClientService
    {
        Task<(bool Success, string Message)> LoginAsync(LoginModel model);
        Task<(bool Success, string Message)> RegisterAsync(RegisterModel model);
        Task LogoutAsync();
        Task<List<UserResponse>?> GetAllUsersAsync();
        Task<bool> AssignRoleAsync(RoleAssignmentModel model);
        Task<UserInfo?> GetCurrentUserAsync();
    }

    public class AuthClientService : IAuthClientService
    {
        private readonly IApiService _api;
        private readonly AuthStateProvider _authState;

        public AuthClientService(IApiService api, AuthStateProvider authState)
        {
            _api = api;
            _authState = authState;
        }

        public async Task<(bool Success, string Message)> LoginAsync(LoginModel model)
        {
            try
            {
                var response =
                    await _api.PostAsync<AuthResponse>(
                        "api/auth/login",
                        model);

                if (response?.Token != null)
                {
                    await _authState.MarkUserAsAuthenticated(response);

                    return (true, "Login successful");
                }

                return (false, "Invalid credentials");
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode ==
                    System.Net.HttpStatusCode.TooManyRequests)
                {
                    return (false, "Too many requests");
                }

                if (ex.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, "Invalid credentials");
                }

                return (false, ex.Message);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterModel model)
        {
            try
            {
                // matches POST api/auth/register (AllowAnonymous in your backend)
                var response = await _api.PostAsync<object>("api/auth/register", model);
                return response != null
                    ? (true, "Registration successful")
                    : (false, "Registration failed");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task LogoutAsync()
            => await _authState.MarkUserAsLoggedOut();

        public async Task<List<UserResponse>?> GetAllUsersAsync()
            => await _api.GetAsync<List<UserResponse>>("api/auth/users");

        public async Task<bool> AssignRoleAsync(RoleAssignmentModel model)
        {
            var result = await _api.PostAsync<object>("api/auth/assign-role", model);
            return result != null;
        }

        public async Task<UserInfo?> GetCurrentUserAsync()
        {
            return await _authState.GetCurrentUserAsync();
        }
    }
}