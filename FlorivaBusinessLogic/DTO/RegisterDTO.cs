using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class RegisterDTO
    {
        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [Required, StringLength(50, MinimumLength = 6, ErrorMessage = "Password should be at least 6 characters")]
        public string Password { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

      
        [Required, RegularExpression("Customer|Seller", ErrorMessage = "Role should be Customer or Seller")]
        public string RoleName { get; set; }
    }
}