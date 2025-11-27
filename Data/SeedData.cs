using FitLife.Models;
using BCrypt.Net;

namespace FitLife.Data
{
    public static class SeedData
    {
        public static void Initialize(FitLifeDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if data already exists
            if (context.Users.Any())
            {
                return; // DB has been seeded
            }

            // Seed Users
            var users = new[]
            {
                new User
                {
                    Id = "admin-1",
                    Email = "ogrencinumarasi@sakarya.edu.tr",
                    FirstName = "Sistem",
                    LastName = "Yöneticisi",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("sau"),
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = "member-1",
                    Email = "uye@ornek.com",
                    FirstName = "Ali",
                    LastName = "Yılmaz",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123"),
                    Role = UserRole.Member,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Users.AddRange(users);

            // Seed Services
            var services = new[]
            {
                new Service
                {
                    Id = "s-1",
                    Name = "Yoga Dersi",
                    DurationMin = 60,
                    Price = 200,
                    Description = "Esneklik, denge ve zihinsel rahatlama odaklı yoga seansı.",
                    CreatedAt = DateTime.UtcNow
                },
                new Service
                {
                    Id = "s-2",
                    Name = "Pilates (Reformer)",
                    DurationMin = 50,
                    Price = 350,
                    Description = "Aletli pilates ile core bölgesini güçlendirme.",
                    CreatedAt = DateTime.UtcNow
                },
                new Service
                {
                    Id = "s-3",
                    Name = "Fitness & Vücut Geliştirme",
                    DurationMin = 90,
                    Price = 150,
                    Description = "Kişiye özel ağırlık ve kondisyon antrenmanı.",
                    CreatedAt = DateTime.UtcNow
                },
                new Service
                {
                    Id = "s-4",
                    Name = "Özel Ders (Personal Training)",
                    DurationMin = 60,
                    Price = 500,
                    Description = "Birebir eğitmen eşliğinde hedefe yönelik çalışma.",
                    CreatedAt = DateTime.UtcNow
                },
                new Service
                {
                    Id = "s-5",
                    Name = "HIIT Kardiyo",
                    DurationMin = 30,
                    Price = 180,
                    Description = "Yüksek yoğunluklu aralıklı antrenman ile yağ yakımı.",
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Services.AddRange(services);

            // Seed Trainers
            var trainers = new[]
            {
                new Trainer
                {
                    Id = "t-1",
                    FirstName = "Burak",
                    LastName = "Demir",
                    Availability = "09:00 - 18:00",
                    PhotoUrl = "https://images.unsplash.com/photo-1567013127542-490d757e51fc?auto=format&fit=crop&w=200&q=80",
                    CreatedAt = DateTime.UtcNow
                },
                new Trainer
                {
                    Id = "t-2",
                    FirstName = "Elif",
                    LastName = "Kaya",
                    Availability = "08:00 - 16:00",
                    PhotoUrl = "https://images.unsplash.com/photo-1518611012118-696072aa579a?auto=format&fit=crop&w=200&q=80",
                    CreatedAt = DateTime.UtcNow
                },
                new Trainer
                {
                    Id = "t-3",
                    FirstName = "Mehmet",
                    LastName = "Öztürk",
                    Availability = "12:00 - 21:00",
                    PhotoUrl = "https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?auto=format&fit=crop&w=200&q=80",
                    CreatedAt = DateTime.UtcNow
                },
                new Trainer
                {
                    Id = "t-4",
                    FirstName = "Zeynep",
                    LastName = "Çelik",
                    Availability = "10:00 - 19:00",
                    PhotoUrl = "https://images.unsplash.com/photo-1548690312-e3b507d8c110?auto=format&fit=crop&w=200&q=80",
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Trainers.AddRange(trainers);
            context.SaveChanges();

            // Set up Trainer-Service relationships (Many-to-Many)
            var trainer1 = context.Trainers.Find("t-1")!;
            var trainer2 = context.Trainers.Find("t-2")!;
            var trainer3 = context.Trainers.Find("t-3")!;
            var trainer4 = context.Trainers.Find("t-4")!;

            trainer1.Specialties.Add(context.Services.Find("s-3")!);
            trainer1.Specialties.Add(context.Services.Find("s-4")!);
            trainer1.Specialties.Add(context.Services.Find("s-5")!);

            trainer2.Specialties.Add(context.Services.Find("s-1")!);
            trainer2.Specialties.Add(context.Services.Find("s-2")!);

            trainer3.Specialties.Add(context.Services.Find("s-3")!);
            trainer3.Specialties.Add(context.Services.Find("s-4")!);

            trainer4.Specialties.Add(context.Services.Find("s-1")!);
            trainer4.Specialties.Add(context.Services.Find("s-5")!);

            context.SaveChanges();

            // Seed one appointment
            var appointment = new Appointment
            {
                Id = "a-1",
                MemberId = "member-1",
                TrainerId = "t-1",
                ServiceId = "s-4",
                DateTime = DateTime.UtcNow.AddDays(1),
                Status = AppointmentStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            };

            context.Appointments.Add(appointment);
            context.SaveChanges();
        }
    }
}
