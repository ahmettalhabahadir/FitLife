using FitLife.Models;

namespace FitLife.Services
{
    public interface IServiceService
    {
        Task<List<Service>> GetServicesAsync();
        Task<Service?> GetServiceByIdAsync(string id);
        Task<Service> AddServiceAsync(Service service);
        Task DeleteServiceAsync(string id);
    }
}
