using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    
    public class ServiceBookingCreateDTO
    {
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int GardeningServiceId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required, StringLength(300)]
        public string Address { get; set; }

        [StringLength(300)]
        public string? GardenImage { get; set; }
    }
}