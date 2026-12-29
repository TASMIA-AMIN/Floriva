using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class ProductImage
    {
        [Key]
        public int ProductImageId { get; set; }

        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please Add the Image!")]
        [StringLength(300)]
        public string ImagePath { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public Product Product { get; set; } = null!;
    }
}
