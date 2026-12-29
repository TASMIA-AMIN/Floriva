using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class UserUpdateDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public List<int> RoleIds { get; set; } = new List<int>();
    }
}