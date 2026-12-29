using FlorivaDataAccess.Enums;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class StockTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please Enter the Transaction Type!")]
        [StringLength(30, ErrorMessage = "Length Exceeded!")]
        public TransactionType TransactionType { get; set; } 

        [Required(ErrorMessage = "Please Enter the Product Quantity!")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [StringLength(300, ErrorMessage = "Length Exceeded!")]
        public string? Remarks { get; set; }

        public Product Product { get; set; } = null!;
    }
}
