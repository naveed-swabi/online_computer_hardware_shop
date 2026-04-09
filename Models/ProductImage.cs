using System.ComponentModel.DataAnnotations;

namespace OnlineComputerPartShop.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ImageFileName { get; set; } = string.Empty;

        public bool IsMainImage { get; set; }

        public int DisplayOrder { get; set; }

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}