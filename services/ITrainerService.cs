using FitLife.Models;

namespace FitLife.Services
{
    public interface ITrainerService
    {
        Task<List<Trainer>> GetTrainersAsync();
        Task<Trainer?> GetTrainerByIdAsync(string id);
        Task<List<Trainer>> GetTrainersByServiceAsync(string serviceId);
        Task<List<Trainer>> GetAvailableTrainersAsync(DateTime dateTime, string? serviceId = null);
    }
}
