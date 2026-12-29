using FlorivaBusinessLogic.DTO.Notification;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FlorivaMVC.Controllers
{
    public class NotificationController : Controller
    {
        private readonly HttpClient _httpClient;

        Uri baseAddress = new Uri("http://localhost:5293/api/");

        public NotificationController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            _httpClient.BaseAddress = baseAddress;
        }

        // Display notifications for a particular user
        public IActionResult GetNotifications(int userId)
        {
            List<NotificationResponseDTO> notifications =
                new List<NotificationResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Notification/" + userId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                notifications =
                    JsonConvert.DeserializeObject<List<NotificationResponseDTO>>(data);
            }

            return View(notifications);
        }

        // Mark a notification as read
        [HttpPost]
        public IActionResult MarkAsRead(int userId, int notificationId)
        {
            HttpResponseMessage response =
                _httpClient.PutAsync(
                    _httpClient.BaseAddress + "Notification/" +
                    userId + "/MarkAsRead/" + notificationId,
                    null).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetNotifications",
                    new { userId = userId });
            }

            return Content("Unable to mark notification as read.");
        }

        // Send notification to all active users (admin)
        [HttpPost]
        public IActionResult SendNotificationToAll(NotificationCreateDTO dto)
        {
            HttpResponseMessage response =
                _httpClient.PostAsJsonAsync(
                    _httpClient.BaseAddress + "Notification/SendToAll",
                    dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetNotifications",
                    new { userId = 1 });
            }

            return Content("Unable to send notifications.");
        }
    }
}
