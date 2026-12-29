using AutoMapper;
using Microsoft.AspNetCore.Identity;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Models;
using FlorivaDataAccess.Repository;

namespace FlorivaBusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly IRepository<Role> roleRepository;
        private readonly IMapper mapper;

        public UserService(IUserRepository userRepository, IRepository<Role> roleRepository, IMapper mapper)
        {
            this.userRepository = userRepository;
            this.roleRepository = roleRepository;
            this.mapper = mapper;
        }

        public List<UserDTO> GetAll()
        {
            var data = this.userRepository.GetAllWithDetails();
            return this.mapper.Map<List<UserDTO>>(data);
        }

        public UserDTO GetById(int id)
        {
            var data = this.userRepository.GetByIdWithDetails(id);
            if (data == null)
                return null;

            return this.mapper.Map<UserDTO>(data);
        }

        public UserDTO AddUser(UserCreateDTO dto)
        {
            var user = this.mapper.Map<User>(dto);

         
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, dto.Password);

            foreach (var roleId in dto.RoleIds.Distinct())
            {
                user.UserRoles.Add(new UserRole { RoleId = roleId });
            }

            this.userRepository.Add(user);
            this.userRepository.Save();

            return this.GetById(user.UserId);
        }

        public UserDTO Login(LoginDTO dto)
        {
            var user = this.userRepository.GetByEmailWithDetails(dto.Email);

       
            if (user == null || !user.IsActive)
                return null;

           
            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                return null;

            return this.mapper.Map<UserDTO>(user);
        }

        public UserDTO Register(RegisterDTO dto)
        {
            var role = this.roleRepository.GetAll().First(x => x.RoleName == dto.RoleName);

            var user = this.mapper.Map<UserCreateDTO>(dto);
            user.RoleIds.Add(role.RoleId);
            return this.AddUser(user);
        }

        public bool UpdateUser(int id, UserUpdateDTO dto)
        {
            var data = this.userRepository.GetByIdWithDetails(id);
            if (data == null)
                return false;

            this.mapper.Map(dto, data);

          
            data.UserRoles.RemoveAll(x => !dto.RoleIds.Contains(x.RoleId));
            foreach (var roleId in dto.RoleIds.Distinct())
            {
                if (!data.UserRoles.Any(x => x.RoleId == roleId))
                    data.UserRoles.Add(new UserRole { RoleId = roleId });
            }

           
            this.userRepository.Save();
            return true;
        }

        public bool UpdateProfile(int id, ProfileUpdateDTO dto)
        {
            var data = this.userRepository.GetById(id);
            if (data == null)
                return false;

            this.mapper.Map(dto, data);
            this.userRepository.Save();
            return true;
        }

       
        public bool ChangeStatus(int id, bool isActive)
        {
            var data = this.userRepository.GetById(id);
            if (data == null)
                return false;

            data.IsActive = isActive;
            this.userRepository.Save();
            return true;
        }

        public bool EmailExists(string email, int userId = 0)
        {
            return this.userRepository.GetAll().Any(x => x.Email.ToLower() == email.ToLower() && x.UserId != userId);
        }

        public bool IsValidSelection(List<int> roleIds)
        {
            if (roleIds.Count == 0)
                return false;

            var allRoleIds = this.roleRepository.GetAll().Select(x => x.RoleId);
            return roleIds.All(x => allRoleIds.Contains(x));
        }
    }
}