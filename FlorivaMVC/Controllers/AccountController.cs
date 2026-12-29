using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using FlorivaMVC.Models;

namespace FlorivaMVC.Controllers
{
    public class AccountController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5054/api/");

        private readonly HttpClient _httpClient;

        public AccountController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            this._httpClient.BaseAddress = baseAddress;
        }

        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated ?? false)
                return RedirectToAction("Index", "Home");

          
            var rememberUser = Request.Cookies["RememberUser"] ?? "";
            var model = new LoginModel()
            {
                Email = rememberUser,
                RememberMe = rememberUser != ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = AuthenticateUser(model);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                return View(model);
            }

        
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName)
            };
            foreach (var roleName in user.RoleNames)
            {
                claims.Add(new Claim(ClaimTypes.Role, roleName));
            }
            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("MyCookieAuth", principal);

            
            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UN", user.FullName);
            HttpContext.Session.SetString("Role", string.Join(",", user.RoleNames));

           
            if (model.RememberMe)
            {
                Response.Cookies.Append("RememberUser", user.Email, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(14),
                    HttpOnly = true,
                    Secure = Request.IsHttps
                });
            }
            else
            {
                Response.Cookies.Delete("RememberUser");
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated ?? false)
                return RedirectToAction("Index", "Home");

            return View(new RegisterModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            HttpResponseMessage response = this._httpClient.PostAsync(_httpClient.BaseAddress + "Users/Register", ToJson(model)).Result;

            if (!response.IsSuccessStatusCode)
            {
                
                ModelState.AddModelError("", response.Content.ReadAsStringAsync().Result);
                return View(model);
            }

            TempData["Message"] = "Registration complete. Please login";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

      
        private UserModel? AuthenticateUser(LoginModel model)
        {
            HttpResponseMessage response = this._httpClient.PostAsync(_httpClient.BaseAddress + "Users/Login", ToJson(model)).Result;
            if (!response.IsSuccessStatusCode)
                return null;

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<UserModel>(data);
        }

        private StringContent ToJson(object model)
        {
            return new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        }
    }
}