using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Cart
{
    public class CartItemResponseDTO
    {
        public int CartItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string? ImagePath { get; set; }

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal Subtotal { get; set; }
    }
}
