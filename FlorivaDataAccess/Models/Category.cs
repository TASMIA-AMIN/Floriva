using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(CategoryName), IsUnique = true)]
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please Enter the Category Name!")]
        [StringLength(100, ErrorMessage = "Length Exceeded!")]
        public string CategoryName { get; set; }

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? Description { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
