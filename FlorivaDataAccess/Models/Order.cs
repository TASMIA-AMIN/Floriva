using FlorivaDataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public int NurseryId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Precision(10,2)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(30)]
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        [Required(ErrorMessage = "Please Enter the Delivery Address!")]
        [StringLength(300, ErrorMessage = "Length Exceeded")]
        public string DeliveryAddress { get; set; }

        public User User { get; set; } = null!;

        public Nursery Nursery { get; set; } = null!;

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public Payment? Payment { get; set; } 

        public Invoice? Invoice { get; set; } 
    }
}
