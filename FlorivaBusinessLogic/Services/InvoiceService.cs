using AutoMapper;
using FlorivaBusinessLogic.DTO.Invoice;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly FlorivaDbContext _context;
        private readonly IMapper _mapper;

        public InvoiceService(FlorivaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public InvoiceResponseDTO CreateInvoice(int orderId)
        {
            var order = this._context.Orders.FirstOrDefault(x => x.OrderId == orderId);

            if (order is null)
                throw new Exception("Order not found.");

            var existingInvoice = this._context.Invoices
                .FirstOrDefault(x => x.OrderId == orderId);

            if (existingInvoice is not null)
                throw new Exception("Invoice already exists for this order.");

            Invoice invoice = new Invoice();

            invoice.OrderId = orderId;
            invoice.InvoiceNumber =
                "FL-" + orderId + "-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            invoice.IssueDate = DateTime.Now;
            invoice.TotalAmount = order.TotalAmount;

            this._context.Invoices.Add(invoice);
            this._context.SaveChanges();

            return this._mapper.Map<InvoiceResponseDTO>(invoice);
        }

        public InvoiceResponseDTO GetInvoice(int userId, int orderId)
        {
            var data = this._context.Invoices.FirstOrDefault(x => x.OrderId == orderId && x.Order.UserId == userId);

            if (data is null)
                throw new Exception("Invoice not found.");

            return this._mapper.Map<InvoiceResponseDTO>(data);
        }

        public List<InvoiceResponseDTO> GetNurseryInvoices(int nurseryId)
        {
            var data = this._context.Invoices.Where(x => x.Order.NurseryId == nurseryId).ToList();

            return this._mapper.Map<List<InvoiceResponseDTO>>(data);
        }

        public List<InvoiceResponseDTO> GetAllInvoices()
        {
            var data = this._context.Invoices.ToList();

            return this._mapper.Map<List<InvoiceResponseDTO>>(data);
        }
    }
}
