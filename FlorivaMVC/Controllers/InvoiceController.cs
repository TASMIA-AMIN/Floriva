using FlorivaBusinessLogic.DTO.Invoice;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FlorivaMVC.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly HttpClient _httpClient;

        Uri baseAddress = new Uri("http://localhost:5293/api/");

        public InvoiceController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            _httpClient.BaseAddress = baseAddress;
        }

        // Generate invoice for an order
        [HttpPost]
        public IActionResult CreateInvoice(int orderId)
        {
            HttpResponseMessage response =
                _httpClient.PostAsync(
                    _httpClient.BaseAddress + "Invoice/" + orderId,
                    null).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetInvoice",
                    new { userId = 1, orderId = orderId });
            }

            return Content("Unable to generate invoice.");
        }

        // View customer's invoice
        public IActionResult GetInvoice(int userId, int orderId)
        {
            InvoiceResponseDTO invoice = new InvoiceResponseDTO();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Invoice/" +
                    userId + "/" + orderId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                invoice = JsonConvert.DeserializeObject<InvoiceResponseDTO>(data);
            }

            return View(invoice);
        }

        // View invoices associated with a nursery
        public IActionResult GetNurseryInvoices(int nurseryId)
        {
            List<InvoiceResponseDTO> invoices =
                new List<InvoiceResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Invoice/Nursery/" +
                    nurseryId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                invoices =
                    JsonConvert.DeserializeObject<List<InvoiceResponseDTO>>(data);
            }

            return View(invoices);
        }

        // View all invoices (admin)
        public IActionResult GetAllInvoices()
        {
            List<InvoiceResponseDTO> invoices =
                new List<InvoiceResponseDTO>();

            HttpResponseMessage response =
                _httpClient.GetAsync(
                    _httpClient.BaseAddress + "Invoice/All").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                invoices =
                    JsonConvert.DeserializeObject<List<InvoiceResponseDTO>>(data);
            }

            return View(invoices);
        }
    }
}
