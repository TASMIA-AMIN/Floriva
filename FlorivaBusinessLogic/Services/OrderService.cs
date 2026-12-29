using AutoMapper;
using FlorivaBusinessLogic.DTO.Order;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Enums;
using FlorivaDataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Services
{
    public class OrderService : IOrderService
    {
        private readonly FlorivaDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(FlorivaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        
        public List<OrderResponseDTO> CreateOrder(int userId, OrderCreateDTO dto)
        {
            var cart = this._context.Carts.Include(x => x.CartItems).ThenInclude(x => x.Product).ThenInclude(x => x.Inventory).FirstOrDefault(x => x.UserId == userId);

            if (cart is null || cart.CartItems.Count == 0)
                throw new Exception("Your cart is empty.");

            foreach (var item in cart.CartItems)
            {
                if (!item.Product.IsActive ||
                    item.Product.ApprovalStatus != ApprovalStatus.Approved)
                    throw new Exception("A product in your cart is unavailable.");

                if (item.Product.Inventory is null ||
                    item.Quantity > item.Product.Inventory.AvailableQuantity)
                    throw new Exception("Insufficient stock for a product in your cart.");
            }

            List<Order> orders = new List<Order>();

            var groupedItems = cart.CartItems.GroupBy(x => x.Product.NurseryId);

            foreach (var group in groupedItems)
            {
                Order order = new Order();

                order.UserId = userId;
                order.NurseryId = group.Key;
                order.DeliveryAddress = dto.DeliveryAddress;
                order.OrderDate = DateTime.Now;
                order.OrderStatus = OrderStatus.Pending;

                foreach (var item in group)
                {
                    OrderItem orderItem = new OrderItem();

                    orderItem.ProductId = item.ProductId;
                    orderItem.Quantity = item.Quantity;
                    orderItem.UnitPrice = item.Product.Price;
                    orderItem.Subtotal = item.Product.Price * item.Quantity;

                    order.OrderItems.Add(orderItem);


                    item.Product.Inventory.AvailableQuantity -= item.Quantity;
                    item.Product.Inventory.LastUpdated = DateTime.Now;

                    order.TotalAmount += orderItem.Subtotal;
                }

                orders.Add(order);
            }

            this._context.Orders.AddRange(orders);

            
            this._context.CartItems.RemoveRange(cart.CartItems);

            this._context.SaveChanges();

            return this._mapper.Map<List<OrderResponseDTO>>(orders);
        }

        public OrderResponseDTO GetOrder(int userId, int orderId)
        {
            var data = this._context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Product).FirstOrDefault(x => x.OrderId == orderId && x.UserId == userId);

            if (data is null)
                throw new Exception("Order not found.");

            return this._mapper.Map<OrderResponseDTO>(data);
        }

        
        public List<OrderResponseDTO> GetMyOrders(int userId)
        {
            var data = this._context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Product).Where(x => x.UserId == userId).ToList();

            return this._mapper.Map<List<OrderResponseDTO>>(data);
        }

        
        public void CancelOrder(int userId, int orderId)
        {
            var data = this._context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Product).ThenInclude(x => x.Inventory).FirstOrDefault(x => x.OrderId == orderId && x.UserId == userId);

            if (data is null)
                throw new Exception("Order not found.");

            if (data.OrderStatus != OrderStatus.Pending)
                throw new Exception("Only pending orders can be cancelled.");

            data.OrderStatus = OrderStatus.Cancelled;

            foreach (var item in data.OrderItems)
            {
                if (item.Product.Inventory is not null)
                {
                    item.Product.Inventory.AvailableQuantity += item.Quantity;
                    item.Product.Inventory.LastUpdated = DateTime.Now;
                }
            }

            this._context.SaveChanges();
        }

        public List<OrderResponseDTO> GetNurseryOrders(int nurseryId)
        {
            var data = this._context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Product).Where(x => x.NurseryId == nurseryId).ToList();

            return this._mapper.Map<List<OrderResponseDTO>>(data);
        }

        public void UpdateOrderStatus(int nurseryId, int orderId, OrderStatus status)
        {
            var data = this._context.Orders.FirstOrDefault(x => x.OrderId == orderId && x.NurseryId == nurseryId);

            if (data is null)
                throw new Exception("Order not found.");

            if (!Enum.IsDefined(typeof(OrderStatus), status))
                throw new Exception("Invalid order status.");

            data.OrderStatus = status;

            this._context.SaveChanges();
        }

        public List<OrderResponseDTO> GetAllOrders()
        {
            var data = this._context.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Product).ToList();

            return this._mapper.Map<List<OrderResponseDTO>>(data);
        }

        public void AdminUpdateOrderStatus(int orderId, OrderStatus status)
        {
            var data = this._context.Orders.FirstOrDefault(x => x.OrderId == orderId);

            if (data is null)
                throw new Exception("Order not found.");

            if (!Enum.IsDefined(typeof(OrderStatus), status))
                throw new Exception("Invalid order status.");

            data.OrderStatus = status;

            this._context.SaveChanges();
        }
    }
}
