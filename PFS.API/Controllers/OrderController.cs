using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.API.Helpers;
using PFS.Application.DTOs.Order;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // CREATE ORDER
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderService.CreateOrderAsync(userId, dto);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<OrderResponseDto>.SuccessResponse(
                    SuccessApiMessages.OrderPlaced,
                    result,
                    StatusCodes.Status201Created
                )
            );
        }

        // GET USER ORDERS
        [HttpGet]
        public async Task<IActionResult> GetUserOrders()
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderService.GetUserOrdersAsync(userId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<OrderResponseDto>>.SuccessResponse(
                    SuccessApiMessages.OrdersFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        // GET USER ORDER BY ID
        [HttpGet("{orderId:guid}")]
        public async Task<IActionResult> GetUserOrderById(Guid orderId)
        {
            var userId = ClaimsHelper.GetUserId(User);
            var result = await _orderService.GetUserOrderByIdAsync(userId, orderId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<OrderResponseDto>.SuccessResponse(
                    SuccessApiMessages.OrderDetails,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        // ADMIN: GET ALL ORDERS
        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _orderService.GetAllOrdersAsync();

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<OrderResponseDto>>.SuccessResponse(
                    SuccessApiMessages.OrdersFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}