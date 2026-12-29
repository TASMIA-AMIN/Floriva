using FlorivaDataAccess.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Payment
{
    public class PaymentCreateDTO
    {
        [Required(ErrorMessage = "Please select a payment method.")]
        public PaymentMethod? PaymentMethod { get; set; }
    }
}
