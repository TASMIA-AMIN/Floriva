using FlorivaBusinessLogic.DTO.Payment;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IPaymentService
    {
        PaymentResponseDTO ProcessPayment(
            int userId, int orderId, PaymentCreateDTO dto);
        PaymentResponseDTO GetPayment(int userId, int orderId);

        List<PaymentResponseDTO> GetNurseryPayments(int nurseryId);

        List<PaymentResponseDTO> GetAllPayments();
    }
}
