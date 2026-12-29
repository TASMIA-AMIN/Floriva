using FlorivaBusinessLogic.DTO;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IGardeningServiceService
    {
        public List<GardeningServiceDTO> GetAll();
        public List<GardeningServiceDTO> GetAvailable();
        public List<GardeningServiceDTO> GetByNursery(int nurseryId);
        public GardeningServiceDTO GetById(int id);
        public GardeningServiceDTO AddGardeningService(GardeningServiceCreateDTO dto);
        public bool UpdateGardeningService(int id, GardeningServiceUpdateDTO dto);
        public bool DeleteGardeningService(int id);
        public bool ChangeStatus(int id, string status);
    }
}