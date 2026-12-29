using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class ServiceBooking
    {
        [Key]
        public int BookingId { get; set; }

        public int UserId { get; set; }

        public int GardeningServiceId { get; set; }

        [Required(ErrorMessage = "Please Enter the Booking Date!")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Please Enter the Address!")]
        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string Address { get; set; }

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? GardenImage { get; set; }

        [Precision(10,2)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(30)]
        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;

        public GardeningService GardeningService { get; set; } = null!;
    }
}
