using FlorivaBusinessLogic.Interfaces;
using FlorivaBusinessLogic.DTO.Notification;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("{userId}")]
        public IActionResult GetNotifications(int userId)
        {
            var data = _notificationService.GetNotifications(userId);
            return Ok(data);
        }

        [HttpPut("{userId}/MarkAsRead/{notificationId}")]
        public IActionResult MarkAsRead(int userId, int notificationId)
        {
            try
            {
                _notificationService.MarkAsRead(userId, notificationId);
                return Ok("Notification marked as read!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{userId}")]
        public IActionResult CreateNotification(int userId, NotificationCreateDTO dto)
        {
            try
            {
                _notificationService.CreateNotification(
                    userId, dto.Title, dto.Message);

                return Ok("Notification created successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SendToAll")]
        public IActionResult SendNotificationToAll(NotificationCreateDTO dto)
        {
            try
            {
                _notificationService.SendNotificationToAll(
                    dto.Title, dto.Message);

                return Ok("Notifications sent successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    
}
