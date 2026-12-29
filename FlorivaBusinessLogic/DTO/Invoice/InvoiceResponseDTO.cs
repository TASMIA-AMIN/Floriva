using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Invoice
{
    public class InvoiceResponseDTO
    {
        public int InvoiceId { get; set; }

        public int OrderId { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime IssueDate { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
