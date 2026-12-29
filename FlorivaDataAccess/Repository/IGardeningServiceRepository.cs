using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public interface IGardeningServiceRepository : IRepository<GardeningService>
    {
        public List<GardeningService> GetAllWithDetails();
        public List<GardeningService> GetAvailable();
        public List<GardeningService> GetByNursery(int nurseryId);
        public GardeningService GetByIdWithDetails(int id);
    }
}