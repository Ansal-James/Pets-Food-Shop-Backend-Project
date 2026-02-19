using Microsoft.EntityFrameworkCore;
using PFS.Application.DTOs.Cart;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Infrastructure.Data;

namespace PFS.Infrastructure.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartResponseDto> GetCartAsync(Guid userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return new CartResponseDto
                {
                    CartId = Guid.Empty,
                    Items = new List<CartItemResponseDto>()
                };
            }

            var items = cart.CartItems
                .Where(ci => ci.Product.IsActive)
                .Select(ci => new CartItemResponseDto
                {
                    CartItemId = ci.Id,
                    ProductId = ci.Product.Id,
                    ProductName = ci.Product.Name,
                    ProductImageUrl = ci.Product.ImageUrl,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity
                })
                .ToList();

            return new CartResponseDto
            {
                CartId = cart.Id,
                Items = items
            };
        }

        public async Task AddToCartAsync(Guid userId, AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
                throw new BadRequestException(FailureApiMessages.InvalidQuantity);

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p =>
                    p.Id == dto.ProductId &&
                    p.IsActive &&
                    p.Category.IsActive);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductUnavailable);

            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cart.Id &&
                    ci.ProductId == dto.ProductId);

            if (cartItem != null)
            {
                cartItem.Quantity += dto.Quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _context.SaveChangesAsync();
        }


        public async Task UpdateCartItemAsync(Guid userId, Guid cartItemId, UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
                throw new BadRequestException(FailureApiMessages.InvalidQuantity);

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                throw new NotFoundException(FailureApiMessages.CartNotFound);

            var item = cart.CartItems
                .FirstOrDefault(ci => ci.Id == cartItemId);

            if (item == null)
                throw new NotFoundException(FailureApiMessages.ItemNotFound);

            item.Quantity = dto.Quantity;
            await _context.SaveChangesAsync();
        }

        public async Task RemoveCartItemAsync(Guid userId, Guid cartItemId)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.Id == cartItemId &&
                    _context.Carts.Any(c => c.Id == ci.CartId && c.UserId == userId));

            if (cartItem == null)
                throw new NotFoundException(FailureApiMessages.ItemNotFound);

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(Guid userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return;

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();
        }
    }
}
