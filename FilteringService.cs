using System;
using System.Collections.Generic;
using System.Linq;
using UniversiteNotTakip.Models;

namespace UniversiteNotTakip.Services
{
    public enum SuccessStatus
    {
        Basarili,          
        Basarisiz,         
        Degerlendirilmedi  
    }

    public class GradeReportItem
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public double? GradeValue { get; set; }
        public bool IsGradeValid { get; set; } = true;
        public SuccessStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }

    public class FilterSummary
    {
        public int TotalCount { get; set; }
        public int SuccessfulCount { get; set; }
        public int FailedCount { get; set; }
        public int NotEvaluatedCount { get; set; }
        public int InvalidGradeCount { get; set; }
        public double? AverageOfGraded { get; set; }
    }

    
    public class FilteringService
    {
        public const double PassingScore = 50.0;
        public const double MinGrade = 0.0;
        public const double MaxGrade = 100.0;

        public List<GradeReportItem> BuildReport(
            IEnumerable<Student>? students,
            IEnumerable<Course>? courses,
            IEnumerable<Enrollment>? enrollments,
            IEnumerable<Grade>? grades)
        {
            if (students == null || courses == null || enrollments == null)
                return new List<GradeReportItem>();

            IEnumerable<Grade> safeGrades = grades ?? Enumerable.Empty<Grade>();

            var report =
                from e in enrollments
                join s in students on e.StudentId equals s.StudentId
                join c in courses on e.CourseId equals c.CourseId
                join g in safeGrades on e.EnrollmentId equals g.EnrollmentId into gradeGroup
                let latestGrade = gradeGroup.OrderByDescending(x => x.GradeId).FirstOrDefault()
                let gradeValue = latestGrade != null ? (double?)latestGrade.GradeValue : null
                let isValid = !gradeValue.HasValue || (gradeValue.Value >= MinGrade && gradeValue.Value <= MaxGrade)
                let status = DetermineStatus(gradeValue, isValid)
                select new GradeReportItem
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = s.StudentId,
                    StudentNumber = s.StudentNumber,
                    FullName = $"{s.FirstName} {s.LastName}".Trim(),
                    CourseId = c.CourseId,
                    CourseCode = c.CourseCode,
                    CourseName = c.CourseName,
                    GradeValue = gradeValue,
                    IsGradeValid = isValid,
                    Status = status,
                    StatusText = GetStatusText(status, isValid)
                };

            return report
                .OrderBy(r => r.CourseCode)
                .ThenBy(r => r.StudentNumber)
                .ToList();
        }

        
        public List<GradeReportItem> FilterByCourse(IEnumerable<GradeReportItem>? report, string? courseQuery)
        {
            if (report == null || string.IsNullOrWhiteSpace(courseQuery))
                return new List<GradeReportItem>();

            string query = courseQuery.Trim();

            return report
                .Where(r => r.CourseCode.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                            r.CourseName.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                .OrderBy(r => r.CourseCode)
                .ThenByDescending(r => r.GradeValue ?? -1)
                .ThenBy(r => r.StudentNumber)
                .ToList();
        }

        
        public List<GradeReportItem> FilterByCourseId(IEnumerable<GradeReportItem>? report, int courseId)
        {
            if (report == null || courseId <= 0)
                return new List<GradeReportItem>();

            return report
                .Where(r => r.CourseId == courseId)
                .OrderByDescending(r => r.GradeValue ?? -1)
                .ThenBy(r => r.StudentNumber)
                .ToList();
        }

        
        public List<GradeReportItem> FilterByStatus(IEnumerable<GradeReportItem>? report, SuccessStatus status)
        {
            if (report == null)
                return new List<GradeReportItem>();

            return status switch
            {
                SuccessStatus.Basarili => report
                    .Where(r => r.IsGradeValid && r.GradeValue.HasValue && r.GradeValue.Value >= PassingScore)
                    .OrderByDescending(r => r.GradeValue)
                    .ThenBy(r => r.CourseCode)
                    .ThenBy(r => r.StudentNumber)
                    .ToList(),

                SuccessStatus.Basarisiz => report
                    .Where(r => r.IsGradeValid && r.GradeValue.HasValue && r.GradeValue.Value < PassingScore)
                    .OrderBy(r => r.GradeValue)
                    .ThenBy(r => r.CourseCode)
                    .ThenBy(r => r.StudentNumber)
                    .ToList(),

                SuccessStatus.Degerlendirilmedi => report
                    .Where(r => !r.GradeValue.HasValue)
                    .OrderBy(r => r.CourseCode)
                    .ThenBy(r => r.StudentNumber)
                    .ToList(),

                _ => new List<GradeReportItem>()
            };
        }

        
        public List<GradeReportItem> FilterCombined(
            IEnumerable<GradeReportItem>? report,
            string? courseQuery = null,
            SuccessStatus? status = null)
        {
            if (report == null)
                return new List<GradeReportItem>();

            IEnumerable<GradeReportItem> query = report;

            if (!string.IsNullOrWhiteSpace(courseQuery))
            {
                string trimmed = courseQuery.Trim();
                query = query.Where(r =>
                    r.CourseCode.Equals(trimmed, StringComparison.OrdinalIgnoreCase) ||
                    r.CourseName.Contains(trimmed, StringComparison.CurrentCultureIgnoreCase));
            }

            if (status.HasValue)
            {
                query = status.Value switch
                {
                    SuccessStatus.Basarili => query.Where(r => r.IsGradeValid && r.GradeValue.HasValue && r.GradeValue.Value >= PassingScore),
                    SuccessStatus.Basarisiz => query.Where(r => r.IsGradeValid && r.GradeValue.HasValue && r.GradeValue.Value < PassingScore),
                    SuccessStatus.Degerlendirilmedi => query.Where(r => !r.GradeValue.HasValue),
                    _ => query
                };
            }

            return query
                .OrderBy(r => r.CourseCode)
                .ThenByDescending(r => r.GradeValue ?? -1)
                .ThenBy(r => r.StudentNumber)
                .ToList();
        }

        
        public List<GradeReportItem> FilterByStudentNumber(IEnumerable<GradeReportItem>? report, string? studentNumber)
        {
            if (report == null || string.IsNullOrWhiteSpace(studentNumber))
                return new List<GradeReportItem>();

            string number = studentNumber.Trim();

            return report
                .Where(r => r.StudentNumber.Equals(number, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.CourseCode)
                .ToList();
        }

        
        public FilterSummary CalculateSummary(IEnumerable<GradeReportItem>? items)
        {
            List<GradeReportItem> list = items?.ToList() ?? new List<GradeReportItem>();
            if (list.Count == 0)
                return new FilterSummary();

            List<GradeReportItem> validGraded = list
                .Where(r => r.IsGradeValid && r.GradeValue.HasValue)
                .ToList();

            return new FilterSummary
            {
                TotalCount = list.Count,
                SuccessfulCount = validGraded.Count(r => r.GradeValue!.Value >= PassingScore),
                FailedCount = validGraded.Count(r => r.GradeValue!.Value < PassingScore),
                NotEvaluatedCount = list.Count(r => !r.GradeValue.HasValue),
                InvalidGradeCount = list.Count(r => !r.IsGradeValid),
                AverageOfGraded = validGraded.Count > 0
                    ? Math.Round(validGraded.Average(r => r.GradeValue!.Value), 2)
                    : null
            };
        }

        private static SuccessStatus DetermineStatus(double? gradeValue, bool isValid)
        {
            if (!gradeValue.HasValue || !isValid)
                return SuccessStatus.Degerlendirilmedi;

            return gradeValue.Value >= PassingScore
                ? SuccessStatus.Basarili
                : SuccessStatus.Basarisiz;
        }

        private static string GetStatusText(SuccessStatus status, bool isValid)
        {
            if (!isValid)
                return "Geçersiz Not (0-100 dışı)";

            return status switch
            {
                SuccessStatus.Basarili => "Başarılı",
                SuccessStatus.Basarisiz => "Başarısız",
                _ => "Değerlendirilmedi"
            };
        }
    }
}
