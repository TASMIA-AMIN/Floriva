using FlorivaBusinessLogic.DTO.Order;
using FlorivaDataAccess.Enums;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FlorivaMVC.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient;

        Uri baseAddress = new Uri("http://localhost:5293/api/");

        public OrderController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            _httpClient.BaseAddress = baseAddress;
        }

        // Place an order using the customer's cart
        [HttpPost]
        public IActionResult CreateOrder(int userId, OrderCreateDTO dto)
        {
            HttpResponseMessage response =
                _httpClient.PostAsJsonAsync(
                    _httpClient.BaseAddress + "Order/" + userId,
                    dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetMyOrders",
                    new { userId = userId });
            }

            return Content("Unable to place order.");
        }

        // View a particular order
        public IActionResult GetOrder(int userId, int orderId)
        {
            OrderResponseDTO order = new OrderResponseDTO();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Order/" +
                    userId + "/" + orderId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                order = JsonConvert.DeserializeObject<OrderResponseDTO>(data);
            }

            return View(order);
        }

        // View customer's order history
        public IActionResult GetMyOrders(int userId)
        {
            List<OrderResponseDTO> orders = new List<OrderResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Order/MyOrders/" + userId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                orders = JsonConvert.DeserializeObject<List<OrderResponseDTO>>(data);
            }

            return View(orders);
        }

        // Cancel an order
        [HttpPost]
        public IActionResult CancelOrder(int userId, int orderId)
        {
            HttpResponseMessage response =
                _httpClient.PutAsync(
                    _httpClient.BaseAddress + "Order/" +
                    userId + "/Cancel/" + orderId, null).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetMyOrders",
                    new { userId = userId });
            }

            return Content("Unable to cancel order.");
        }

        // View orders received by a nursery
        public IActionResult GetNurseryOrders(int nurseryId)
        {
            List<OrderResponseDTO> orders = new List<OrderResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Order/Nursery/" + nurseryId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                orders = JsonConvert.DeserializeObject<List<OrderResponseDTO>>(data);
            }

            return View(orders);
        }

        // Update order status by nursery
        [HttpPost]
        public IActionResult UpdateOrderStatus(
            int nurseryId, int orderId, OrderStatus status)
        {
            HttpResponseMessage response =
                _httpClient.PutAsJsonAsync(
                    _httpClient.BaseAddress + "Order/Nursery/" +
                    nurseryId + "/UpdateStatus/" + orderId,
                    status).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetNurseryOrders",
                    new { nurseryId = nurseryId });
            }

            return Content("Unable to update order status.");
        }

        // View all orders (admin)
        public IActionResult GetAllOrders()
        {
            List<OrderResponseDTO> orders = new List<OrderResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Order/All").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                orders = JsonConvert.DeserializeObject<List<OrderResponseDTO>>(data);
            }

            return View(orders);
        }

        // Update order status by admin
        [HttpPost]
        public IActionResult AdminUpdateOrderStatus(
            int orderId, OrderStatus status)
        {
            HttpResponseMessage response =
                _httpClient.PutAsJsonAsync(
                    _httpClient.BaseAddress + "Order/Admin/UpdateStatus/" + orderId,
                    status).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAllOrders");
            }

            return Content("Unable to update order status.");
        }

    }
}
