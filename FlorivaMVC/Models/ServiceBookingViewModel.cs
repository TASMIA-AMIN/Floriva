using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace FlorivaMVC.Models
{
    public class ServiceBookingViewModel
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }

        [Display(Name = "Customer")]
        public string? CustomerName { get; set; }

        [Display(Name = "Phone")]
        public string? CustomerPhone { get; set; }

        public int GardeningServiceId { get; set; }

        [Display(Name = "Service")]
        public string? ServiceName { get; set; }

        public int NurseryId { get; set; }

        [Display(Name = "Nursery")]
        public string? NurseryName { get; set; }

        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        [Required, StringLength(300)]
        public string Address { get; set; }

        [Display(Name = "Garden Image")]
        public string? GardenImage { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Status")]
        public string? BookingStatus { get; set; }

      
        [JsonIgnore]
        [Display(Name = "Garden Image")]
        public IFormFile? ImageFile { get; set; }
    }
}