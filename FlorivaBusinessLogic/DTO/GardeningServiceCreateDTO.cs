using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class GardeningServiceCreateDTO
    {
        [Range(1, int.MaxValue)]
        public int NurseryId { get; set; }

        [Required, StringLength(150)]
        public string ServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 1000000, ErrorMessage = "Price should be between 1 to 1000000")]
        public decimal Price { get; set; }

        [StringLength(300)]
        public string? ServiceImage { get; set; }
    }
}