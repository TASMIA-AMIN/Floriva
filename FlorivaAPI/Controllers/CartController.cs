using FlorivaBusinessLogic.DTO.Cart;
using FlorivaBusinessLogic.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{userId}")]
        public IActionResult GetCart(int userId)
        {
            var data = _cartService.GetCart(userId);

            return Ok(data);
        }

        [HttpPost("{userId}/items")]
        public IActionResult AddToCart(int userId, CartItemCreateDTO dto)
        {
            try
            {
                _cartService.AddToCart(userId, dto);

                return Ok("Product added to cart successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{userId}/items/{cartItemId}")]
        public IActionResult UpdateCartItem(
            int userId, int cartItemId, [FromBody]int quantity)
        {
            try
            {
                _cartService.UpdateCartItem(userId, cartItemId, quantity);

                return Ok("Cart item updated successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{userId}/items/{cartItemId}")]
        public IActionResult RemoveFromCart(int userId, int cartItemId)
        {
            try
            {
                _cartService.RemoveFromCart(userId, cartItemId);

                return Ok("Cart item removed successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
