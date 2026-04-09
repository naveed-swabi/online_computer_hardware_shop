using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Areas.Admin.Pages.Categories
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category Category { get; set; } = new Category();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (Category == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var id = int.Parse(Request.Form["Category.Id"]);

            // Set it to Category.Id if it's not already set
            if (Category.Id == 0)
            {
                Category.Id = id;
            }

            var receivedName = Request.Form["Category.Name"]; // Check what's being sent
            var receivedDesc = Request.Form["Category.Description"];

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                Category = await _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefaultAsync(c => c.Id == Category.Id);
                return Page();
            }

            // Get the category from database
            var categoryToUpdate = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == Category.Id);

            if (categoryToUpdate == null)
            {
                return NotFound();
            }

            // Check for existing category with the NEW name (excluding current category)
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == Category.Name && c.Id != Category.Id);

            if (existingCategory != null)
            {
                ModelState.AddModelError("Category.Name", "A category with this name already exists");

                // Reload products for display
                Category = await _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefaultAsync(c => c.Id == Category.Id);
                return Page();
            }

            // Update fields with the NEW values from Category (which are bound from form)
            categoryToUpdate.Name = Category.Name;
            categoryToUpdate.Description = Category.Description;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category '{categoryToUpdate.Name}' updated successfully!";
            return RedirectToPage("Index");
        }
    }
}