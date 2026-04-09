using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineComputerPartShop.Services;

namespace OnlineComputerPartShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartApiController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartApiController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("count")]
        [Authorize]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            var count = await _cartService.GetCartItemCountAsync(userId);
            return Ok(count);
        }

        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddToCart([FromForm] int productId, [FromForm] int quantity = 1)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            await _cartService.AddToCartAsync(userId, productId, quantity);
            var count = await _cartService.GetCartItemCountAsync(userId);

            return Ok(new { success = true, cartCount = count });
        }

        [HttpPost("update")]
        [Authorize]
        public async Task<IActionResult> UpdateCart([FromForm] int productId, [FromForm] int quantity)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            await _cartService.UpdateCartItemAsync(userId, productId, quantity);
            return Ok(new { success = true });
        }

        [HttpPost("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveFromCart([FromForm] int productId)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            await _cartService.RemoveFromCartAsync(userId, productId);
            var count = await _cartService.GetCartItemCountAsync(userId);

            return Ok(new { success = true, cartCount = count });
        }
    }
}