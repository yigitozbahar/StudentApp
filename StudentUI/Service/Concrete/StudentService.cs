using Blazored.LocalStorage;
using System.Net.Http.Headers;
using StudentUI.Service.Abstract;
using Microsoft.AspNetCore.Components.Authorization;
using StudentUI.Utils;
using System.Security.Claims;
using MudBlazor;
using Microsoft.AspNetCore.Http.HttpResults;
using StudentUI.Models;
using Newtonsoft.Json.Linq;
using System.Net.Http.Json;

namespace StudentUI.Service.Concrete
{
    public class StudentService : IStudentService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;
        private readonly AuthStateProvider _authState;

        public StudentService(HttpClient httpClient, ILocalStorageService localStorageService, AuthStateProvider authState)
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

        public async Task<object> JoinCourseAsync(int courseId)
        {
            //await SetAuthorizationHeader();

            var Id = await GetUserIdFromToken();

            if(string.IsNullOrEmpty(Id))
            {
                return null;
            }

            var joinCourse = new JoinCourse
            {
                studentId = Id,
                courseId = courseId
            };

            var response = await _httpClient.PostAsJsonAsync("api/students/joinCourse", joinCourse);

            if (response.IsSuccessStatusCode)
            {
                return joinCourse;
            }
            else
            {
                return null;
            }
        }
        public async Task<bool> IsInCourseAsync(int courseId)
        {
            var Id = await GetUserIdFromToken();

            if (string.IsNullOrEmpty(Id))
            {
                return false;
            }



            var response = await _httpClient.GetFromJsonAsync<bool>($"api/students/isInCourse?Id={Id}&courseId={courseId}");

            return response;
        }

        public Task GetMyCoursesAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> LeaveCourseAsync(int courseId)
        {
            var Id = await GetUserIdFromToken();

            if (string.IsNullOrEmpty(Id))
            {
                return null;
            }

            var joinCourse = new JoinCourse
            {
                studentId = Id,
                courseId = courseId
            };

            var response = await _httpClient.DeleteAsync($"api/students/leaveCourse?Id={Id}&courseId={courseId}");

            if (response.IsSuccessStatusCode)
            {
                return joinCourse;
            }
            else
            {
                return null;
            }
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
