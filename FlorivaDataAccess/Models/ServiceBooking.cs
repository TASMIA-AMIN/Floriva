using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlorivaDataAccess.Models
{
    public class ServiceBooking
    {
        [Key]
        public int BookingId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int GardeningServiceId { get; set; }
        public GardeningService GardeningService { get; set; }

        public DateTime BookingDate { get; set; }

        [StringLength(300)]
        public string Address { get; set; }

        [StringLength(300)]
        public string? GardenImage { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        
        [StringLength(30)]
        public string BookingStatus { get; set; } 

        public DateTime CreatedAt { get; set; }
    }
}