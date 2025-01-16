using System.Net.Http;
using System.Net.Http.Headers;
using Blazored.LocalStorage;
using StudentUI.Models;
using StudentUI.Service.Abstract;

namespace StudentUI.Service.Concrete
{
    public class CourseService : ICourseService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;

        public CourseService(HttpClient httpClient, ILocalStorageService localStorageService)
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

        public async Task<List<CourseDTO>> GetAllCoursesAsync()
        {
            await SetAuthorizationHeader();

            var response = await _httpClient.GetFromJsonAsync<List<CourseDTO>>("api/course");
            return response ?? new List<CourseDTO>();
        }

        public async Task<CourseDetailsDTO> GetCourseDetails(int courseId)
        {
            await SetAuthorizationHeader();

            var course = await _httpClient.GetFromJsonAsync<CourseDetailsDTO>($"api/course/details/{courseId}");
            return course ?? new CourseDetailsDTO();
        }

        public async Task<List<StudentForCourseDetailDTO>> GetStudentForCourseDetail(int courseId)
        {
            await SetAuthorizationHeader();

            var students = await _httpClient.GetFromJsonAsync<List<StudentForCourseDetailDTO>>($"api/course/courseStudents/{courseId}");

            return students ?? new List<StudentForCourseDetailDTO> { new StudentForCourseDetailDTO() };
        }
    }
}
