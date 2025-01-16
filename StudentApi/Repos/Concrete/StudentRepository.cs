using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class StudentRepository : Repository<IdentityContext>, IStudentRepository
    {
        private readonly IdentityContext _identityContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentRepository(
            IdentityContext identityContext,
            UserManager<ApplicationUser> userManager) : base(identityContext)
        {
            _identityContext = identityContext;
            _userManager = userManager;
        }

        public async Task AddStudentToCourseAsync(int courseId, string studentId)
        {
            var course = await _identityContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return;

            var student = await _userManager.FindByIdAsync(studentId);
            if (student == null || !await _userManager.IsInRoleAsync(student, "Student")) return;

            var isStudentAdded = await _identityContext.CourseStudents
                .AnyAsync(cs => cs.CourseId == courseId && cs.StudentId == studentId);
            if (isStudentAdded) return;

            var courseStudent = new CourseStudent
            {
                CourseId = courseId,
                StudentId = studentId
            };

            _identityContext.CourseStudents.Add(courseStudent);
            await _identityContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<object>> GetJoinedCoursesAsync(string Id)
        {
            var courses = await _identityContext.Courses
                .Where(c => c.CourseStudents.Any(cs => cs.StudentId == Id))
                .Include(c => c.Teacher)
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

        public async Task<bool> IsInCourseAsync(int courseId, string Id)
        {
            var isStudentAdded = await _identityContext.CourseStudents
                .AnyAsync(cs => cs.CourseId == courseId && cs.StudentId == Id);
            if (isStudentAdded) return true;

            else return false;
        }

        public async Task RemoveStudentFromCourseAsync(int courseId, string studentId)
        {
            var courseStudent = await _identityContext.CourseStudents
                .FirstOrDefaultAsync(cs => cs.CourseId == courseId && cs.StudentId == studentId);

            if (courseStudent == null) return;

            _identityContext.CourseStudents.Remove(courseStudent);
            await _identityContext.SaveChangesAsync();
        }

        //public async Task<BasePagingResponse<List<Student>>> GetStudentsPageAsync(int skip, int take)
        //{
        //    var data = await _identityContext.Students
        //          .Skip(skip)
        //          .Take(take)
        //          .ToListAsync();
        //    var totalCount = _identityContext.Students.Count();
        //    return new BasePagingResponse<List<Student>>() { Data = data, TotalCount = totalCount, IsSuccess = true };
        //}
    }
}