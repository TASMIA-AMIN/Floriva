using FlorivaBusinessLogic.DTO;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IServiceBookingService
    {
        public List<ServiceBookingDTO> GetAll();
        public List<ServiceBookingDTO> GetByUser(int userId);
        public List<ServiceBookingDTO> GetByNursery(int nurseryId);
        public ServiceBookingDTO GetById(int id);
        public ServiceBookingDTO AddBooking(ServiceBookingCreateDTO dto);
        public bool UpdateBooking(int id, ServiceBookingUpdateDTO dto);
        public bool DeleteBooking(int id);
        public bool ChangeStatus(int id, string status);
        public bool IsValidStatusChange(string oldStatus, string newStatus);
        public bool IsValidSelection(int userId, int gardeningServiceId);
    }
}