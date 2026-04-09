using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(int count = 8)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> SearchProductsAsync(StoreSearchModel searchModel)
        {
            var query = _context.Products
                .Include(p => p.ProductImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                query = query.Where(p =>
                    p.Name.Contains(searchModel.SearchTerm) ||
                    p.Description.Contains(searchModel.SearchTerm) ||
                    p.Brand.Contains(searchModel.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(searchModel.Brand))
            {
                query = query.Where(p => p.Brand == searchModel.Brand);
            }

            if (!string.IsNullOrWhiteSpace(searchModel.Category))
            {
                query = query.Where(p => p.Category == searchModel.Category);
            }

            if (searchModel.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= searchModel.MinPrice.Value);
            }

            if (searchModel.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= searchModel.MaxPrice.Value);
            }

            // Apply sorting
            query = searchModel.SortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            // Apply pagination
            query = query
                .Skip((searchModel.PageNumber - 1) * searchModel.PageSize)
                .Take(searchModel.PageSize);

            return await query.ToListAsync();
        }

        public async Task<Product?> GetProductDetailsAsync(int id)
        {
            return await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> AddReviewAsync(int productId, string userId, int rating, string comment)
        {
            var review = new ProductReview
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.ProductReviews.Add(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<double> GetAverageRatingAsync(int productId)
        {
            var reviews = await _context.ProductReviews
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            return reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        }

        public async Task<List<string>> GetAllCategoriesAsync()
        {
            return await _context.Products
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<List<string>> GetAllBrandsAsync()
        {
            return await _context.Products
                .Select(p => p.Brand)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();
        }
    }
}