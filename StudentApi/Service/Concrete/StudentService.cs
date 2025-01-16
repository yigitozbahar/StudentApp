using System.Collections.Generic;
using StudentApi.Entities;
using StudentApi.Models;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;

namespace StudentApi.Service.Concrete
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task AddStudentToCourseAsync(int courseId, string studentId)
        {
            await _studentRepository.AddStudentToCourseAsync(courseId, studentId);
        }

        public async Task<IEnumerable<object>> GetJoinedCoursesAsync(string Id)
        {
            return await _studentRepository.GetJoinedCoursesAsync(Id);
        }

        public async Task<bool> IsInCourseAsync(int courseId, string Id)
        {
            return await _studentRepository.IsInCourseAsync(courseId, Id);
        }

        public async Task RemoveStudentFromCourseAsync(int courseId, string studentId)
        {
            await _studentRepository.RemoveStudentFromCourseAsync(courseId, studentId);
        }

        //public Task AddBulkAsync(List<Student> students)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<Student?> GetStudentByIdAsync(int Id)
        //{
        //    throw new NotImplementedException();
        //}


        //public Task UpdateStudentAsync(Student student)
        //{
        //    throw new NotImplementedException();
        //}

        //public async Task<Student?> GetStudentByIdAsync(int Id)
        //{
        //    return await _studentRepository.GetByIdAsync(Id);
        //}
        //public async Task AddBulkAsync(List<Student> students)
        //{
        //    await _studentRepository.AddBulkAsync(students);
        //}

        //public async Task UpdateStudentAsync(Student student)
        //{
        //    await _studentRepository.UpdateAsync(student);
        //}

        //public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        //{
        //    return await _studentRepository.GetAllAsync();
        //}

        //public async Task AddStudentAsync(Student student)
        //{
        //    await _studentRepository.AddAsync(student);

        //}

        //public async Task DeleteStudentAsync(int studentId)
        //{
        //    await _studentRepository.DeleteAsync(studentId);
        //}

        //public async Task<BasePagingResponse<List<Student>>> GetPagedStudentsAsync(int startIndex, int count)
        //{
        //    return await _studentRepository.GetStudentsPageAsync(startIndex, count);
        //}

        //public async Task DeleteBulkAsync(List<int> studentIds)
        //{
        //    var studentsToDelete = await _studentRepository.GetAllAsync();
        //    var selectedStudents = studentsToDelete.Where(s => studentIds.Contains(s.Id)).ToList();

        //    if (!selectedStudents.Any())
        //    {
        //        return;
        //    }

        //    await _studentRepository.DeleteBulkAsync(selectedStudents);
        //}
    }
}
