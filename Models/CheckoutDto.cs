using System.ComponentModel.DataAnnotations;

namespace OnlineComputerPartShop.Models
{
    public class CheckoutDto
    {
        [Required(ErrorMessage = "Delivery address is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 200 characters")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a payment method")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = string.Empty;

        // For payment processing
        public string? StripeToken { get; set; }
        public string? PayPalOrderId { get; set; }
    }
}