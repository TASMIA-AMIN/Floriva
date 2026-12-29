using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    [Index(nameof(ProductId), IsUnique = true)]
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int AvailableQuantity { get; set; } = 0;

        public int LowStockThreshold { get; set; } = 5;

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public Product Product { get; set; } = null!;
    }
}
