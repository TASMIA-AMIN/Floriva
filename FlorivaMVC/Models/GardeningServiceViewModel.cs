using System.ComponentModel.DataAnnotations;

namespace FlorivaMVC.Models
{
    public class GardeningServiceViewModel
    {
        public int GardeningServiceId { get; set; }
        public int NurseryId { get; set; }

        [Display(Name = "Nursery")]
        public string? NurseryName { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 1000000, ErrorMessage = "Price should be between 1 to 1000000")]
        public decimal Price { get; set; }

        [Display(Name = "Service Image")]
        public string? ServiceImage { get; set; }

        [Display(Name = "Approval Status")]
        public string? ApprovalStatus { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }
    }
}