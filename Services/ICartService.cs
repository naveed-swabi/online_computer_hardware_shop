using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public interface ICartService
    {
        Task<int> GetCartItemCountAsync(string userId);
        Task<CartViewModel> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, int productId, int quantity = 1);
        Task UpdateCartItemAsync(string userId, int productId, int quantity);
        Task RemoveFromCartAsync(string userId, int productId);
        Task ClearCartAsync(string userId);
    }
}