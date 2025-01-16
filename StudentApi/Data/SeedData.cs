
// using System.Security.Cryptography.X509Certificates;
// using Microsoft.EntityFrameworkCore;
// using StudentApi.Entities;
// namespace StudentApi.Data
// {
//     public static class SeedData
//     {
//         public static void Initialize(IApplicationBuilder app)
//         {
//             var context = app.ApplicationServices.CreateScope().ServiceProvider.GetService<DataContext>();

//             if (context != null)
//             {
//                 if(context.Database.GetPendingMigrations().Any())
//                 {
//                     context.Database.Migrate();
//                 }

//                 if(!context.Students.Any())
//                 {
//                     context.Students.AddRange(
//                         new Student { StudentId = 1, FirstName = "Yiğit", LastName = "Özbahar", Email = "yigitozbahar@gmail.com"},
//                         new Student { StudentId = 2, FirstName = "Aylin", LastName = "Erdem", Email = "aylinerdem@gmail.com"},
//                         new Student { StudentId = 3, FirstName = "Çağan", LastName = "Ünalan", Email = "caganunalan@gmail.com"},
//                         new Student { StudentId = 4, FirstName = "Kaan", LastName = "Özbahar", Email = "kaanozbahar@gmail.com"}
//                     );
//                     context.SaveChanges();
//                 }
//                 if(!context.Courses.Any())
//                 {
//                     context.Courses.AddRange(
//                         new Course { CourseId = 1, CourseName = "Dotnet" },
//                         new Course { CourseId = 2, CourseName = "Java"}
//                     );
//                     context.SaveChanges();
//                 }
//                 if(!context.CourseLogs.Any())
//                 {
//                     context.CourseLogs.AddRange(
//                         new CourseLog { CourseId = 1 , StudentId = 1},
//                         new CourseLog { CourseId = 1 , StudentId = 2},
//                         new CourseLog { CourseId = 1 , StudentId = 3},
//                         new CourseLog { CourseId = 1 , StudentId = 4},
//                         new CourseLog { CourseId = 2 , StudentId = 2},
//                         new CourseLog { CourseId = 2 , StudentId = 4}
//                     );
//                     context.SaveChanges();
//                 }
//             }
//         }
//     }
// }