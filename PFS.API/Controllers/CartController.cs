using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.API.Helpers;
using PFS.Application.DTOs.Cart;
using PFS.Application.Interface;
using PFS.Application.Responses;
using PFS.Application.Resources;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // POST: api/cart
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            await _cartService.AddToCartAsync(userId, dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.AddedToCart,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        // PUT: api/cart/{cartItemId}
        [HttpPut("{cartItemId:guid}")]
        public async Task<IActionResult> UpdateCartItem(
            Guid cartItemId,
            [FromBody] UpdateCartItemDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            await _cartService.UpdateCartItemAsync(userId, cartItemId, dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.CartUpdated,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        // DELETE: api/cart/{cartItemId}
        [HttpDelete("{cartItemId:guid}")]
        public async Task<IActionResult> RemoveCartItem(Guid cartItemId)
        {
            var userId = ClaimsHelper.GetUserId(User);
            await _cartService.RemoveCartItemAsync(userId, cartItemId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.CartItemRemoved,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        // GET: api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _cartService.GetCartAsync(userId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<CartResponseDto>.SuccessResponse(
                    SuccessApiMessages.CartFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
