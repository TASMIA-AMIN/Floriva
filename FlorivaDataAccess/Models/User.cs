using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please Enter Your Full Name!")]
        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        public string FullName { get; set; }


        [Required(ErrorMessage = "Please Enter Your Email!")]
        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        [EmailAddress(ErrorMessage = "Please Enter a Valid Email!")]
        public string Email { get; set; }


        [StringLength(255, ErrorMessage = "Length Exceeded!")]
        [Required(ErrorMessage = "Please Enter Your Email!")]
        public string PasswordHash { get; set; }

        [StringLength(20, ErrorMessage = "Length Exceeded!")]
        [RegularExpression(@"^((01|\+8801|8801)[3-9]\d{8})$", ErrorMessage = "Please Enter a Valid Bangladeshi Phone Number!")]
        public string? PhoneNumber { get; set; }

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? Address { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        
        public Nursery? Nursery { get; set; }

        public List<ServiceBooking> ServiceBooking { get; set; } = new List<ServiceBooking>();

        public List<Review> Reviews { get; set; } = new List<Review>();

        public Cart? Cart { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();

        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
