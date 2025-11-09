namespace Zolution2.BlazorUI.Client.Services
{

    using Blazored.LocalStorage;
    using Microsoft.AspNetCore.Components.Authorization;
    using System.Security.Claims;
    using System.Text.Json;
    public class JwtAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly HttpClient _httpClient;
        private readonly string TokenKey = "authToken";

        public JwtAuthenticationStateProvider(ILocalStorageService localStorageService, HttpClient httpClient)
        {
            _localStorageService = localStorageService;
            _httpClient = httpClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var savedToken = await _localStorageService.GetItemAsStringAsync(TokenKey);

            if (string.IsNullOrEmpty(savedToken))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var claims = ParseClaimsFromJwt(savedToken);
            var identity = new ClaimsIdentity(claims, "JwtAuth");
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", savedToken);

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }

        // Call this method after a successful login
        public void NotifyUserLogin(string token)
        {
            var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(ParseClaimsFromJwt(token), "JwtAuth"));
            var authState = Task.FromResult(new AuthenticationState(authenticatedUser));
            NotifyAuthenticationStateChanged(authState);

            _localStorageService.SetItemAsStringAsync(TokenKey, token);
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        // Call this method on logout
        public void NotifyUserLogout()
        {
            var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
            var authState = Task.FromResult(new AuthenticationState(anonymousUser));
            NotifyAuthenticationStateChanged(authState);

            _localStorageService.RemoveItemAsync(TokenKey);
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        // Helper method to extract claims from JWT (You'll need a proper decoder for this)
        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            // NOTE: A more robust implementation should use a proper JWT library. 
            // This simple decode is often sufficient for Blazor WASM.
            var claims = new List<Claim>();
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            if (keyValuePairs != null)
            {
                // Map JWT standard claim names to .NET ClaimTypes
                if (keyValuePairs.TryGetValue("sub", out var sub)) claims.Add(new Claim(ClaimTypes.NameIdentifier, sub.ToString()!));
                if (keyValuePairs.TryGetValue("email", out var email)) claims.Add(new Claim(ClaimTypes.Email, email.ToString()!));
                if (keyValuePairs.TryGetValue("unique_name", out var username)) claims.Add(new Claim(ClaimTypes.Name, username.ToString()!));

                // Handle roles (if they are passed as 'role' in the JWT)
                if (keyValuePairs.TryGetValue("role", out var roleElement))
                {
                    if (roleElement is JsonElement roleJson)
                    {
                        if (roleJson.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var role in roleJson.EnumerateArray())
                            {
                                claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
                            }
                        }
                        else
                        {
                            claims.Add(new Claim(ClaimTypes.Role, roleElement.ToString()!));
                        }
                    }
                }
            }
            return claims;
        }

        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}