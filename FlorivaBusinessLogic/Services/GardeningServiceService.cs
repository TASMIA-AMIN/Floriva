using AutoMapper;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Models;
using FlorivaDataAccess.Repository;

namespace FlorivaBusinessLogic.Services
{
    public class GardeningServiceService : IGardeningServiceService
    {
        private readonly IGardeningServiceRepository gardeningServiceRepository;
        private readonly IMapper mapper;

        public GardeningServiceService(IGardeningServiceRepository gardeningServiceRepository, IMapper mapper)
        {
            this.gardeningServiceRepository = gardeningServiceRepository;
            this.mapper = mapper;
        }

        public List<GardeningServiceDTO> GetAll()
        {
            var data = this.gardeningServiceRepository.GetAllWithDetails();
            return this.mapper.Map<List<GardeningServiceDTO>>(data);
        }

        public List<GardeningServiceDTO> GetAvailable()
        {
            var data = this.gardeningServiceRepository.GetAvailable();
            return this.mapper.Map<List<GardeningServiceDTO>>(data);
        }

        public List<GardeningServiceDTO> GetByNursery(int nurseryId)
        {
            var data = this.gardeningServiceRepository.GetByNursery(nurseryId);
            return this.mapper.Map<List<GardeningServiceDTO>>(data);
        }

        public GardeningServiceDTO GetById(int id)
        {
            var data = this.gardeningServiceRepository.GetByIdWithDetails(id);
            if (data == null)
                return null;

            return this.mapper.Map<GardeningServiceDTO>(data);
        }

        public GardeningServiceDTO AddGardeningService(GardeningServiceCreateDTO dto)
        {
            var service = this.mapper.Map<GardeningService>(dto);
            this.gardeningServiceRepository.Add(service);
            this.gardeningServiceRepository.Save();

            return this.GetById(service.GardeningServiceId);
        }

        public bool UpdateGardeningService(int id, GardeningServiceUpdateDTO dto)
        {
            var data = this.gardeningServiceRepository.GetById(id);
            if (data == null)
                return false;

            this.mapper.Map(dto, data);

            
            data.ApprovalStatus = "Pending";

            this.gardeningServiceRepository.Save();
            return true;
        }

       
        public bool DeleteGardeningService(int id)
        {
            var data = this.gardeningServiceRepository.GetById(id);
            if (data == null)
                return false;

            data.IsActive = false;
            this.gardeningServiceRepository.Save();
            return true;
        }

        public bool ChangeStatus(int id, string status)
        {
            var data = this.gardeningServiceRepository.GetById(id);
            if (data == null)
                return false;

            data.ApprovalStatus = status;
            this.gardeningServiceRepository.Save();
            return true;
        }
    }
}