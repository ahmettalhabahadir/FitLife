using Microsoft.EntityFrameworkCore;
using FitLife.Models;

namespace FitLife.Data
{
    public class FitLifeDbContext : DbContext
    {
        public FitLifeDbContext(DbContextOptions<FitLifeDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<GymInfo> GymInfo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Many-to-Many: Trainer <-> Service
            modelBuilder.Entity<Trainer>()
                .HasMany(t => t.Specialties)
                .WithMany(s => s.Trainers)
                .UsingEntity(j => j.ToTable("TrainerServices"));

            // Appointment configuration
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Member)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Trainer)
                .WithMany(t => t.Appointments)
                .HasForeignKey(a => a.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // GymInfo - Single row
            modelBuilder.Entity<GymInfo>()
                .HasData(new GymInfo
                {
                    Id = 1,
                    Name = "Sakarya Fit Spor Salonu",
                    Address = "Serdivan Kampüs Yolu, Mavi Durak Mevkii, No: 54, Sakarya",
                    Hours = "06:00 - 23:00"
                });
        }
    }
}
