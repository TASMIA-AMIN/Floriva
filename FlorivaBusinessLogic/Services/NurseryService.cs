using AutoMapper;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Models;
using FlorivaDataAccess.Repository;

namespace FlorivaBusinessLogic.Services
{
    public class NurseryService : INurseryService
    {
        private readonly INurseryRepository nurseryRepository;
        private readonly IMapper mapper;

        public NurseryService(INurseryRepository nurseryRepository, IMapper mapper)
        {
            this.nurseryRepository = nurseryRepository;
            this.mapper = mapper;
        }

        public List<NurseryDTO> GetAll()
        {
            var data = this.nurseryRepository.GetAllWithDetails();
            return this.mapper.Map<List<NurseryDTO>>(data);
        }

        public NurseryDTO GetById(int id)
        {
            var data = this.nurseryRepository.GetByIdWithDetails(id);
            if (data == null)
                return null;

            return this.mapper.Map<NurseryDTO>(data);
        }

        public NurseryDTO GetByUser(int userId)
        {
            var data = this.nurseryRepository.GetByUserWithDetails(userId);
            if (data == null)
                return null;

            return this.mapper.Map<NurseryDTO>(data);
        }

      
        public NurseryDTO AddNursery(NurseryCreateDTO dto)
        {
            var nursery = this.mapper.Map<Nursery>(dto);
            this.nurseryRepository.Add(nursery);
            this.nurseryRepository.Save();

            return this.GetById(nursery.NurseryId);
        }

        public bool UpdateNursery(int id, NurseryUpdateDTO dto)
        {
            var data = this.nurseryRepository.GetById(id);
            if (data == null)
                return false;

            this.mapper.Map(dto, data);

            if (data.VerificationStatus == "Rejected")
                data.VerificationStatus = "Pending";

            this.nurseryRepository.Save();
            return true;
        }

        public bool ChangeStatus(int id, string status)
        {
            var data = this.nurseryRepository.GetById(id);
            if (data == null)
                return false;

            data.VerificationStatus = status;
            this.nurseryRepository.Save();
            return true;
        }
    }
}