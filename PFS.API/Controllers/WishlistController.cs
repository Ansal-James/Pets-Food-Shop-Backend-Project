using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PFS.API.Helpers;
using PFS.Application.DTOs.Wishlist;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // TOGGLE WISHLIST (ADD / REMOVE)
        [HttpPost("{productId:guid}")]
        public async Task<IActionResult> ToggleWishlist(Guid productId)
        {
            var userId = ClaimsHelper.GetUserId(User);

            var added = await _wishlistService.ToggleWishlistAsync(userId, productId);

            var message = added
                ? SuccessApiMessages.WishlistItemAdded
                : SuccessApiMessages.WishlistItemRemoved;

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    message,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        // VIEW WISHLIST
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _wishlistService.GetWishlistAsync(userId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<WishlistItemResponseDto>>.SuccessResponse(
                    SuccessApiMessages.WishlistFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
