using FitLife.Data;
using FitLife.Models;
using Microsoft.EntityFrameworkCore;

namespace FitLife.Services
{
    public class ServiceService : IServiceService
    {
        private readonly FitLifeDbContext _context;

        public ServiceService(FitLifeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Service>> GetServicesAsync()
        {
            return await _context.Services
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Service?> GetServiceByIdAsync(string id)
        {
            return await _context.Services.FindAsync(id);
        }

        public async Task<Service> AddServiceAsync(Service service)
        {
            service.Id = Guid.NewGuid().ToString();
            service.CreatedAt = DateTime.UtcNow;

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return service;
        }

        public async Task DeleteServiceAsync(string id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
            }
        }
    }
}
