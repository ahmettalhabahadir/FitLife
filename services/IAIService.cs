using FitLife.Models.ViewModels;

namespace FitLife.Services
{
    public interface IAIService
    {
        Task<AIResponseViewModel> GeneratePlanFromStatsAsync(int age, double weight, int height, string gender, string goal);
        Task<AIResponseViewModel> GeneratePlanFromPhotoAsync(string base64Image, string goal);
        Task<string?> GenerateGoalImageAsync(string gender, string goal, string currentBodyType = "average");
    }
}
