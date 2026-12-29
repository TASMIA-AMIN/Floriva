using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class RoleCreateDTO
    {
        [Required, StringLength(50)]
        public string RoleName { get; set; }
    }
}