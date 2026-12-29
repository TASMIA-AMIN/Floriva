using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(OrderId), IsUnique = true)]
    [Index(nameof(InvoiceNumber), IsUnique = true)]
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public int OrderId { get; set; }

        [Required(ErrorMessage = "Please Enter the Invoice Number!")]
        [StringLength(50, ErrorMessage = "Length Exceeded!")]
        public string InvoiceNumber { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Precision(10,2)]
        public decimal TotalAmount { get; set; }

        public Order Order { get; set; } = null!;
    }
}
