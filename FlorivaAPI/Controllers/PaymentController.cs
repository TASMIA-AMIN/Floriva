using FlorivaBusinessLogic.DTO.Payment;
using FlorivaBusinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("{userId}/{orderId}")]
        public IActionResult ProcessPayment(
            int userId, int orderId, PaymentCreateDTO dto)
        {
            try
            {
                var data = _paymentService.ProcessPayment(userId, orderId, dto);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("{userId}/{orderId}")]
        public IActionResult GetPayment(int userId, int orderId)
        {
            try
            {
                var data = _paymentService.GetPayment(userId, orderId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Nursery/{nurseryId}")]
        public IActionResult GetNurseryPayments(int nurseryId)
        {
            var data = _paymentService.GetNurseryPayments(nurseryId);
            return Ok(data);
        }

        [HttpGet("All")]
        public IActionResult GetAllPayments()
        {
            var data = _paymentService.GetAllPayments();
            return Ok(data);
        }
    }
}
