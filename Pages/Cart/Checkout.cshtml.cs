using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineComputerPartShop.Models;
using OnlineComputerPartShop.Services;

namespace OnlineComputerPartShop.Pages.Cart
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;

        public CheckoutModel(ICartService cartService, IOrderService orderService)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        [BindProperty]
        public CheckoutDto Input { get; set; } = new CheckoutDto();

        public CartViewModel Cart { get; set; } = new CartViewModel();

        public async Task OnGetAsync()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                Cart = await _cartService.GetCartAsync(userId);

                // Pre-fill address from user profile
                // You would get this from user manager
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            Cart = await _cartService.GetCartAsync(userId);

            if (!Cart.CartItems.Any())
            {
                return RedirectToPage("/Cart/Index");
            }

            // Create order
            var order = await _orderService.CreateOrderAsync(userId, Input, Cart);

            // Process payment ONLY for online payments
            if (Input.PaymentMethod == "CreditCard" || Input.PaymentMethod == "PayPal")
            {
                await _orderService.ProcessPaymentAsync(order.Id, Input.PaymentMethod, Input.StripeToken ?? Input.PayPalOrderId ?? "");
            }
            // For Cash on Delivery, do NOT process payment - keep status as "Pending"
            // PaymentStatus already defaults to "Pending" in CreateOrderAsync

            // Clear cart
            await _cartService.ClearCartAsync(userId);

            TempData["SuccessMessage"] = "Order placed successfully!";
            return RedirectToPage("/Orders/Details", new { id = order.Id });
        }
    }
}