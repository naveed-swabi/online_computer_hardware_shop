namespace OnlineComputerPartShop.Models
{
    public class CartViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal SubTotal => CartItems.Sum(x => x.Total);
        public decimal ShippingFee { get; set; } = 5.99m;
        public decimal Total => SubTotal + ShippingFee;
        public int ItemCount => CartItems.Sum(x => x.Quantity);
    }
}