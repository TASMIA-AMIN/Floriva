using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public List<User> GetAllWithDetails()
        {
            return this.dbSet
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .ToList();
        }

        public User GetByIdWithDetails(int id)
        {
            return this.dbSet
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.UserId == id);
        }

        public User GetByEmailWithDetails(string email)
        {
            return this.dbSet
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .FirstOrDefault(x => x.Email == email);
        }
    }
}