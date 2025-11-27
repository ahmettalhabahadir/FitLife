# FitLife Yönetim Sistemi

Sakarya Fit Spor Salonu için geliştirilmiş kapsamlı bir yönetim sistemidir. Yapay zeka destekli egzersiz önerileri, randevu planlama ve yönetim araçlarına sahiptir.

## Teknolojiler

- **ASP.NET Core MVC** (LTS - .NET 8.0)
- **C#**
- **SQL Server / PostgreSQL** (Entity Framework Core ile)
- **Entity Framework Core** (ORM, LINQ)
- **Bootstrap 5** (Tema tasarımı)
- **HTML5, CSS3, JavaScript, jQuery**

## Proje Yapısı

```
FitLife/
├── Controllers/          # MVC Controllers
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── AdminController.cs
│   └── MemberController.cs
├── Models/              # Entity Models ve ViewModels
│   ├── User.cs
│   ├── Service.cs
│   ├── Trainer.cs
│   ├── Appointment.cs
│   └── ViewModels/
├── Views/               # Razor Views (Bootstrap 5)
│   ├── Home/
│   ├── Account/
│   ├── Admin/
│   ├── Member/
│   └── Shared/
├── Data/                # DbContext ve Seed Data
│   ├── FitLifeDbContext.cs
│   └── SeedData.cs
├── Services/            # Business Logic Layer
│   ├── IUserService.cs / UserService.cs
│   ├── IServiceService.cs / ServiceService.cs
│   ├── ITrainerService.cs / TrainerService.cs
│   ├── IAppointmentService.cs / AppointmentService.cs
│   └── IAIService.cs / AIService.cs
└── wwwroot/            # Static Files
    ├── css/
    └── js/
```

## Kurulum

### Gereksinimler

- .NET 8.0 SDK veya üzeri
- SQL Server veya PostgreSQL
- Visual Studio 2022 / Visual Studio Code / Rider

### Adımlar

1. **Projeyi klonlayın veya indirin**

2. **Veritabanı bağlantı string'ini yapılandırın**

   `appsettings.json` veya `appsettings.Development.json` dosyasında:

   **PostgreSQL için:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=FitLifeDB;Username=postgres;Password=yourpassword"
   }
   ```

   **SQL Server için:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=FitLifeDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

   `Program.cs` dosyasında SQL Server kullanmak için:
   ```csharp
   // PostgreSQL yerine SQL Server kullanmak için:
   builder.Services.AddDbContext<FitLifeDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. **AI Servisi Yapılandırması (Opsiyonel)**

   `appsettings.json` dosyasına Gemini API anahtarınızı ekleyin:
   ```json
   "GeminiApiKey": "your-gemini-api-key-here"
   ```

4. **NuGet Paketlerini Yükleyin**

   ```bash
   dotnet restore
   ```

5. **Veritabanını Oluşturun**

   Proje çalıştırıldığında otomatik olarak veritabanı oluşturulur ve seed data eklenir.

   Manuel olarak oluşturmak için:
   ```bash
   dotnet ef database update
   ```

6. **Projeyi Çalıştırın**

   ```bash
   dotnet run
   ```

   Tarayıcıda `https://localhost:5001` veya `http://localhost:5000` adresine gidin.

## Demo Hesaplar

Sistem açılışta otomatik olarak demo hesaplar oluşturur:

**Yönetici:**
- Email: `ogrencinumarasi@sakarya.edu.tr`
- Şifre: `sau`

**Üye:**
- Email: `uye@ornek.com`
- Şifre: `123`

## Özellikler

### Yönetici Paneli
- ✅ Genel bakış (istatistikler ve grafikler)
- ✅ Kullanıcı yönetimi (ekleme, silme)
- ✅ Hizmet yönetimi (ekleme, silme)
- ✅ Eğitmen kadrosu görüntüleme
- ✅ Randevu yönetimi (onaylama, reddetme)

### Üye Paneli
- ✅ Randevu görüntüleme
- ✅ Randevu oluşturma (hizmet, tarih, eğitmen seçimi)
- ✅ AI Fitness Asistanı:
  - Manuel veri girişi ile plan oluşturma
  - Fotoğraf yükleme ile vücut analizi
  - Hedef görselleştirme

## Veritabanı Yapısı

- **Users**: Kullanıcılar (Admin/Member)
- **Services**: Spor salonu hizmetleri
- **Trainers**: Eğitmenler
- **Appointments**: Randevular
- **TrainerServices**: Eğitmen-Hizmet ilişki tablosu (Many-to-Many)
- **GymInfo**: Spor salonu bilgileri

## Geliştirme

### Yeni Özellik Ekleme

1. Model'i `Models/` klasörüne ekleyin
2. DbContext'e ekleyin (`Data/FitLifeDbContext.cs`)
3. Service interface ve implementation ekleyin (`Services/`)
4. Controller ekleyin (`Controllers/`)
5. View ekleyin (`Views/`)

### Entity Framework Migration

```bash
# Migration oluştur
dotnet ef migrations add MigrationName

# Veritabanını güncelle
dotnet ef database update
```

## Lisans

Bu proje eğitim amaçlıdır.

## Notlar

- Şifreler BCrypt ile hashlenir
- Authentication Cookie-based'dir
- AI servisi (Gemini) opsiyoneldir - API anahtarı olmadan çalışır ama AI özellikleri çalışmaz
- Bootstrap 5 CDN üzerinden yüklenir
- jQuery 3.7.1 kullanılır

## Katkıda Bulunma

Katkılarınızı bekliyoruz! Pull request göndermekten çekinmeyin.

## İletişim

Sorularınız için issue açabilirsiniz.