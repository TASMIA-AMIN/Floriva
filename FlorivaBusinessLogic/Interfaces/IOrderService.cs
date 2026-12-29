using FlorivaBusinessLogic.DTO.Order;
using FlorivaDataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IOrderService
    {
        List<OrderResponseDTO> CreateOrder(int userId, OrderCreateDTO dto);
        OrderResponseDTO GetOrder(int userId, int orderId);
        List<OrderResponseDTO> GetMyOrders(int userId);
        void CancelOrder(int userId, int orderId);

        List<OrderResponseDTO> GetNurseryOrders(int nurseryId);
        void UpdateOrderStatus(int nurseryId, int orderId, OrderStatus status);

        List<OrderResponseDTO> GetAllOrders();
        void AdminUpdateOrderStatus(int orderId, OrderStatus status);
    }
}
