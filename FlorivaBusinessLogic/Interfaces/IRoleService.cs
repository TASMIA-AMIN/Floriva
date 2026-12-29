using FlorivaBusinessLogic.DTO;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IRoleService
    {
        public List<RoleDTO> GetAll();
        public RoleDTO GetById(int id);
        public RoleDTO AddRole(RoleCreateDTO dto);
        public bool DeleteRole(int id);
        public bool HasUsers(int id);
        public bool RoleNameExists(string roleName);
    }
}