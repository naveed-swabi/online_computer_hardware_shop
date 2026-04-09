using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Areas.Admin.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public ProductDto Product { get; set; } = new ProductDto();

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        public async Task OnGetAsync()
        {
            await LoadCategoriesAsync();
            var count = Categories.Count;
            Console.WriteLine($"Number of categories: {count}");

            foreach (var cat in Categories)
            {
                Console.WriteLine($"Category: {cat.Text}");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove validation for navigation properties
            var categoryValue = Request.Form["Product.Category"];
            Console.WriteLine($"Category selected: {categoryValue}");

            // Remove validation for navigation properties
            ModelState.Remove("Product.CategoryList");
            ModelState.Remove("Product.ExistingImages");


            // Log validation errors
            if (!ModelState.IsValid)
            {
                // Log validation errors
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation error: {error.ErrorMessage}");
                }

                await LoadCategoriesAsync();
                return Page();
            }

            // Validate main image
            if (Product.MainImage == null)
            {
                ModelState.AddModelError("Product.MainImage", "Main product image is required");
                await LoadCategoriesAsync();
                return Page();
            }

            // Generate unique filename for main image
            string mainImageFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                                      Path.GetExtension(Product.MainImage.FileName);

            // Ensure products directory exists
            string productsPath = Path.Combine(_environment.WebRootPath, "products");
            if (!Directory.Exists(productsPath))
            {
                Directory.CreateDirectory(productsPath);
            }

            // Save main image
            var mainImagePath = Path.Combine(productsPath, mainImageFileName);
            using (var stream = new FileStream(mainImagePath, FileMode.Create))
            {
                await Product.MainImage.CopyToAsync(stream);
            }

            // Find category ID if exists
            int? categoryId = null;
            if (!string.IsNullOrEmpty(Product.Category))
            {
                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name == Product.Category);

                if (category != null)
                {
                    categoryId = category.Id;
                }
            }

            // Create product
            var newProduct = new Product
            {
                Name = Product.Name,
                Brand = Product.Brand,
                Category = Product.Category ?? string.Empty,
                Price = Product.Price,
                Description = Product.Description ?? string.Empty,
                MainImageFileName = mainImageFileName,
                CategoryId = categoryId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            // Save additional images
            if (Product.AdditionalImages != null && Product.AdditionalImages.Any())
            {
                foreach (var image in Product.AdditionalImages)
                {
                    if (image != null && image.Length > 0)
                    {
                        var fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                                     Path.GetExtension(image.FileName);
                        var imagePath = Path.Combine(productsPath, fileName);

                        using (var stream = new FileStream(imagePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        var productImage = new ProductImage
                        {
                            ProductId = newProduct.Id,
                            ImageFileName = fileName,
                            IsMainImage = false,
                            DisplayOrder = 0
                        };

                        _context.ProductImages.Add(productImage);
                    }
                }
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Product created successfully!";
            return RedirectToPage("Index");
        }

        private async Task LoadCategoriesAsync()
        {
            Categories = await _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Name,
                    Text = c.Name
                })
                .ToListAsync();
           
        }
    }
}