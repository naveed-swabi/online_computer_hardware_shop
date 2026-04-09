using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineComputerPartShop.Services;
using System.Security.Claims;

namespace OnlineComputerPartShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistApiController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistApiController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                await _wishlistService.AddToWishlistAsync(userId, request.ProductId);
                var wishlistCount = await _wishlistService.GetWishlistCountAsync(userId);

                return Ok(new { success = true, wishlistCount = wishlistCount });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveFromWishlist([FromBody] RemoveFromWishlistRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                await _wishlistService.RemoveFromWishlistAsync(userId, request.ProductId);
                var wishlistCount = await _wishlistService.GetWishlistCountAsync(userId);

                return Ok(new { success = true, wishlistCount = wishlistCount });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("count")]
        [Authorize]
        public async Task<IActionResult> GetWishlistCount()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                var count = await _wishlistService.GetWishlistCountAsync(userId);
                return Ok(new { success = true, count = count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("check/{productId}")]
        [Authorize]
        public async Task<IActionResult> CheckInWishlist(int productId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }

                var isInWishlist = await _wishlistService.IsInWishlistAsync(userId, productId);
                return Ok(new { success = true, isInWishlist = isInWishlist });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    public class AddToWishlistRequest
    {
        public int ProductId { get; set; }
    }

    public class RemoveFromWishlistRequest
    {
        public int ProductId { get; set; }
    }
}