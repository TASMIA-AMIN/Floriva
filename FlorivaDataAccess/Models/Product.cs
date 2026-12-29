using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public int NurseryId { get; set; }

        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please Enter the Product Name!")]
        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        public string ProductName { get; set; }

        [StringLength(500, ErrorMessage = "Length Exceeded!")]
        public string? Description { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(20)]
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public Nursery Nursery { get; set; } = null!;

        public Category Category { get; set; } = null!;

        public List<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        public Inventory? Inventory { get; set; }

        public List<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();

        public List<Review> Reviews { get; set; } = new List<Review>();

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
