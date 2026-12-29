using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class GardeningService
    {
        [Key]
        public int GardeningServiceId { get; set; }

        public int NurseryId { get; set; }

        [Required(ErrorMessage = "Please Enter the Service Name!")]
        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        public string ServiceName { get; set; }

        [StringLength(500, ErrorMessage = "Length Exceeded!")]
        public string? Description { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? ServiceImage { get; set; }

        [Required]
        [StringLength(20)]
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;

        public bool IsActive { get; set; } = true;

        public Nursery Nursery { get; set; } = null!;

        public List<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();

        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}
