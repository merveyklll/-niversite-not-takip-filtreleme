using System;
using System.Collections.Generic;
using System.Text;
using UniversiteNotTakip.Data;
using UniversiteNotTakip.Models;
using UniversiteNotTakip.Services;

namespace UniversiteNotTakip
{
    public class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (args.Length > 0 && args[0].Equals("--test", StringComparison.OrdinalIgnoreCase))
            {
                return RunAutomatedTests() ? 0 : 1;
            }

            List<Student> students = SampleData.GetStudents();
            List<Course> courses = SampleData.GetCourses();
            List<Enrollment> enrollments = SampleData.GetEnrollments();
            List<Grade> grades = SampleData.GetGrades();

            FilteringService service = new FilteringService();
            List<GradeReportItem> fullReport = service.BuildReport(students, courses, enrollments, grades);

            while (true)
            {
                Console.WriteLine("\n=============================================");
                Console.WriteLine("  Üniversite Ders ve Not Takip - Filtreleme");
                Console.WriteLine("=============================================");
                Console.WriteLine("1 - Tüm kayıtları listele");
                Console.WriteLine("2 - Derse göre filtrele (kod veya ad)");
                Console.WriteLine("3 - Başarı durumuna göre filtrele (50 sınırı)");
                Console.WriteLine("4 - Ders + Başarı durumuna göre birlikte filtrele");
                Console.WriteLine("5 - Öğrenci numarasına göre ders ve ortalama raporu");
                Console.WriteLine("6 - Otomatik test senaryolarını çalıştır");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string? choice = Console.ReadLine()?.Trim();
                if (choice == "0")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    return 0;
                }

                switch (choice)
                {
                    case "1":
                        PrintReport(fullReport, service.CalculateSummary(fullReport), "TÜM KAYITLAR");
                        break;

                    case "2":
                        HandleCourseFilter(fullReport, service);
                        break;

                    case "3":
                        HandleStatusFilter(fullReport, service);
                        break;

                    case "4":
                        HandleCombinedFilter(fullReport, service);
                        break;

                    case "5":
                        HandleStudentReport(fullReport, service);
                        break;

                    case "6":
                        RunAutomatedTests();
                        break;

                    default:
                        Console.WriteLine("Hata: Geçersiz seçim. Lütfen 0 ile 6 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        private static void HandleCourseFilter(List<GradeReportItem> report, FilteringService service)
        {
            Console.Write("Ders kodu veya adı (örn: MAT101, programlama): ");
            string? courseQuery = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(courseQuery))
            {
                Console.WriteLine("Hata: Ders bilgisi boş bırakılamaz.");
                return;
            }

            List<GradeReportItem> result = service.FilterByCourse(report, courseQuery);
            PrintReport(result, service.CalculateSummary(result), $"DERS FİLTRESİ: {courseQuery.Trim()}");
        }

        private static void HandleStatusFilter(List<GradeReportItem> report, FilteringService service)
        {
            SuccessStatus? status = ReadStatusChoice(allowEmpty: false, out _);
            if (!status.HasValue)
                return;

            List<GradeReportItem> result = service.FilterByStatus(report, status.Value);
            PrintReport(result, service.CalculateSummary(result), $"BAŞARI DURUMU: {StatusLabel(status.Value)}");
        }

        private static void HandleCombinedFilter(List<GradeReportItem> report, FilteringService service)
        {
            Console.Write("Ders kodu veya adı (tümü için boş bırakın): ");
            string? courseQuery = Console.ReadLine();

            SuccessStatus? status = ReadStatusChoice(allowEmpty: true, out bool invalidInput);
            if (invalidInput)
                return;

            List<GradeReportItem> result = service.FilterCombined(report, courseQuery, status);
            PrintReport(result, service.CalculateSummary(result), "BİRLEŞİK FİLTRE SONUÇLARI");
        }

        private static void HandleStudentReport(List<GradeReportItem> report, FilteringService service)
        {
            Console.Write("Öğrenci numarası (örn: 2024001): ");
            string? studentNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                Console.WriteLine("Hata: Öğrenci numarası boş bırakılamaz.");
                return;
            }

            List<GradeReportItem> result = service.FilterByStudentNumber(report, studentNumber);
            PrintReport(result, service.CalculateSummary(result), $"ÖĞRENCİ RAPORU: {studentNumber.Trim()}");
        }

        private static SuccessStatus? ReadStatusChoice(bool allowEmpty, out bool invalidInput)
        {
            invalidInput = false;
            Console.WriteLine("Durum seçin: 1 = Başarılı (>=50) | 2 = Başarısız (<50) | 3 = Değerlendirilmedi (Notsuz)");
            Console.Write(allowEmpty ? "Seçiminiz (tümü için boş bırakın): " : "Seçiminiz: ");

            string? input = Console.ReadLine()?.Trim();
            if (allowEmpty && string.IsNullOrEmpty(input))
                return null;

            switch (input)
            {
                case "1":
                    return SuccessStatus.Basarili;
                case "2":
                    return SuccessStatus.Basarisiz;
                case "3":
                    return SuccessStatus.Degerlendirilmedi;
                default:
                    invalidInput = true;
                    Console.WriteLine("Hata: Geçersiz durum seçimi. Lütfen 1, 2 veya 3 giriniz.");
                    return null;
            }
        }

        private static string StatusLabel(SuccessStatus status) => status switch
        {
            SuccessStatus.Basarili => "Başarılı (>=50)",
            SuccessStatus.Basarisiz => "Başarısız (<50)",
            _ => "Değerlendirilmedi (Not girilmemiş)"
        };

        private static void PrintReport(List<GradeReportItem> items, FilterSummary summary, string title)
        {
            Console.WriteLine($"\n--- {title} ---");
            if (items.Count == 0)
            {
                Console.WriteLine("Kriterlere uygun kayıt bulunamadı.");
                return;
            }

            Console.WriteLine($"{"No",-9} | {"Ad Soyad",-16} | {"Ders",-30} | {"Not",6} | Durum");
            Console.WriteLine(new string('-', 88));

            foreach (GradeReportItem item in items)
            {
                string gradeText = item.GradeValue.HasValue ? $"{item.GradeValue.Value:F2}" : "-";
                string courseText = $"{item.CourseCode} - {item.CourseName}";
                Console.WriteLine($"{item.StudentNumber,-9} | {item.FullName,-16} | {courseText,-30} | {gradeText,6} | {item.StatusText}");
            }

            string avgText = summary.AverageOfGraded.HasValue
                ? $"{summary.AverageOfGraded.Value:F2}"
                : "Hesaplanamadı (not yok)";

            Console.WriteLine(new string('-', 88));
            Console.WriteLine(
                $"Toplam: {summary.TotalCount} | Başarılı: {summary.SuccessfulCount} | " +
                $"Başarısız: {summary.FailedCount} | Değerlendirilmedi: {summary.NotEvaluatedCount}");
            Console.WriteLine($"Ortalama (sadece notu girilmiş dersler): {avgText}");

            if (summary.InvalidGradeCount > 0)
            {
                Console.WriteLine($"Uyarı: {summary.InvalidGradeCount} kayıtta 0-100 aralığı dışında geçersiz not tespit edildi.");
            }
        }

        private static bool RunAutomatedTests()
        {
            Console.WriteLine("\n--- OTOMATİK TEST SENARYOLARI ---");
            var service = new FilteringService();
            var report = service.BuildReport(
                SampleData.GetStudents(),
                SampleData.GetCourses(),
                SampleData.GetEnrollments(),
                SampleData.GetGrades());

            int passed = 0;
            int failed = 0;

            void Check(string name, bool condition)
            {
                if (condition)
                {
                    Console.WriteLine($"[GEÇTİ] {name}");
                    passed++;
                }
                else
                {
                    Console.WriteLine($"[KALDI] {name}");
                    failed++;
                }
            }

            // 1. Toplam kayıt sayısı (notu girilmemiş 2 kayıt dahil)
            Check("Tüm Enrollment kayıtları (notsuzlar dahil) rapora giriyor", report.Count == 9);

            // 2. Sınır değer 50 -> Başarılı
            var successful = service.FilterByStatus(report, SuccessStatus.Basarili);
            Check("50.00 notu Başarılı filtresinde görünüyor", successful.Exists(r => r.EnrollmentId == 4 && r.GradeValue == 50));

            // 3. Sınır altı 49.99 -> Başarısız
            var failedList = service.FilterByStatus(report, SuccessStatus.Basarisiz);
            Check("49.99 notu Başarısız filtresinde görünüyor", failedList.Exists(r => r.EnrollmentId == 5 && r.GradeValue == 49.99));

            // 4. Notsuz dersler -> Değerlendirilmedi
            var notEvaluated = service.FilterByStatus(report, SuccessStatus.Degerlendirilmedi);
            Check("Not girilmemiş 2 ders Değerlendirilmedi olarak listeleniyor",
                notEvaluated.Count == 2 && notEvaluated.Exists(r => r.EnrollmentId == 3) && notEvaluated.Exists(r => r.EnrollmentId == 7));

            // 5. Ortalama hesabı (notsuz ders ortalama hesabına katılmamalı)
            var ayseReport = service.FilterByStudentNumber(report, "2024001");
            var ayseSummary = service.CalculateSummary(ayseReport);
            Check("Öğrencinin notsuz dersi ortalamaya katılmıyor ((80+60)/2 = 70.00)",
                ayseReport.Count == 3 && ayseSummary.NotEvaluatedCount == 1 && ayseSummary.AverageOfGraded == 70.0);

            // 6. Ders koduna göre filtreleme (büyük/küçük harf duyarsız)
            var mat101 = service.FilterByCourse(report, "mat101");
            Check("Ders koduna göre büyük/küçük harf duyarsız filtreleme çalışıyor", mat101.Count == 3);

            // 7. Ders adına göre kısmi filtreleme
            var prg = service.FilterByCourse(report, "programlama");
            Check("Ders adına göre kısmi filtreleme çalışıyor", prg.Count == 2);

            // 8. CourseId'ye göre filtreleme
            var course4 = service.FilterByCourseId(report, 4);
            Check("CourseId'ye göre filtreleme çalışıyor", course4.Count == 2);

            // 9. Birleşik filtre (MAT101 + Başarılı)
            var matSuccessful = service.FilterCombined(report, "MAT101", SuccessStatus.Basarili);
            Check("Birleşik filtre (MAT101 + Başarılı) doğru sonuç döndürüyor", matSuccessful.Count == 3);

            // 10. Birleşik filtre (FIZ101 + Değerlendirilmedi)
            var fizPending = service.FilterCombined(report, "FIZ101", SuccessStatus.Degerlendirilmedi);
            Check("Birleşik filtre (FIZ101 + Değerlendirilmedi) doğru sonuç döndürüyor", fizPending.Count == 1 && fizPending[0].EnrollmentId == 7);

            // 11. Kayıt bulunamaması / boş girdi
            Check("Olmayan ders sorgusu boş liste döndürüyor", service.FilterByCourse(report, "YOK999").Count == 0);
            Check("Boş ders sorgusu boş liste döndürüyor", service.FilterByCourse(report, "   ").Count == 0);
            Check("Null liste ile çökmeden boş liste/özet döndürüyor",
                service.BuildReport(null, null, null, null).Count == 0 &&
                service.CalculateSummary(null).TotalCount == 0);

            // 12. 0-100 dışı geçersiz not kontrolü
            var invalidGrades = new List<Grade>
            {
                new Grade { GradeId = 1, EnrollmentId = 1, GradeValue = 120 },
                new Grade { GradeId = 2, EnrollmentId = 2, GradeValue = -5 }
            };
            var invalidReport = service.BuildReport(
                SampleData.GetStudents(),
                SampleData.GetCourses(),
                SampleData.GetEnrollments(),
                invalidGrades);
            var invalidSummary = service.CalculateSummary(invalidReport);
            Check("0-100 dışı notlar tespit ediliyor ve ortalamaya katılmıyor",
                invalidSummary.InvalidGradeCount == 2 && invalidSummary.AverageOfGraded == null);

            Console.WriteLine($"\nSonuç: {passed} geçti, {failed} kaldı.");
            return failed == 0;
        }
    }
}
