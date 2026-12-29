using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
    public class NurseryUpdateDTO
    {
        [Required]
        public int NurseryId { get; set; }

        [Required, StringLength(150)]
        public string NurseryName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required, StringLength(300)]
        public string Address { get; set; }

        [Required, StringLength(20)]
        public string ContactNumber { get; set; }

        [StringLength(300)]
        public string? ProfileImage { get; set; }
    }
}