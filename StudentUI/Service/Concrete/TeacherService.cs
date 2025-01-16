using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Forms;
using Newtonsoft.Json;
using StudentUI.Models;
using StudentUI.Service.Abstract;
using StudentUI.Utils;

namespace StudentUI.Service.Concrete
{
    public class TeacherService : ITeacherService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;
        private readonly AuthStateProvider _authState;

        public TeacherService(HttpClient httpClient, ILocalStorageService localStorageService, AuthStateProvider authState)
        {
            _httpClient = httpClient;
            _localStorageService = localStorageService;
            _authState = authState;
        }
        private async Task<string?> GetUserIdFromToken()
        {
            var authState = await _authState.GetAuthenticationStateAsync();
            var user = authState.User;

            var rawId = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var cleanedId = rawId?.Replace("\\", "").Trim('"');

            return cleanedId;
        }

        public Task AddCourse()
        {
            throw new NotImplementedException();
        }

        public Task DeleteCourse()
        {
            throw new NotImplementedException();
        }

        public async Task<List<CourseDTO>> MyCreatedCourses(string Id)
        {
            await SetAuthorizationHeader();

            if (Id == null)
            {
                throw new ArgumentNullException("id");
            }

            var res = await _httpClient.GetFromJsonAsync<List<CourseDTO>>($"api/teacher/getMyCourses?Id={Id}");

            return res ?? new List<CourseDTO>();

        }

        public async Task SetAuthorizationHeader()
        {
            var token = await _localStorageService.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}