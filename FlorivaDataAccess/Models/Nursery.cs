using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(UserId), IsUnique = true)]
    public class Nursery
    {
        [Key]
        public int NurseryId { get; set; }

        public int UserId { get; set; }

        [Required(ErrorMessage = "Please Enter the Nursery Name!")]
        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        public string NurseryName { get; set; }

        [StringLength(500, ErrorMessage = "Length Exceeded!")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please Enter the Address!")]
        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Please Enter the Phone Number!")]
        [StringLength(20, ErrorMessage = "Length Exceeded!")]
        [RegularExpression(@"^((01|\+8801|8801)[3-9]\d{8})$", ErrorMessage = "Please Enter a Valid Bangladeshi Phone Number!")]
        public string ContactNumber { get; set; }

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? ProfileImage { get; set; }

        [Required]
        [StringLength(20)]
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;


        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;

        public List<GardeningService> GardeningServices { get; set; } = new List<GardeningService>();

        public List<Product> Products { get; set; } = new List<Product>();

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
