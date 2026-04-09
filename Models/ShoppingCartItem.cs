using System.ComponentModel.DataAnnotations;

namespace OnlineComputerPartShop.Models
{
    public class ShoppingCartItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}