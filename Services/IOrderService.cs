using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(string userId, CheckoutDto checkoutDto, CartViewModel cart);
        Task<Order?> GetOrderAsync(int orderId, string userId);
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<bool> ProcessPaymentAsync(int orderId, string paymentMethod, string paymentDetails);
    }
}