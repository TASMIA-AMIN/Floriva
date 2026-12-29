using AutoMapper;
using FlorivaBusinessLogic.DTO.Cart;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Enums;
using FlorivaDataAccess.Models;

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace FlorivaBusinessLogic.Services
{
    public class CartService : ICartService
    {
        private readonly FlorivaDbContext _context;
        private readonly IMapper _mapper;

        public CartService(FlorivaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public CartResponseDTO GetCart(int userId)
        {
            var data = this._context.Carts.Include(x => x.CartItems).ThenInclude(x => x.Product).ThenInclude(x => x.ProductImages).FirstOrDefault(x => x.UserId == userId);

            
            if (data is null)
            {
                Cart cart = new Cart();
                cart.UserId = userId;

                this._context.Carts.Add(cart);
                this._context.SaveChanges();

                data = cart;
            }

            return this._mapper.Map<CartResponseDTO>(data);
        }

        public void AddToCart(int userId, CartItemCreateDTO dto)
        {
            var product = this._context.Products.Include(x => x.Inventory).FirstOrDefault(x => x.ProductId == dto.ProductId);

            if (product is null)
                throw new Exception("Product not found.");

            if (!product.IsActive ||
                product.ApprovalStatus != ApprovalStatus.Approved)
                throw new Exception("This product is not available.");

            if (product.Inventory is null ||
                product.Inventory.AvailableQuantity < dto.Quantity)
                throw new Exception("Insufficient stock.");

            var cart = this._context.Carts.FirstOrDefault(x => x.UserId == userId);

            if (cart is null)
            {
                cart = new Cart();
                cart.UserId = userId;

                this._context.Carts.Add(cart);
                this._context.SaveChanges();
            }

            var data = this._context.CartItems.FirstOrDefault(x => x.CartId == cart.CartId && x.ProductId == dto.ProductId);

            if (data is not null)
            {
                int newQuantity = data.Quantity + dto.Quantity;

                if (newQuantity > product.Inventory.AvailableQuantity)
                    throw new Exception("Requested quantity exceeds available stock.");

                data.Quantity = newQuantity;
            }
            else
            {
                CartItem item = this._mapper.Map<CartItem>(dto);
                item.CartId = cart.CartId;

                this._context.CartItems.Add(item);
            }

            this._context.SaveChanges();
        }

        
        public void UpdateCartItem(int userId, int cartItemId, int quantity)
        {
            if (quantity < 1)
                throw new Exception("Quantity must be at least 1.");

            var data = this._context.CartItems.Include(x => x.Product).ThenInclude(x => x.Inventory).FirstOrDefault(x => x.CartItemId == cartItemId && x.Cart.UserId == userId);

            if (data is null)
                throw new Exception("Cart item not found.");

            if (data.Product.Inventory is null ||
                quantity > data.Product.Inventory.AvailableQuantity)
                throw new Exception("Insufficient stock.");

            data.Quantity = quantity;

            this._context.SaveChanges();
        }

        
        public void RemoveFromCart(int userId, int cartItemId)
        {
            var data = this._context.CartItems.FirstOrDefault(x => x.CartItemId == cartItemId && x.Cart.UserId == userId);

            if (data is null)
                throw new Exception("Cart item not found.");

            this._context.CartItems.Remove(data);
            this._context.SaveChanges();
        }
    }
}
