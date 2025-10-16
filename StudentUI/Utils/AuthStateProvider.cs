using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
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

                var claims = new List<Claim>();

                AddIfPresent(claims, ClaimTypes.Email, await _localStorageService.GetItemAsStringAsync("email"));
                AddIfPresent(claims, ClaimTypes.Role, await _localStorageService.GetItemAsStringAsync("role"));
                AddIfPresent(claims, ClaimTypes.NameIdentifier, await _localStorageService.GetItemAsStringAsync("id"));

                if (!claims.Any())
                {
                    return anonymous;
                }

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

            JwtSecurityToken? jwtToken = null;

            try
            {
                jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
            }
            catch
            {
                // Token parse edilemezse email ile devam edilecek.
            }

            var claims = jwtToken?.Claims ?? new[] { new Claim(ClaimTypes.Email, email) };

            var identity = new ClaimsIdentity(claims, "jwtAuthType");
            var principal = new ClaimsPrincipal(identity);

            var authState = Task.FromResult(new AuthenticationState(principal));
            NotifyAuthenticationStateChanged(authState);
        }

        public void NotifyUserLogout()
        {
            _localStorageService.RemoveItemAsync("authToken");
            _localStorageService.RemoveItemAsync("email");
            _localStorageService.RemoveItemAsync("role");
            _localStorageService.RemoveItemAsync("id");

            var authState = Task.FromResult(anonymous);
            NotifyAuthenticationStateChanged(authState);
        }

        private static void AddIfPresent(ICollection<Claim> claims, string claimType, string? rawValue)
        {
            var value = CleanStoredString(rawValue);

            if (!string.IsNullOrWhiteSpace(value))
            {
                claims.Add(new Claim(claimType, value));
            }
        }

        private static string? CleanStoredString(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Replace("\\", string.Empty).Trim('"');
        }
    }
}
