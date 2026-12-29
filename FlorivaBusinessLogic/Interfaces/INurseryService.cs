using FlorivaBusinessLogic.DTO;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface INurseryService
    {
        public List<NurseryDTO> GetAll();
        public NurseryDTO GetById(int id);
        public NurseryDTO GetByUser(int userId);
        public NurseryDTO AddNursery(NurseryCreateDTO dto);
        public bool UpdateNursery(int id, NurseryUpdateDTO dto);
        public bool ChangeStatus(int id, string status);
    }
}