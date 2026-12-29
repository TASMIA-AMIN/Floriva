using FlorivaBusinessLogic.DTO.Order;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }


        [HttpPost("{userId}")]
        public IActionResult CreateOrder(int userId, OrderCreateDTO dto)
        {
            try
            {
                var data = _orderService.CreateOrder(userId, dto);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{userId}/{orderId}")]
        public IActionResult GetOrder(int userId, int orderId)
        {
            try
            {
                var data = _orderService.GetOrder(userId, orderId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("MyOrders/{userId}")]
        public IActionResult GetMyOrders(int userId)
        {
            var data = _orderService.GetMyOrders(userId);
            return Ok(data);
        }

        
        [HttpPut("{userId}/Cancel/{orderId}")]
        public IActionResult CancelOrder(int userId, int orderId)
        {
            try
            {
                _orderService.CancelOrder(userId, orderId);
                return Ok("Order cancelled successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("Nursery/{nurseryId}")]
        public IActionResult GetNurseryOrders(int nurseryId)
        {
            var data = _orderService.GetNurseryOrders(nurseryId);
            return Ok(data);
        }


        [HttpPut("Nursery/{nurseryId}/UpdateStatus/{orderId}")]
        public IActionResult UpdateOrderStatus(
            int nurseryId, int orderId, [FromBody] OrderStatus status)
        {
            try
            {
                _orderService.UpdateOrderStatus(nurseryId, orderId, status);
                return Ok("Order status updated successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("All")]
        public IActionResult GetAllOrders()
        {
            var data = _orderService.GetAllOrders();
            return Ok(data);
        }

        [HttpPut("Admin/UpdateStatus/{orderId}")]
        public IActionResult AdminUpdateOrderStatus(
            int orderId, [FromBody] OrderStatus status)
        {
            try
            {
                _orderService.AdminUpdateOrderStatus(orderId, status);
                return Ok("Order status updated successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
