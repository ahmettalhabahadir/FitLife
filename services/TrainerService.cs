using FitLife.Data;
using FitLife.Models;
using Microsoft.EntityFrameworkCore;

namespace FitLife.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly FitLifeDbContext _context;

        public TrainerService(FitLifeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trainer>> GetTrainersAsync()
        {
            return await _context.Trainers
                .Include(t => t.Specialties)
                .OrderBy(t => t.FirstName)
                .ToListAsync();
        }

        public async Task<Trainer?> GetTrainerByIdAsync(string id)
        {
            return await _context.Trainers
                .Include(t => t.Specialties)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<Trainer>> GetTrainersByServiceAsync(string serviceId)
        {
            return await _context.Trainers
                .Include(t => t.Specialties)
                .Where(t => t.Specialties.Any(s => s.Id == serviceId))
                .ToListAsync();
        }

        public async Task<List<Trainer>> GetAvailableTrainersAsync(DateTime dateTime, string? serviceId = null)
        {
            // Get busy trainer IDs at the requested time
            var busyTrainerIds = await _context.Appointments
                .Where(a => a.Status != AppointmentStatus.Cancelled &&
                           Math.Abs((a.DateTime - dateTime).TotalMinutes) < 1)
                .Select(a => a.TrainerId)
                .Distinct()
                .ToListAsync();

            // Get available trainers (not in busy list)
            var query = _context.Trainers
                .Include(t => t.Specialties)
                .Where(t => !busyTrainerIds.Contains(t.Id));

            // Filter by service if specified
            if (!string.IsNullOrEmpty(serviceId))
            {
                query = query.Where(t => t.Specialties.Any(s => s.Id == serviceId));
            }

            return await query.ToListAsync();
        }
    }
}
