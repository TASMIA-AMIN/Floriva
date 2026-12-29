using FlorivaDataAccess.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Order
{
    public class OrderStatusUpdateDTO
    {
        [Required(ErrorMessage = "Please select an order status.")]
        public OrderStatus? OrderStatus { get; set; }
    }
}
