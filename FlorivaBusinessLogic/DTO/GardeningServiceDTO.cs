namespace FlorivaBusinessLogic.DTO
{
    public class GardeningServiceDTO
    {
        public int GardeningServiceId { get; set; }
        public int NurseryId { get; set; }
        public string NurseryName { get; set; }
        public string ServiceName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ServiceImage { get; set; }
        public string ApprovalStatus { get; set; }
        public bool IsActive { get; set; }
    }
}