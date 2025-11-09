using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Zolution2.BlazorUI.Client.Services;
using Zolution2.BlazorUI.Services;

namespace Zolution2.BlazorUI.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddAuthenticationStateDeserialization();

            // Register the JwtAuthenticationStateProvider as the AuthenticationStateProvider
            builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            // Named HttpClient for the Web API
            builder.Services.AddHttpClient("WebAPI.Client", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7186/");
            });

            // Provide an HttpClient instance (created from the named client) so constructors expecting HttpClient resolve correctly.
            // This line is the key fix: it makes HttpClient injectable for AuthService and JwtAuthenticationStateProvider.
            builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("WebAPI.Client"));

            await builder.Build().RunAsync();
        }
    }
}