using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public interface IServiceBookingRepository : IRepository<ServiceBooking>
    {
        public List<ServiceBooking> GetAllWithDetails();
        public List<ServiceBooking> GetByUser(int userId);
        public List<ServiceBooking> GetByNursery(int nurseryId);
        public ServiceBooking GetByIdWithDetails(int id);
    }
}