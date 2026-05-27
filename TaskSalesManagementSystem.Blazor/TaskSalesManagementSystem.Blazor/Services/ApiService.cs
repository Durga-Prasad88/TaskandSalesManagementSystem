// Week 9 Day 2 - HTTP API wrapper with JWT injection
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskSalesManagementSystem.Blazor.Services.Interfaces;

namespace TaskSalesManagementSystem.Blazor.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory _factory;

        private readonly AuthStateProvider _authState;

        private static readonly JsonSerializerOptions Options =
            new()
            {
                PropertyNameCaseInsensitive = true
            };

        public ApiService(
            IHttpClientFactory factory,
            AuthStateProvider authState)
        {
            _factory = factory;

            _authState = authState;
        }

        private async Task<HttpClient> GetClientAsync()
        {
            var client =
                _factory.CreateClient("BackendAPI");

            var token =
                await _authState.GetTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers
                    .AuthenticationHeaderValue(
                        "Bearer",
                        token);
            }

            return client;
        }

        // ============================
        // GET
        // ============================

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var client = await GetClientAsync();

            var response =
                await client.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return await response.Content
                .ReadFromJsonAsync<T>(Options);
        }

        // ============================
        // POST
        // ============================

        public async Task<T?> PostAsync<T>(
            string endpoint,
            object data)
        {
            var client =
                await GetClientAsync();

            var response =
                await client.PostAsJsonAsync(
                    endpoint,
                    data);

            // ============================
            // 429 Too Many Requests
            // ============================

            if (response.StatusCode ==
                HttpStatusCode.TooManyRequests)
            {
                throw new HttpRequestException(
                    "Too many requests",
                    null,
                    HttpStatusCode.TooManyRequests);
            }

            // ============================
            // 401 Unauthorized
            // ============================

            if (response.StatusCode ==
                HttpStatusCode.Unauthorized)
            {
                throw new HttpRequestException(
                    "Invalid credentials",
                    null,
                    HttpStatusCode.Unauthorized);
            }

            // ============================
            // OTHER ERRORS
            // ============================

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage =
                    await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Server Error {(int)response.StatusCode}: {errorMessage}");
            }

            return await response.Content
                .ReadFromJsonAsync<T>(Options);
        }

        // ============================
        // PUT
        // ============================

        public async Task<T?> PutAsync<T>(
            string endpoint,
            object data)
        {
            var client =
                await GetClientAsync();

            var response =
                await client.PutAsJsonAsync(
                    endpoint,
                    data);

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return await response.Content
                .ReadFromJsonAsync<T>(Options);
        }

        // ============================
        // DELETE
        // ============================

        public async Task<bool> DeleteAsync(
            string endpoint)
        {
            var client =
                await GetClientAsync();

            var response =
                await client.DeleteAsync(endpoint);

            return response.IsSuccessStatusCode;
        }
    }
}