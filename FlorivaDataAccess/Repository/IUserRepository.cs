using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public interface IUserRepository : IRepository<User>
    {
        public List<User> GetAllWithDetails();
        public User GetByIdWithDetails(int id);
        public User GetByEmailWithDetails(string email);
    }
}