using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using FlorivaMVC.Filters;
using FlorivaMVC.Models;

namespace FlorivaMVC.Controllers
{
    [CustomAuthorize]
    public class ProfileController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5054/api/");

        private readonly HttpClient _httpClient;

        public ProfileController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = baseAddress;
        }

        public IActionResult Index()
        {
            var profile = GetProfile();
            if (profile == null)
                return NotFound();

            return View(profile);
        }

        public IActionResult Edit()
        {
            var profile = GetProfile();
            if (profile == null)
                return NotFound();

            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

           
            model.UserId = GetUserId();
            var json = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            HttpResponseMessage response = this._httpClient.PutAsync(_httpClient.BaseAddress + "Users/" + model.UserId + "/Profile", json).Result;

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Profile could not be updated.");
                return View(model);
            }

         
            HttpContext.Session.SetString("UN", model.FullName);

            TempData["Message"] = "Profile Updated";
            return RedirectToAction("Index");
        }

        private ProfileViewModel? GetProfile()
        {
            HttpResponseMessage response = this._httpClient.GetAsync(_httpClient.BaseAddress + "Users/" + GetUserId()).Result;
            if (!response.IsSuccessStatusCode)
                return null;

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<ProfileViewModel>(data);
        }

        
        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }
    }
}