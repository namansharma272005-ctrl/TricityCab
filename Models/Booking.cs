
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TricityCab.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string CustomerId { get; set; } = string.Empty;

        [ForeignKey("CustomerId")]
        public ApplicationUser? Customer { get; set; }

        [Required]
        public int RouteId { get; set; }

        [ForeignKey("RouteId")]
        public Route? Route { get; set; }

        [Required]
        public DateTime TravelDate { get; set; }

        [Required]
        public TimeSpan TravelTime { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalFare { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}
