namespace FlorivaBusinessLogic.DTO
{
    public class NurseryDTO
    {
        public int NurseryId { get; set; }
        public int UserId { get; set; }
        public string OwnerName { get; set; }
        public string NurseryName { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string? ProfileImage { get; set; }
        public string VerificationStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}