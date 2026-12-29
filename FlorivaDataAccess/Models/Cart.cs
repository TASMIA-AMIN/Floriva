using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(UserId), IsUnique = true)]
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
