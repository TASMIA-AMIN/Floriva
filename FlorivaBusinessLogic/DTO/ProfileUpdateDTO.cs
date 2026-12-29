using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    
    public class ProfileUpdateDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }
    }
}