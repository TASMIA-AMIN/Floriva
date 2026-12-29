using AutoMapper;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Models;
using FlorivaDataAccess.Repository;

namespace FlorivaBusinessLogic.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRepository<Role> roleRepository;
        private readonly IRepository<UserRole> userRoleRepository;
        private readonly IMapper mapper;

        public RoleService(IRepository<Role> roleRepository, IRepository<UserRole> userRoleRepository, IMapper mapper)
        {
            this.roleRepository = roleRepository;
            this.userRoleRepository = userRoleRepository;
            this.mapper = mapper;
        }

        public List<RoleDTO> GetAll()
        {
            var data = this.roleRepository.GetAll();
            return this.mapper.Map<List<RoleDTO>>(data);
        }

        public RoleDTO GetById(int id)
        {
            var data = this.roleRepository.GetById(id);
            if (data == null)
                return null;

            return this.mapper.Map<RoleDTO>(data);
        }

        public RoleDTO AddRole(RoleCreateDTO dto)
        {
            var role = this.mapper.Map<Role>(dto);
            this.roleRepository.Add(role);
            this.roleRepository.Save();

            return this.mapper.Map<RoleDTO>(role);
        }

        public bool DeleteRole(int id)
        {
            var data = this.roleRepository.GetById(id);
            if (data == null)
                return false;

            this.roleRepository.Delete(data);
            this.roleRepository.Save();
            return true;
        }

        public bool HasUsers(int id)
        {
            return this.userRoleRepository.GetAll().Any(x => x.RoleId == id);
        }

        public bool RoleNameExists(string roleName)
        {
            return this.roleRepository.GetAll().Any(x => x.RoleName.ToLower() == roleName.ToLower());
        }
    }
}