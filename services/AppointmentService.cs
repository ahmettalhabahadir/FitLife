using FitLife.Data;
using FitLife.Models;
using Microsoft.EntityFrameworkCore;

namespace FitLife.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly FitLifeDbContext _context;
        private readonly ITrainerService _trainerService;

        public AppointmentService(FitLifeDbContext context, ITrainerService trainerService)
        {
            _context = context;
            _trainerService = trainerService;
        }

        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Member)
                .Include(a => a.Trainer)
                .Include(a => a.Service)
                .OrderByDescending(a => a.DateTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetMemberAppointmentsAsync(string memberId)
        {
            return await _context.Appointments
                .Include(a => a.Member)
                .Include(a => a.Trainer)
                .Include(a => a.Service)
                .Where(a => a.MemberId == memberId)
                .OrderByDescending(a => a.DateTime)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(string id)
        {
            return await _context.Appointments
                .Include(a => a.Member)
                .Include(a => a.Trainer)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appointment> AddAppointmentAsync(Appointment appointment)
        {
            // Check trainer availability
            var busyTrainers = await _context.Appointments
                .Where(a => a.TrainerId == appointment.TrainerId &&
                           a.Status != AppointmentStatus.Cancelled &&
                           Math.Abs((a.DateTime - appointment.DateTime).TotalMinutes) < 1)
                .AnyAsync();

            if (busyTrainers)
            {
                throw new InvalidOperationException("Seçilen saatte bu eğitmenimizin başka bir randevusu bulunmaktadır. Lütfen farklı bir saat seçiniz veya başka bir eğitmen tercih ediniz.");
            }

            // Check member availability
            var busyMember = await _context.Appointments
                .Where(a => a.MemberId == appointment.MemberId &&
                           a.Status != AppointmentStatus.Cancelled &&
                           Math.Abs((a.DateTime - appointment.DateTime).TotalMinutes) < 1)
                .AnyAsync();

            if (busyMember)
            {
                throw new InvalidOperationException("Aynı saatte zaten başka bir randevunuz mevcut.");
            }

            appointment.Id = Guid.NewGuid().ToString();
            appointment.Status = AppointmentStatus.Pending;
            appointment.CreatedAt = DateTime.UtcNow;

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }

        public async Task UpdateAppointmentStatusAsync(string id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                appointment.Status = status;
                await _context.SaveChangesAsync();
            }
        }
    }
}
