using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Areas.Admin.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public ProductDto Product { get; set; } = new ProductDto();

        [BindProperty]
        public IFormFile? MainImage { get; set; }

        [BindProperty]
        public List<IFormFile>? AdditionalImages { get; set; }

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public string ExistingMainImage { get; set; } = string.Empty;
        public List<string> ExistingImages { get; set; } = new List<string>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Load categories
            Categories = await _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Name,
                    Text = c.Name
                })
                .ToListAsync();

            // Populate DTO
            Product.Id = product.Id;
            Product.Name = product.Name;
            Product.Brand = product.Brand;
            Product.Category = product.Category;
            Product.Price = product.Price;
            Product.Description = product.Description;
            Product.CategoryList = Categories;

            ExistingMainImage = product.MainImageFileName;
            ExistingImages = product.ProductImages.Select(pi => pi.ImageFileName).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == Product.Id);

            if (product == null)
            {
                return NotFound();
            }

            // Update main image if new one uploaded
            if (MainImage != null)
            {
                // Delete old main image
                if (!string.IsNullOrEmpty(product.MainImageFileName) && product.MainImageFileName != "no-image.png")
                {
                    var oldImagePath = Path.Combine(_environment.WebRootPath, "products", product.MainImageFileName);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save new main image
                string newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(MainImage.FileName);
                var imagePath = Path.Combine(_environment.WebRootPath, "products", newFileName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await MainImage.CopyToAsync(stream);
                }

                product.MainImageFileName = newFileName;
            }

            // Find category ID if exists
            int? categoryId = null;
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == Product.Category);

            if (category != null)
            {
                categoryId = category.Id;
            }

            // Update product properties
            product.Name = Product.Name;
            product.Brand = Product.Brand;
            product.Category = Product.Category;
            product.Price = Product.Price;
            product.Description = Product.Description;
            product.CategoryId = categoryId;

            // Save additional images
            if (AdditionalImages != null && AdditionalImages.Any())
            {
                foreach (var image in AdditionalImages)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(image.FileName);
                    var imagePath = Path.Combine(_environment.WebRootPath, "products", fileName);

                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    var productImage = new ProductImage
                    {
                        ProductId = product.Id,
                        ImageFileName = fileName,
                        IsMainImage = false,
                        DisplayOrder = product.ProductImages.Count
                    };

                    _context.ProductImages.Add(productImage);
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product updated successfully!";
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

            Product.CategoryList = Categories;
        }
    }
}