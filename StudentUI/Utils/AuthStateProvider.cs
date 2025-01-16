using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace StudentUI.Utils
{

    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly HttpClient _httpClient;
        private readonly AuthenticationState anonymous;

        public AuthStateProvider(ILocalStorageService localStorageService, HttpClient httpClient)
        {
            _localStorageService = localStorageService;
            _httpClient = httpClient;
            anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        public async override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var apiToken = await _localStorageService.GetItemAsStringAsync("authToken");
            
                if (string.IsNullOrEmpty(apiToken))
                {
                    return anonymous; 
                }
                //_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiToken);

                string email = await _localStorageService.GetItemAsStringAsync("email");
                string role = await _localStorageService.GetItemAsStringAsync("role");
                string id = await _localStorageService.GetItemAsStringAsync("id");
                var claims = new[] { new Claim(ClaimTypes.Email, email), new Claim(ClaimTypes.Role, role), new Claim(ClaimTypes.NameIdentifier, id) };
                var identity = new ClaimsIdentity(claims, "jwtAuthType");
                var principal = new ClaimsPrincipal(identity);

                return new AuthenticationState(principal);
            }
            catch
            {
                return anonymous;
            }
        }
        public static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            var roles = keyValuePairs["roles"]?.ToString()?.Split(',');
            var claims = roles?.Select(role => new Claim(ClaimTypes.Role, role)) ?? Enumerable.Empty<Claim>();
            return keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()));
        }

        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }

        public void NotifyUserLogin(string token, string email)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var claims = new[] { new Claim(ClaimTypes.Email, email)};
            var identity = new ClaimsIdentity(claims, "jwtAuthType");
            var principal = new ClaimsPrincipal(identity);

            var authState = Task.FromResult(new AuthenticationState(principal));
            NotifyAuthenticationStateChanged(authState);
        }

        public void NotifyUserLogout()
        {
            _localStorageService.RemoveItemAsync("authToken");
            _localStorageService.RemoveItemAsync("email");

            var authState = Task.FromResult(anonymous);
            NotifyAuthenticationStateChanged(authState);
        }
    }
}
