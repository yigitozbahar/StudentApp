using System.Net.Http.Headers;
using Blazored.LocalStorage;
using StudentUI.Models;
using StudentUI.Service.Abstract;

namespace StudentUI.Service.Concrete
{
    public class AdminService : IAdminService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;

        public AdminService(HttpClient httpClient, ILocalStorageService localStorageService)
        {
            _httpClient = httpClient;
            _localStorageService = localStorageService;
        }
        public async Task SetAuthorizationHeader()
        {
            var token = await _localStorageService.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task DeleteBulkAsync(List<string> users)
        {
            await SetAuthorizationHeader();
            throw new NotImplementedException();
        }

        public async Task DeleteUserAsync(string Id)
        {
            await SetAuthorizationHeader();
            throw new NotImplementedException();
        }

        public async Task<List<UserInfoDTO>> GetAllUsersAsync()
        {
            await SetAuthorizationHeader();
            var users = await _httpClient.GetFromJsonAsync<List<UserInfoDTO>>("api/admin/userList");
            return users ?? new List<UserInfoDTO>();
        }

        public async Task UpdateUserAsync(UserInfoDTO user)
        {
            await SetAuthorizationHeader();
            throw new NotImplementedException();
        }

        public async Task<ResponseModel> RegisterTeacher(string Email, string Password, string Name)
        {
            {
                var registerRequest = new RegisterUser { Email = Email, Password = Password, Name = Name };

                var response = await _httpClient.PostAsJsonAsync("api/admin/registerTeacher", registerRequest);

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
}
