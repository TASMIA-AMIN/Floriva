using FlorivaBusinessLogic.DTO.Cart;
using FlorivaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FlorivaMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly HttpClient _httpClient;
        Uri baseAddress = new Uri("http://localhost:5293/api/");

        public CartController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
            _httpClient.BaseAddress = baseAddress;
        }

        // Display the customer's cart
        public IActionResult GetCart(int userId)
        {
            CartResponseDTO cart = new CartResponseDTO();

            HttpResponseMessage response =
                this._httpClient.GetAsync(
                    _httpClient.BaseAddress + "Cart/" + userId).Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                cart = JsonConvert.DeserializeObject<CartResponseDTO>(data);

                return View(cart);
            }

            return View(cart);
        }

        // Display the Add to Cart form
        [HttpGet]
        public IActionResult AddToCart()
        {
            return View();
        }

        // Send the selected product and quantity to the API
        [HttpPost]
        public IActionResult AddToCart(int userId, CartItemCreateDTO dto)
        {
            HttpResponseMessage response =
                this._httpClient.PostAsJsonAsync(
                    _httpClient.BaseAddress + "Cart/" + userId + "/items",
                    dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetCart", new { userId = userId });
            }

            return View(dto);
        }

        // Update an existing cart item's quantity
        [HttpPost]
        public IActionResult UpdateCartItem(int userId, int cartItemId, int quantity)
        {
            HttpResponseMessage response =
                this._httpClient.PutAsJsonAsync(
                    _httpClient.BaseAddress + "Cart/" + userId +
                    "/items/" + cartItemId, quantity).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetCart", new { userId = userId });
            }

            return RedirectToAction("GetCart", new { userId = userId });
        }

        // Remove an item from the cart
        [HttpPost]
        public IActionResult RemoveFromCart(int userId, int cartItemId)
        {
            HttpResponseMessage response =
                this._httpClient.DeleteAsync(
                    _httpClient.BaseAddress + "Cart/" + userId +
                    "/items/" + cartItemId).Result;

            return RedirectToAction("GetCart", new { userId = userId });
        }

        
    }
}

