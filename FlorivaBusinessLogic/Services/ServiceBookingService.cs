using AutoMapper;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Models;
using FlorivaDataAccess.Repository;

namespace FlorivaBusinessLogic.Services
{
    public class ServiceBookingService : IServiceBookingService
    {
        private readonly IServiceBookingRepository serviceBookingRepository;
        private readonly IGardeningServiceRepository gardeningServiceRepository;
        private readonly IUserRepository userRepository;
        private readonly IMapper mapper;

        public ServiceBookingService(IServiceBookingRepository serviceBookingRepository,
            IGardeningServiceRepository gardeningServiceRepository, IUserRepository userRepository, IMapper mapper)
        {
            this.serviceBookingRepository = serviceBookingRepository;
            this.gardeningServiceRepository = gardeningServiceRepository;
            this.userRepository = userRepository;
            this.mapper = mapper;
        }

        public List<ServiceBookingDTO> GetAll()
        {
            var data = this.serviceBookingRepository.GetAllWithDetails();
            return this.mapper.Map<List<ServiceBookingDTO>>(data);
        }

        public List<ServiceBookingDTO> GetByUser(int userId)
        {
            var data = this.serviceBookingRepository.GetByUser(userId);
            return this.mapper.Map<List<ServiceBookingDTO>>(data);
        }

        public List<ServiceBookingDTO> GetByNursery(int nurseryId)
        {
            var data = this.serviceBookingRepository.GetByNursery(nurseryId);
            return this.mapper.Map<List<ServiceBookingDTO>>(data);
        }

        public ServiceBookingDTO GetById(int id)
        {
            var data = this.serviceBookingRepository.GetByIdWithDetails(id);
            if (data == null)
                return null;

            return this.mapper.Map<ServiceBookingDTO>(data);
        }

        public ServiceBookingDTO AddBooking(ServiceBookingCreateDTO dto)
        {
            var booking = this.mapper.Map<ServiceBooking>(dto);

            booking.TotalAmount = this.gardeningServiceRepository.GetById(dto.GardeningServiceId).Price;

            this.serviceBookingRepository.Add(booking);
            this.serviceBookingRepository.Save();

            return this.GetById(booking.BookingId);
        }


        public bool UpdateBooking(int id, ServiceBookingUpdateDTO dto)
        {
            var data = this.serviceBookingRepository.GetById(id);
            if (data == null)
                return false;

            this.mapper.Map(dto, data);
            this.serviceBookingRepository.Save();
            return true;
        }

        public bool DeleteBooking(int id)
        {
            var data = this.serviceBookingRepository.GetById(id);
            if (data == null)
                return false;

            this.serviceBookingRepository.Delete(data);
            this.serviceBookingRepository.Save();
            return true;
        }
        public bool ChangeStatus(int id, string status)
        {
            var data = this.serviceBookingRepository.GetById(id);
            if (data == null)
                return false;

            data.BookingStatus = status;
            this.serviceBookingRepository.Save();
            return true;
        }

       
        public bool IsValidStatusChange(string oldStatus, string newStatus)
        {
            if (oldStatus == "Pending")
                return newStatus == "Accepted" || newStatus == "Rejected" || newStatus == "Cancelled";

            if (oldStatus == "Accepted")
                return newStatus == "Completed";

            return false;
        }

        public bool IsValidSelection(int userId, int gardeningServiceId)
        {
            var user = this.userRepository.GetById(userId);
            if (user == null || !user.IsActive)
                return false;

            return this.gardeningServiceRepository.GetAvailable().Any(x => x.GardeningServiceId == gardeningServiceId);
        }
    }
}