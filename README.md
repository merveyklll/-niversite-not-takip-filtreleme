# Üniversite Ders ve Not Takip Uygulaması — 4. Bölüm (LINQ Filtreleme)

Bu depo, **Üniversite Ders ve Not Takip Uygulaması** grup projesinin **4. bölümünü** içerir:

> **LINQ ile derse veya başarı durumuna göre filtreleme**

## Ortak Kurallar ve Veritabanı Uyumu

Proje grubunun belirlediği tüm tablo/alan isimleri ve not kuralları birebir korunmuştur:

| Tablo | Alanlar |
|---|---|
| `Students` | `StudentId`, `StudentNumber`, `FirstName`, `LastName` |
| `Courses` | `CourseId`, `CourseCode`, `CourseName` |
| `Enrollments` | `EnrollmentId`, `StudentId`, `CourseId` |
| `Grades` | `GradeId`, `EnrollmentId`, `GradeValue` |

### İş Kuralları
- **50 ve üzeri:** `Başarılı`
- **50'nin altı:** `Başarısız`
- **Not girilmemiş ders:** `Değerlendirilmedi`
- Her ders kaydı (`EnrollmentId`) için tek bir not tutulur (`0–100`).
- Öğrencinin ortalaması **yalnızca notu girilmiş (ve 0–100 aralığında geçerli)** derslerin ortalamasıdır.
- Notu girilmemiş dersler raporda gösterilir ancak ortalama hesabına **katılmaz**.

## Proje Yapısı

```text
UniversiteNotTakip-Filtreleme/
├── Data/
│   └── SampleData.cs          # Tek başına test için örnek veriler
├── Models/
│   ├── Course.cs              # Courses tablosu modeli
│   ├── Enrollment.cs          # Enrollments tablosu modeli
│   ├── Grade.cs               # Grades tablosu modeli
│   └── Student.cs             # Students tablosu modeli
├── Services/
│   └── FilteringService.cs    # 4. bölüm: LINQ filtreleme ve özet servisi
├── Program.cs                 # Konsol menüsü ve otomatik test senaryoları
├── UniversiteNotTakip.csproj
├── .gitignore
└── README.md
```

## Kurulum ve Çalıştırma

Gereksinim: **.NET 9 SDK** (grup .NET 8 kullanıyorsa `UniversiteNotTakip.csproj` içindeki `<TargetFramework>` satırını `net8.0` olarak güncelleyebilirsiniz).

```bash
# Derleme
dotnet build

# Etkileşimli konsol uygulamasını çalıştırma
dotnet run

# Otomatik test senaryolarını doğrudan çalıştırma
dotnet run -- --test
```

## `FilteringService` Metotları (Grup Entegrasyonu)

Diğer bölümlerle birleştirirken yalnızca `Services/FilteringService.cs` dosyasını ana projeye alıp ortak modellerle (`Student`, `Course`, `Enrollment`, `Grade`) çağırabilirsiniz:

- `BuildReport(students, courses, enrollments, grades)`: 4 tabloyu LINQ ile birleştirir (`Grades` için Left Join; notu girilmemiş dersler `"Değerlendirilmedi"` olur).
- `FilterByCourse(report, courseQuery)`: Ders koduna veya adına göre büyük/küçük harf duyarsız filtreler.
- `FilterByCourseId(report, courseId)`: `CourseId` üzerinden filtreler.
- `FilterByStatus(report, status)`: 50 sınırını esas alarak `Basarili`, `Basarisiz` veya `Degerlendirilmedi` kayıtlarını filtreler.
- `FilterCombined(report, courseQuery, status)`: Ders ve başarı durumuna göre birlikte filtreler.
- `FilterByStudentNumber(report, studentNumber)`: Bir öğrencinin tüm ders kayıtlarını (notsuzlar dahil) getirir.
- `CalculateSummary(items)`: Toplam, başarılı, başarısız, değerlendirilmedi sayılarını ve sadece notu girilmiş derslerin ortalamasını döner.

## Test Senaryoları

| # | Test Durumu | Beklenen Sonuç |
|---|---|---|
| 1 | Tüm kayıtlar (`Grades` karşılığı olmayanlar dahil) | 9 `Enrollment` kaydının tamamı listelenir |
| 2 | Sınır değer (`GradeValue = 50`) | `Başarılı` filtresinde yer alır |
| 3 | Sınır altı (`GradeValue = 49.99`) | `Başarısız` filtresinde yer alır |
| 4 | Notu girilmemiş dersler | `Değerlendirilmedi` olarak listelenir |
| 5 | Ortalama hesabı (`80`, `60`, notsuz) | Ortalama `70.00` çıkar (notsuz ders hariç) |
| 6 | Ders koduna göre filtre (`"mat101"`) | Büyük/küçük harf duyarsız şekilde eşleşir |
| 7 | Ders adına göre kısmi filtre (`"programlama"`) | İlgili dersin tüm kayıtları döner |
| 8 | Birleşik filtre (`MAT101` + `Başarılı`) | Yalnızca her iki kriteri sağlayan kayıtlar döner |
| 9 | Bulunamayan / boş / `null` girdi | Uygulama çökmez, boş liste ve anlaşılır mesaj döner |
| 10 | 0–100 dışı not (`120`, `-5`) | Geçersiz not uyarısı verilir ve ortalamaya katılmaz |
