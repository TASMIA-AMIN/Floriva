using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; } = true;


        public List<UserRole> UserRoles { get; set; }= new List<UserRole>();

      
        public Nursery? Nursery { get; set; }

       
        public List<ServiceBooking> ServiceBookings { get; set; } = new List<ServiceBooking>();
    }
}