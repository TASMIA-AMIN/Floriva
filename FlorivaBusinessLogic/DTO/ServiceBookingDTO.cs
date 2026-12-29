namespace FlorivaBusinessLogic.DTO
{
    public class ServiceBookingDTO
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public string CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public int GardeningServiceId { get; set; }
        public string ServiceName { get; set; }
        public int NurseryId { get; set; }
        public string NurseryName { get; set; }
        public DateTime BookingDate { get; set; }
        public string Address { get; set; }
        public string? GardenImage { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}