using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetFeaturedProductsAsync(int count = 8);  // Fixed: added parentheses
        Task<List<Product>> SearchProductsAsync(StoreSearchModel searchModel);
        Task<Product?> GetProductDetailsAsync(int id);
        Task<bool> AddReviewAsync(int productId, string userId, int rating, string comment);
        Task<double> GetAverageRatingAsync(int productId);
        Task<List<string>> GetAllCategoriesAsync();
        Task<List<string>> GetAllBrandsAsync();
    }
}