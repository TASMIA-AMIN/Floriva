using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public class GardeningServiceRepository : Repository<GardeningService>, IGardeningServiceRepository
    {
        public GardeningServiceRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public List<GardeningService> GetAllWithDetails()
        {
            return this.dbSet
                .Include(x => x.Nursery)
                .ToList();
        }

       
        public List<GardeningService> GetAvailable()
        {
            return this.dbSet
                .Include(x => x.Nursery)
                .Where(x => x.ApprovalStatus == "Approved" && x.IsActive
                    && x.Nursery.VerificationStatus == "Approved" && x.Nursery.User.IsActive)
                .ToList();
        }

       
        public List<GardeningService> GetByNursery(int nurseryId)
        {
            return this.dbSet
                .Include(x => x.Nursery)
                .Where(x => x.NurseryId == nurseryId && x.IsActive)
                .ToList();
        }

        public GardeningService GetByIdWithDetails(int id)
        {
            return this.dbSet
                .Include(x => x.Nursery)
                .FirstOrDefault(x => x.GardeningServiceId == id);
        }
    }
}