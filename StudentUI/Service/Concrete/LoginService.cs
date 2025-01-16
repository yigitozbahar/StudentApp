using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using StudentUI.Models;
using StudentUI.Service.Abstract;
using StudentUI.Utils;

namespace StudentUI.Service.Concrete
{
    public class LoginService : ILoginService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;
        private readonly AuthStateProvider _authStateProvider;

        public LoginService(HttpClient httpClient, ILocalStorageService localStorageService, AuthStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _localStorageService = localStorageService;
            _authStateProvider = authStateProvider;
        }

        public async Task<LoginResponse> Login(string email, string password)
        {
            var loginRequest = new LoginRequestModel
            {
                Email = email,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("api/user/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                return result ?? new LoginResponse { Success = false, Message = "Response Hatası" };
            }
            else
            {
                return new LoginResponse { Success = false, Message = "Kullanıcı adı veya şifre yanlış." };
            }
        }

        public async Task Logout()
        {
            await _localStorageService.RemoveItemAsync("authToken");
            await _localStorageService.RemoveItemAsync("email");

            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            _authStateProvider.NotifyUserLogout();

            _httpClient.DefaultRequestHeaders.Authorization = null;
        }



        public async Task<ResponseModel> RegisterStudent(string Email, string Password, string Name)
        {
            var registerRequest = new RegisterUser { Email = Email, Password = Password , Name = Name};

            var response = await _httpClient.PostAsJsonAsync("api/user/registerStudent", registerRequest);

            if (response.IsSuccessStatusCode)
            {
                var res = await response.Content.ReadFromJsonAsync<ResponseModel>();
                return res ?? new ResponseModel { Success = false, Message = "İşlem Hatası." };
            }
            else
            {
                return new ResponseModel { Success = false, Message = "İşlem Hatası" };
            }
        }
    }
}