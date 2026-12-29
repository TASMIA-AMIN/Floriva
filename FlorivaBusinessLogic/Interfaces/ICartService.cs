using FlorivaBusinessLogic.DTO.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface ICartService
    {
        CartResponseDTO GetCart(int userId);
        void AddToCart(int userId, CartItemCreateDTO dto);
        void UpdateCartItem(int userId, int cartItemId, int quantity);
        void RemoveFromCart(int userId, int cartItemId);
    }
}
