using FlorivaDataAccess.Models;

namespace FlorivaDataAccess.Repository
{
    public interface INurseryRepository : IRepository<Nursery>
    {
        public List<Nursery> GetAllWithDetails();
        public Nursery GetByIdWithDetails(int id);
        public Nursery GetByUserWithDetails(int userId);
    }
}