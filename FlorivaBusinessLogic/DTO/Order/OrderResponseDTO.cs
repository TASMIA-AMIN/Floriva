using System;
using System.Collections.Generic;
using System.Text;
using FlorivaDataAccess.Enums;

namespace FlorivaBusinessLogic.DTO.Order
{
    public class OrderResponseDTO
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public int NurseryId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public string DeliveryAddress { get; set; }

        public List<OrderItemResponseDTO> OrderItems { get; set; }
    }
}
