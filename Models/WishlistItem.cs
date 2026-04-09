namespace OnlineComputerPartShop.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual Product Product { get; set; }
    }

    public class WishlistItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public DateTime AddedAt { get; set; }
    }
}