namespace FitLife.Models.ViewModels
{
    public class AIResponseViewModel
    {
        public string WorkoutPlan { get; set; } = string.Empty;
        public string DietPlan { get; set; } = string.Empty;
        public string? FutureImageUrl { get; set; }
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
