using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Nursery
    {
        [Key]
        public int NurseryId { get; set; }

      
        public int UserId { get; set; }
        public User User { get; set; }

        [StringLength(150)]
        public string NurseryName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(300)]
        public string Address { get; set; }

        [StringLength(20)]
        public string ContactNumber { get; set; }

        [StringLength(300)]
        public string? ProfileImage { get; set; }

        
        [StringLength(20)]
        public string VerificationStatus { get; set; } 

        public DateTime CreatedAt { get; set; }

     
        public List<GardeningService> GardeningServices { get; set; } = new List<GardeningService>();
    }
}