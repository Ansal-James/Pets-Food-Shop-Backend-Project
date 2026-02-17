using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Cmp;
using PFS.Application.DTOs.Payment;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;
using System.Security.Claims;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePaymentOrder(
            [FromBody] CreatePaymentDto dto)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var response = await _paymentService
                .CreatePaymentOrderAsync(userId, dto);

            return Ok
                (ApiResponse<RazorpayOrderResponseDto>.SuccessResponse(SuccessApiMessages.PaymentOrderCreated,response));
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment(
            [FromBody] RazorpayVerifyDto dto)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _paymentService.VerifyPaymentAsync(userId, dto);

            return Ok(ApiResponse<string>.SuccessResponse(SuccessApiMessages.PaymentVerified));
        }
    }
}
