using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class ServiceBookingUpdateDTO
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required, StringLength(300)]
        public string Address { get; set; }

        [StringLength(300)]
        public string? GardenImage { get; set; }
    }
}