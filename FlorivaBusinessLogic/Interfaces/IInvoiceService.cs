using FlorivaBusinessLogic.DTO.Invoice;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface IInvoiceService
    {
        InvoiceResponseDTO CreateInvoice(int orderId);

        InvoiceResponseDTO GetInvoice(int userId, int orderId);

        List<InvoiceResponseDTO> GetNurseryInvoices(int nurseryId);

        List<InvoiceResponseDTO> GetAllInvoices();
    }
}
