using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete.Base;
using StudentApi.Repos.Interface;
using Microsoft.AspNetCore.Identity;

namespace StudentApi.Repos.Concrete
{
    public class TeacherRepository : Repository<IdentityContext>, ITeacherRepository
    {
        private readonly IdentityContext _identityContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherRepository(
            IdentityContext identityContext,
            UserManager<ApplicationUser> userManager) : base(identityContext)
        {
            _identityContext = identityContext;
            _userManager = userManager;
        }

        public async Task<Course> AddCourseAsync(CourseDTO course)
        {
            var teacher = await _userManager.FindByIdAsync(course.TeacherId);
            if (teacher == null || !await _userManager.IsInRoleAsync(teacher, "Teacher"))
            {
                return null;
            }

            var newCourse = new Course
            {
                Name = course.Name,
                TeacherId = course.TeacherId,
                Description = course.Description
            };

            _identityContext.Courses.Add(newCourse);
            await _identityContext.SaveChangesAsync();

            return newCourse;
        }

        public async Task DeleteCourseAsync(int Id)
        {
            var course = await _identityContext.Courses
                .Include(c => c.CourseStudents)
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (course == null) return;

            _identityContext.CourseStudents.RemoveRange(course.CourseStudents);
            _identityContext.Courses.Remove(course);
            await _identityContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<object>> GetCreatedCoursesAsync(string Id)
        {
            var courses = await _identityContext.Courses
                .Include(c => c.Teacher)
                .Where(t => t.TeacherId == Id)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.TeacherId,
                    Teacher = new
                    {
                        c.Teacher.Name,
                        c.Teacher.Email
                    }
                })
                .ToListAsync();

            return courses;
        }
    }
}
