using FlorivaBusinessLogic.DTO.Payment;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FlorivaMVC.Controllers
{
    public class PaymentController : Controller
    {
        private readonly HttpClient _httpClient;

        Uri baseAddress = new Uri("http://localhost:5293/api/");

        public PaymentController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            _httpClient.BaseAddress = baseAddress;
        }

        // Display payment form
        [HttpGet]
        public IActionResult ProcessPayment(int userId, int orderId)
        {
            ViewBag.UserId = userId;
            ViewBag.OrderId = orderId;

            return View();
        }

        // Submit payment details
        [HttpPost]
        public IActionResult ProcessPayment(
            int userId, int orderId, PaymentCreateDTO dto)
        {
            HttpResponseMessage response =
                _httpClient.PostAsJsonAsync(
                    _httpClient.BaseAddress + "Payment/" +
                    userId + "/" + orderId, dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetPayment",
                    new { userId = userId, orderId = orderId });
            }

            return View(dto);
        }

        // View payment details
        public IActionResult GetPayment(int userId, int orderId)
        {
            PaymentResponseDTO payment = new PaymentResponseDTO();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Payment/" +
                    userId + "/" + orderId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                payment = JsonConvert.DeserializeObject<PaymentResponseDTO>(data);
            }

            return View(payment);
        }

        // View payments associated with a nursery
        public IActionResult GetNurseryPayments(int nurseryId)
        {
            List<PaymentResponseDTO> payments =
                new List<PaymentResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Payment/Nursery/" +
                    nurseryId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                payments =
                    JsonConvert.DeserializeObject<List<PaymentResponseDTO>>(data);
            }

            return View(payments);
        }

        // View all payments (admin)
        public IActionResult GetAllPayments()
        {
            List<PaymentResponseDTO> payments =
                new List<PaymentResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Payment/All").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                payments =
                    JsonConvert.DeserializeObject<List<PaymentResponseDTO>>(data);
            }

            return View(payments);
        }
    }
}
