// Week 9 Day 1 - JWT Auth State Provider
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using TaskSalesManagementSystem.Blazor.Models;

namespace TaskSalesManagementSystem.Blazor.Services
{
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private static readonly AuthenticationState Anonymous =
            new(new ClaimsPrincipal(new ClaimsIdentity()));

        public AuthStateProvider(ILocalStorageService localStorage)
            => _localStorage = localStorage;

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync("authToken");
                if (string.IsNullOrEmpty(token)) return Anonymous;

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                if (jwt.ValidTo < DateTime.UtcNow)
                {
                    await _localStorage.RemoveItemAsync("authToken");
                    return Anonymous;
                }

                var identity = new ClaimsIdentity(jwt.Claims, "jwt");
                return new AuthenticationState(new ClaimsPrincipal(identity));
            }
            catch { return Anonymous; }
        }

        public async Task MarkUserAsAuthenticated(AuthResponse response)
        {
            await _localStorage.SetItemAsync("authToken", response.Token);
            await _localStorage.SetItemAsync("userInfo",
                JsonSerializer.Serialize(response));

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(response.Token);
            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("userInfo");
            NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
        }

        public async Task<UserInfo?> GetCurrentUserAsync()
        {
            var json = await _localStorage.GetItemAsync("userInfo");
            if (string.IsNullOrEmpty(json)) return null;
            return JsonSerializer.Deserialize<UserInfo>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<string?> GetTokenAsync()
            => await _localStorage.GetItemAsync("authToken");
    }
}