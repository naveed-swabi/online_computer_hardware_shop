using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineComputerPartShop.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly ApplicationDbContext _context;

        public WishlistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetWishlistCountAsync(string userId)
        {
            return await _context.WishlistItems
                .Where(w => w.UserId == userId)
                .CountAsync();
        }

        public async Task AddToWishlistAsync(string userId, int productId)
        {
            var existingItem = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (existingItem == null)
            {
                var wishlistItem = new WishlistItem
                {
                    UserId = userId,
                    ProductId = productId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.WishlistItems.Add(wishlistItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveFromWishlistAsync(string userId, int productId)
        {
            var wishlistItem = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (wishlistItem != null)
            {
                _context.WishlistItems.Remove(wishlistItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsInWishlistAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }

        public async Task<List<WishlistItemViewModel>> GetWishlistAsync(string userId)
        {
            // First get the wishlist items with products
            var wishlistItems = await _context.WishlistItems
                .Include(w => w.Product)
                .ThenInclude(p => p.ProductImages)
                .Where(w => w.UserId == userId)
                .ToListAsync();

            // Then transform in memory to avoid EF Core translation issues
            var viewModels = wishlistItems.Select(w => new WishlistItemViewModel
            {
                ProductId = w.ProductId,
                ProductName = w.Product.Name,
                ProductImage = w.Product.ProductImages != null && w.Product.ProductImages.Any(pi => pi.IsMainImage)
                    ? w.Product.ProductImages.FirstOrDefault(pi => pi.IsMainImage).ImageFileName
                    : w.Product.MainImageFileName,
                Price = w.Product.Price,
                AddedAt = w.CreatedAt
            }).ToList();

            return viewModels;
        }
    }
}