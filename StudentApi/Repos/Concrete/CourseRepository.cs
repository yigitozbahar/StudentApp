using System.Collections;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete.Base;
using StudentApi.Repos.Interface;
using Microsoft.AspNetCore.Identity;

namespace StudentApi.Repos.Concrete
{
    public class CourseRepository : Repository<IdentityContext>, ICourseRepository
    {
        private readonly IdentityContext _identityContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public CourseRepository(
            IdentityContext identityContext,
            UserManager<ApplicationUser> userManager) : base(identityContext)
        {
            _identityContext = identityContext;
            _userManager = userManager;
        }

        public async Task<IEnumerable<object>> GetAllCoursesAsync()
        {
            var courses = await _identityContext.Courses
                .Include(c => c.Teacher)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Description,
                    s.TeacherId,
                    Teacher = new
                    {
                        s.Teacher.Name,
                        s.Teacher.Email
                    }
                })
                .ToListAsync();

            return courses;
        }

        public async Task<CourseDetailsDTO> GetCourseDetailsAsync(int courseId)
        {
            var course = await _identityContext.Courses
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return null;

            return new CourseDetailsDTO
            {
                CourseId = course.Id,
                CourseName = course.Name,
                Description = course.Description,
                TeacherName = course.Teacher.Name,
                TeacherId = course.Teacher.Id
            };
        }

        public async Task<IEnumerable<object>> GetCourseStudentsAsync(int courseId)
        {
            var students = await (from cs in _identityContext.CourseStudents
                                join user in _userManager.Users on cs.StudentId equals user.Id
                                where cs.CourseId == courseId
                                select new
                                {
                                    user.Name,
                                    user.Email
                                }).ToListAsync();

            return students;
        }
    }
}
