using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using FlorivaMVC.Filters;
using FlorivaMVC.Helpers;
using FlorivaMVC.Models;

namespace FlorivaMVC.Controllers
{
    public class BookingController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5054/api/");

        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;

        public BookingController(HttpClient httpClient, IWebHostEnvironment environment)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = baseAddress;
            this._environment = environment;
        }

      
        [CustomAuthorize("Customer")]
        public IActionResult Create(int id)
        {
            var service = GetService(id);
            if (service == null)
                return NotFound();

            ViewBag.Service = service;
            return View(new ServiceBookingViewModel() { GardeningServiceId = id, BookingDate = DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Customer")]
        public IActionResult Create(ServiceBookingViewModel model)
        {
            var service = GetService(model.GardeningServiceId);
            if (service == null)
                return NotFound();

            if (model.BookingDate.Date < DateTime.Today)
                ModelState.AddModelError("BookingDate", "Booking date can not be in the past");

            if (model.ImageFile != null && !ImageHelper.IsValid(model.ImageFile))
                ModelState.AddModelError("ImageFile", "Only jpg or png image, maximum 2 MB");

            if (!ModelState.IsValid)
            {
                ViewBag.Service = service;
                return View(model);
            }

            model.UserId = GetUserId();
            model.GardenImage = model.ImageFile != null ? ImageHelper.Save(model.ImageFile, _environment.WebRootPath, "garden") : null;

            HttpResponseMessage response = this._httpClient.PostAsync(_httpClient.BaseAddress + "ServiceBookings", ToJson(model)).Result;

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Booking could not be saved.");
                ViewBag.Service = service;
                return View(model);
            }

            TempData["Message"] = "Booking Saved";
            return RedirectToAction("MyBookings");
        }

        [CustomAuthorize("Customer")]
        public IActionResult MyBookings()
        {
            return View(GetMyBookings());
        }

        [CustomAuthorize("Customer")]
        public IActionResult Edit(int id)
        {
            var booking = GetMyBooking(id);
            if (booking == null || booking.BookingStatus != "Pending")
                return NotFound();

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Customer")]
        public IActionResult Edit(ServiceBookingViewModel model)
        {
           
            var booking = GetMyBooking(model.BookingId);
            if (booking == null || booking.BookingStatus != "Pending")
                return NotFound();

            if (model.BookingDate.Date < DateTime.Today)
                ModelState.AddModelError("BookingDate", "Booking date can not be in the past");

            if (model.ImageFile != null && !ImageHelper.IsValid(model.ImageFile))
                ModelState.AddModelError("ImageFile", "Only jpg or png image, maximum 2 MB");

            model.ServiceName = booking.ServiceName;
            model.GardenImage = booking.GardenImage;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            
            if (model.ImageFile != null)
                model.GardenImage = ImageHelper.Save(model.ImageFile, _environment.WebRootPath, "garden");

            HttpResponseMessage response = this._httpClient.PutAsync(_httpClient.BaseAddress + "ServiceBookings/" + model.BookingId, ToJson(model)).Result;

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Booking could not be updated.");
                return View(model);
            }

            TempData["Message"] = "Booking Updated";
            return RedirectToAction("MyBookings");
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Customer")]
        public IActionResult Delete(int id)
        {
            if (GetMyBooking(id) == null)
                return NotFound();

            HttpResponseMessage response = this._httpClient.DeleteAsync(_httpClient.BaseAddress + "ServiceBookings/" + id).Result;

            TempData["Message"] = response.IsSuccessStatusCode ? "Booking Deleted" : "Booking could not be deleted";
            return RedirectToAction("MyBookings");
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomAuthorize("Customer")]
        public IActionResult Cancel(int id)
        {
            if (GetMyBooking(id) == null)
                return NotFound();

            var json = new StringContent(JsonConvert.SerializeObject(new { Status = "Cancelled" }), Encoding.UTF8, "application/json");
            HttpResponseMessage response = this._httpClient.PutAsync(_httpClient.BaseAddress + "ServiceBookings/" + id + "/Status", json).Result;

            TempData["Message"] = response.IsSuccessStatusCode ? "Booking Cancelled" : "Booking could not be cancelled";
            return RedirectToAction("MyBookings");
        }

       
        private List<ServiceBookingViewModel> GetMyBookings()
        {
            HttpResponseMessage response = this._httpClient.GetAsync(_httpClient.BaseAddress + "ServiceBookings/ByUser/" + GetUserId()).Result;
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load bookings from API";
                return new List<ServiceBookingViewModel>();
            }

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<ServiceBookingViewModel>>(data);
        }

        private ServiceBookingViewModel? GetMyBooking(int id)
        {
            return GetMyBookings().FirstOrDefault(e => e.BookingId == id);
        }

        private GardeningServiceViewModel? GetService(int id)
        {
            HttpResponseMessage response = this._httpClient.GetAsync(_httpClient.BaseAddress + "GardeningServices/Available").Result;
            if (!response.IsSuccessStatusCode)
                return null;

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<GardeningServiceViewModel>>(data).FirstOrDefault(e => e.GardeningServiceId == id);
        }

        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }

        private StringContent ToJson(ServiceBookingViewModel model)
        {
            return new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        }
    }
}