using System.ComponentModel.DataAnnotations;

namespace FlorivaMVC.Models
{
    public class LoginModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Display(Name = "Remember email")]
        public bool RememberMe { get; set; }
    }
}