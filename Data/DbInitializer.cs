using Microsoft.AspNetCore.Identity;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin user
            string adminEmail = "admin@computerpartshop.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    Address = "Admin Address",
                    CreatedAt = DateTime.UtcNow,
                    LastActive = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample categories
            if (!context.Categories.Any())
            {
                var categories = new Category[]
                {
                    new Category { Name = "Processors", Description = "CPUs from Intel and AMD", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Graphics Cards", Description = "GPUs from NVIDIA and AMD", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Motherboards", Description = "Motherboards for all sockets", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Memory RAM", Description = "DDR4 and DDR5 RAM modules", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Storage", Description = "SSDs and HDDs", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Power Supplies", Description = "PSUs for your build", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Computer Cases", Description = "Towers and cases", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "Cooling", Description = "Fans and liquid cooling", CreatedAt = DateTime.UtcNow }
                };

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }
        }
    }
}