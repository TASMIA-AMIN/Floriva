using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        [Required(ErrorMessage = "Please Select the Payment Method!")]
        [StringLength(30, ErrorMessage = "Length Exceeded!")]
        public PaymentMethod PaymentMethod { get; set; }

        [Precision(10,2)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(30)]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        [StringLength(150, ErrorMessage = "Length Exceeded!")]
        public string? TransactionReference { get; set; }

        public DateTime? PaymentDate { get; set; }

        public Order Order { get; set; } = null!;
    }
}
