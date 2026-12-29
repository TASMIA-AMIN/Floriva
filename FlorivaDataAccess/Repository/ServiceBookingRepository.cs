using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public class ServiceBookingRepository : Repository<ServiceBooking>, IServiceBookingRepository
    {
        public ServiceBookingRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public List<ServiceBooking> GetAllWithDetails()
        {
            return this.dbSet
                .Include(x => x.User)
                .Include(x => x.GardeningService)
                .ThenInclude(x => x.Nursery)
                .ToList();
        }

        public List<ServiceBooking> GetByUser(int userId)
        {
            return this.dbSet
                .Include(x => x.User)
                .Include(x => x.GardeningService)
                .ThenInclude(x => x.Nursery)
                .Where(x => x.UserId == userId)
                .ToList();
        }

        public List<ServiceBooking> GetByNursery(int nurseryId)
        {
            return this.dbSet
                .Include(x => x.User)
                .Include(x => x.GardeningService)
                .ThenInclude(x => x.Nursery)
                .Where(x => x.GardeningService.NurseryId == nurseryId)
                .ToList();
        }

        public ServiceBooking GetByIdWithDetails(int id)
        {
            return this.dbSet
                .Include(x => x.User)
                .Include(x => x.GardeningService)
                .ThenInclude(x => x.Nursery)
                .FirstOrDefault(x => x.BookingId == id);
        }
    }
}