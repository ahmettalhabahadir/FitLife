using System.ComponentModel.DataAnnotations;

namespace FitLife.Models.ViewModels
{
    public class AIRequestViewModel
    {
        public string InputType { get; set; } = "manual"; // "manual" or "photo"

        [Range(1, 120)]
        public int Age { get; set; } = 25;

        [Range(1, 300)]
        public double Weight { get; set; } = 70;

        [Range(1, 250)]
        public int Height { get; set; } = 175;

        public string Gender { get; set; } = "Erkek";

        [Required]
        public string Goal { get; set; } = "Kas Kazanımı & Fit Görünüm";

        public string? PhotoBase64 { get; set; }
    }
}
