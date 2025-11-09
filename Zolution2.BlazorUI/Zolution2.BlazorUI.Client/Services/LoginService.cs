using System.Net.Http.Json;
using Zolution2.BlazorUI.Models;

namespace Zolution2.BlazorUI.Services
{
    public interface IAuthService
    {
        Task<AuthResponse?> Login(LoginRequest request);
        Task Logout();
    }

    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResponse?> Login(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }

            // Handle 401 Unauthorized or other errors
            return null;
        }

        public Task Logout()
        {
            // For now, this just needs to be called to clear the token later
            return Task.CompletedTask;
        }
    }
}