using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [StringLength(50)]
        public string RoleName { get; set; }

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}