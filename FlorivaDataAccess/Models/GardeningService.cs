using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlorivaDataAccess.Models
{
    public class GardeningService
    {
        [Key]
        public int GardeningServiceId { get; set; }

       
        public int NurseryId { get; set; }
        public Nursery Nursery { get; set; }

        [StringLength(150)]
        public string ServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [StringLength(300)]
        public string? ServiceImage { get; set; }

       
        [StringLength(20)]
        public string ApprovalStatus { get; set; }

        public bool IsActive { get; set; } = true;

        public List<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();
    }
}