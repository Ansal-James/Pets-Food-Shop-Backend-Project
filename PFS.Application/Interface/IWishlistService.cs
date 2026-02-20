using PFS.Application.DTOs.Wishlist;

namespace PFS.Application.Interface
{
    public interface IWishlistService
    {
        Task<bool> ToggleWishlistAsync(Guid userId, Guid productId);
        Task<List<WishlistItemResponseDto>> GetWishlistAsync(Guid userId);
    }
}
