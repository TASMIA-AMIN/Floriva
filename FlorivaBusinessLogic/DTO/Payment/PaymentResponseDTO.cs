using FlorivaDataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Payment
{
    public class PaymentResponseDTO
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public decimal Amount { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        public string? TransactionReference { get; set; }

        public DateTime? PaymentDate { get; set; }
    }
}
