using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class LoginDTO
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}