using System.ComponentModel.DataAnnotations;

namespace TricityCab.Models
{
    public class Route
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000000)]
        public decimal OneWayFare { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}