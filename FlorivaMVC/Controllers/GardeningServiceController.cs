using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FlorivaMVC.Filters;
using FlorivaMVC.Models;

namespace FlorivaMVC.Controllers
{
    public class GardeningServiceController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5054/api/");

        private readonly HttpClient _httpClient;

        public GardeningServiceController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = baseAddress;
        }

       
        [CustomAuthorize("Customer")]
        public IActionResult Index()
        {
            return View(GetServices("Available"));
        }

        [CustomAuthorize("Customer")]
        public IActionResult Details(int id)
        {
            var service = GetServices("Available").FirstOrDefault(e => e.GardeningServiceId == id);
            if (service == null)
                return NotFound();

            return View(service);
        }

       
        private List<GardeningServiceViewModel> GetServices(string path)
        {
            HttpResponseMessage response = this._httpClient.GetAsync(_httpClient.BaseAddress + "GardeningServices/" + path).Result;
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load services from API";
                return new List<GardeningServiceViewModel>();
            }

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<GardeningServiceViewModel>>(data);
        }
    }
}