using System.Collections.Generic;
using UniversiteNotTakip.Models;

namespace UniversiteNotTakip.Data
{
    
    public static class SampleData
    {
        public static List<Student> GetStudents() => new()
        {
            new Student { StudentId = 1, StudentNumber = "2024001", FirstName = "Ayşe", LastName = "Yılmaz" },
            new Student { StudentId = 2, StudentNumber = "2024002", FirstName = "Mehmet", LastName = "Demir" },
            new Student { StudentId = 3, StudentNumber = "2024003", FirstName = "Zeynep", LastName = "Kaya" },
            new Student { StudentId = 4, StudentNumber = "2024004", FirstName = "Can", LastName = "Öztürk" }
        };

        public static List<Course> GetCourses() => new()
        {
            new Course { CourseId = 1, CourseCode = "MAT101", CourseName = "Matematik I" },
            new Course { CourseId = 2, CourseCode = "PRG102", CourseName = "Programlamaya Giriş" },
            new Course { CourseId = 3, CourseCode = "VT103", CourseName = "Veritabanı Sistemleri" },
            new Course { CourseId = 4, CourseCode = "FIZ101", CourseName = "Fizik I" }
        };

        public static List<Enrollment> GetEnrollments() => new()
        {
            
            new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 1 },
            new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 2 },
            new Enrollment { EnrollmentId = 3, StudentId = 1, CourseId = 3 },

           
            new Enrollment { EnrollmentId = 4, StudentId = 2, CourseId = 1 },
            new Enrollment { EnrollmentId = 5, StudentId = 2, CourseId = 2 },

            
            new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 1 },
            new Enrollment { EnrollmentId = 7, StudentId = 3, CourseId = 4 },

            
            new Enrollment { EnrollmentId = 8, StudentId = 4, CourseId = 3 },
            new Enrollment { EnrollmentId = 9, StudentId = 4, CourseId = 4 }
        };

        public static List<Grade> GetGrades() => new()
        {
            new Grade { GradeId = 1, EnrollmentId = 1, GradeValue = 80 },
            new Grade { GradeId = 2, EnrollmentId = 2, GradeValue = 60 },
            

            new Grade { GradeId = 3, EnrollmentId = 4, GradeValue = 50 },    
            new Grade { GradeId = 4, EnrollmentId = 5, GradeValue = 49.99 },  

            new Grade { GradeId = 5, EnrollmentId = 6, GradeValue = 92 },
            

            new Grade { GradeId = 6, EnrollmentId = 8, GradeValue = 35 },
            new Grade { GradeId = 7, EnrollmentId = 9, GradeValue = 100 }
        };
    }
}
