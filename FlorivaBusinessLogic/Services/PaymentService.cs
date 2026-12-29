using AutoMapper;
using FlorivaBusinessLogic.DTO.Payment;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Enums;
using FlorivaDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly FlorivaDbContext _context;
        private readonly IMapper _mapper;

        public PaymentService(FlorivaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public PaymentResponseDTO ProcessPayment(
            int userId, int orderId, PaymentCreateDTO dto)
        {
            var order = this._context.Orders.FirstOrDefault(x => x.OrderId == orderId && x.UserId == userId);

            if (order is null)
                throw new Exception("Order not found.");

            if (order.OrderStatus == OrderStatus.Cancelled)
                throw new Exception("Cannot pay for a cancelled order.");

            var existingPayment = this._context.Payments
                .FirstOrDefault(x => x.OrderId == orderId);

            if (existingPayment is not null)
                throw new Exception("Payment already exists for this order.");

            if (!dto.PaymentMethod.HasValue ||
                !Enum.IsDefined(typeof(PaymentMethod), dto.PaymentMethod.Value))
                throw new Exception("Please select a valid payment method.");

            Payment payment = new Payment();

            payment.OrderId = orderId;
            payment.PaymentMethod = dto.PaymentMethod.Value;
            payment.Amount = order.TotalAmount;
            payment.PaymentStatus = PaymentStatus.Pending;

            this._context.Payments.Add(payment);
            this._context.SaveChanges();

            return this._mapper.Map<PaymentResponseDTO>(payment);
        }

        public PaymentResponseDTO GetPayment(int userId, int orderId)
        {
            var data = this._context.Payments.FirstOrDefault(x => x.OrderId == orderId && x.Order.UserId == userId);

            if (data is null)
                throw new Exception("Payment not found.");

            return this._mapper.Map<PaymentResponseDTO>(data);
        }

        public List<PaymentResponseDTO> GetNurseryPayments(int nurseryId)
        {
            var data = this._context.Payments.Where(x => x.Order.NurseryId == nurseryId).ToList();

            return this._mapper.Map<List<PaymentResponseDTO>>(data);
        }

        
        public List<PaymentResponseDTO> GetAllPayments()
        {
            var data = this._context.Payments.ToList();

            return this._mapper.Map<List<PaymentResponseDTO>>(data);
        }
    }
}
