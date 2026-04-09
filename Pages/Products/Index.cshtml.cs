using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineComputerPartShop.Models;
using OnlineComputerPartShop.Services;

namespace OnlineComputerPartShop.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        [BindProperty(SupportsGet = true)]
        public StoreSearchModel SearchModel { get; set; } = new StoreSearchModel();

        public List<Product> Products { get; set; } = new List<Product>();
        public List<string> Categories { get; set; } = new List<string>();
        public List<string> Brands { get; set; } = new List<string>();
        public int TotalPages { get; set; }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            // Get filter options
            Categories = await _productService.GetAllCategoriesAsync();
            Brands = await _productService.GetAllBrandsAsync();

            // Get products with filters
            Products = await _productService.SearchProductsAsync(SearchModel);

            // Calculate total pages (simplified - you'd want to get total count from service)
            TotalPages = 10; // Placeholder

            // Calculate average ratings for products
            foreach (var product in Products)
            {
                product.AverageRating = await _productService.GetAverageRatingAsync(product.Id);
            }
        }

        public string GetPageUrl(int pageNumber)
        {
            var url = $"/Products?pageNumber={pageNumber}";
            if (!string.IsNullOrEmpty(SearchModel.SearchTerm))
                url += $"&searchTerm={SearchModel.SearchTerm}";
            if (!string.IsNullOrEmpty(SearchModel.Category))
                url += $"&category={SearchModel.Category}";
            if (!string.IsNullOrEmpty(SearchModel.Brand))
                url += $"&brand={SearchModel.Brand}";
            if (!string.IsNullOrEmpty(SearchModel.SortBy))
                url += $"&sortBy={SearchModel.SortBy}";
            if (SearchModel.MinPrice.HasValue)
                url += $"&minPrice={SearchModel.MinPrice}";
            if (SearchModel.MaxPrice.HasValue)
                url += $"&maxPrice={SearchModel.MaxPrice}";
            return url;
        }
    }
}