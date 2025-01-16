using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using StudentApi.Entities;
using StudentApi.Repos;
using StudentApi.Repos.Concrete;
using StudentApi.Repos.Concrete.Base;
using StudentApi.Repos.Interface;
using StudentApi.Service.Abstract;
using StudentApi.Service.Concrete;

namespace StudentApi.Extensions
{
    public static class ServicesExtensions
    {

        public static void AddConfigExtensions(this IServiceCollection services) 
        {
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAdminRepository, AdminRepository>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IExcelRepository, ExcelRepository>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ITeacherRepository, TeacherRepository>();
            services.AddScoped<ITeacherService, TeacherService>();


        }
    }
 
    
}