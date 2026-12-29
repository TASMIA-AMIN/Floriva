using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Cart
{
    public class CartResponseDTO
    {
        public int CartId { get; set; }

        public int UserId { get; set; }

        public List<CartItemResponseDTO> CartItems { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
