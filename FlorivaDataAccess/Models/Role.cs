using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(RoleName), IsUnique = true)]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Please Enter the Role Name!")]
        public string RoleName { get; set; }

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();

    }
}
