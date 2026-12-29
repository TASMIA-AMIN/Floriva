using FlorivaBusinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost("{orderId}")]
        public IActionResult CreateInvoice(int orderId)
        {
            try
            {
                var data = _invoiceService.CreateInvoice(orderId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{userId}/{orderId}")]
        public IActionResult GetInvoice(int userId, int orderId)
        {
            try
            {
                var data = _invoiceService.GetInvoice(userId, orderId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Nursery/{nurseryId}")]
        public IActionResult GetNurseryInvoices(int nurseryId)
        {
            var data = _invoiceService.GetNurseryInvoices(nurseryId);
            return Ok(data);
        }


        [HttpGet("All")]
        public IActionResult GetAllInvoices()
        {
            var data = _invoiceService.GetAllInvoices();
            return Ok(data);
        }
    }
}
