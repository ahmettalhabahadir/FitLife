using System.ComponentModel.DataAnnotations;

namespace FitLife.Models
{
    public class GymInfo
    {
        [Key]
        public int Id { get; set; } = 1;

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = "Sakarya Fit Spor Salonu";

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Hours { get; set; } = string.Empty;
    }
}
