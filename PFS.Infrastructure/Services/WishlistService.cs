using Microsoft.EntityFrameworkCore;
using PFS.Application.DTOs.Wishlist;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Infrastructure.Data;

namespace PFS.Infrastructure.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly AppDbContext _context;

        public WishlistService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ToggleWishlistAsync(Guid userId, Guid productId)
        {
            // 1. Check product + category availability
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p =>
                    p.Id == productId &&
                    p.IsActive &&
                    p.Category.IsActive);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductUnavailable);

            // 2. Get or create wishlist
            var wishlist = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Wishlists.Add(wishlist);
                await _context.SaveChangesAsync();
            }

            // 3. Check existing item (in-memory, no extra query)
            var wishlistItem = wishlist.WishlistItems
                .FirstOrDefault(wi => wi.ProductId == productId);

            // 4. TOGGLE
            if (wishlistItem != null)
            {
                _context.WishlistItems.Remove(wishlistItem);
                await _context.SaveChangesAsync();
                return false; // removed
            }

            wishlist.WishlistItems.Add(new WishlistItem
            {
                Id = Guid.NewGuid(),
                ProductId = productId
            });

            await _context.SaveChangesAsync();
            return true; // added
        }


        public async Task<List<WishlistItemResponseDto>> GetWishlistAsync(Guid userId)
        {
            var wishlist = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
                return new List<WishlistItemResponseDto>();

            return wishlist.WishlistItems
                .Where(wi => wi.Product.IsActive)
                .Select(wi => new WishlistItemResponseDto
                {
                    WishlistItemId = wi.Id,
                    ProductId = wi.Product.Id,
                    ProductName = wi.Product.Name,
                    ProductImageUrl = wi.Product.ImageUrl,
                    Price = wi.Product.Price
                })
                .ToList();
        }
    }
}
