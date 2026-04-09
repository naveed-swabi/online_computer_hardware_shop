using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category Category { get; set; } = new Category();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Check if category already exists
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == Category.Name);

            if (existingCategory != null)
            {
                ModelState.AddModelError("Category.Name", "A category with this name already exists");
                return Page();
            }

            Category.CreatedAt = DateTime.UtcNow;
            _context.Categories.Add(Category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category '{Category.Name}' created successfully!";
            return RedirectToPage("Index");
        }
    }
}