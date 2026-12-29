using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Order
{
    public class OrderCreateDTO
    {
        [Required(ErrorMessage = "Please enter your delivery address!")]
        [StringLength(300, ErrorMessage = "Delivery address cannot exceed 300 characters.")]
        public string DeliveryAddress { get; set; }
    }
}
