using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;
using OnlineComputerPartShop.Services;

namespace OnlineComputerPartShop.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductService _productService;

        public DetailsModel(ApplicationDbContext context, IProductService productService)
        {
            _context = context;
            _productService = productService;
        }

        public Product Product { get; set; } = new Product();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _productService.GetProductDetailsAsync(id);

            if (Product == null)
            {
                return NotFound();
            }

            Product.AverageRating = await _productService.GetAverageRatingAsync(id);
            Product.ReviewCount = Product.Reviews?.Count ?? 0;

            return Page();
        }

        [Authorize]
        public async Task<IActionResult> OnPostAddReviewAsync(int productId, int rating, string comment)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            await _productService.AddReviewAsync(productId, userId, rating, comment);
            TempData["SuccessMessage"] = "Review added successfully!";

            return RedirectToPage(new { id = productId });
        }
    }
}