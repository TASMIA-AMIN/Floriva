using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        public int UserId { get; set; }

        public int? ProductId { get; set; }

        public int? GardeningServiceId { get; set; }

        [Range(1,5,ErrorMessage = "Range Must be Between 1-5!")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Length Exceeded!")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;

        public Product? Product { get; set; }

        public GardeningService? GardeningService { get; set; } 
    }
}
