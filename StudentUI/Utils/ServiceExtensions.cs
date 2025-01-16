using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace StudentUI.Utils
{
        public static class ServiceExtensions
        {
            public static void AddTokenAuthenticationStateProvider(this IServiceCollection services)
            {
                services.AddScoped<AuthStateProvider>();
                services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<AuthStateProvider>());
            }
        }
    }
