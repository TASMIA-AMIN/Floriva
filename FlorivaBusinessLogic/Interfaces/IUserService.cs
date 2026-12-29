using FlorivaBusinessLogic.DTO;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IUserService
    {
        public List<UserDTO> GetAll();
        public UserDTO GetById(int id);
        public UserDTO AddUser(UserCreateDTO dto);
        public UserDTO Login(LoginDTO dto);
        public UserDTO Register(RegisterDTO dto);
        public bool UpdateUser(int id, UserUpdateDTO dto);
        public bool UpdateProfile(int id, ProfileUpdateDTO dto);
        public bool ChangeStatus(int id, bool isActive);
        public bool EmailExists(string email, int userId = 0);
        public bool IsValidSelection(List<int> roleIds);
    }
}