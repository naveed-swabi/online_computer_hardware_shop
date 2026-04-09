using System.ComponentModel.DataAnnotations;

namespace OnlineComputerPartShop.Models
{
    public class ProductReview
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Review must be between 3 and 500 characters")]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public Product Product { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}