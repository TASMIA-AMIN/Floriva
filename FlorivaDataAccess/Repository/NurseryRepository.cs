using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public class NurseryRepository : Repository<Nursery>, INurseryRepository
    {
        public NurseryRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public List<Nursery> GetAllWithDetails()
        {
            return this.dbSet
                .Include(x => x.User)
                .ToList();
        }

        public Nursery GetByIdWithDetails(int id)
        {
            return this.dbSet
                .Include(x => x.User)
                .FirstOrDefault(x => x.NurseryId == id);
        }

        public Nursery GetByUserWithDetails(int userId)
        {
            return this.dbSet
                .Include(x => x.User)
                .FirstOrDefault(x => x.UserId == userId);
        }
    }
}