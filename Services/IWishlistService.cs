using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public interface IWishlistService
    {
        Task<int> GetWishlistCountAsync(string userId);
        Task AddToWishlistAsync(string userId, int productId);
        Task RemoveFromWishlistAsync(string userId, int productId);
        Task<bool> IsInWishlistAsync(string userId, int productId);
        Task<List<WishlistItemViewModel>> GetWishlistAsync(string userId);
    }
}