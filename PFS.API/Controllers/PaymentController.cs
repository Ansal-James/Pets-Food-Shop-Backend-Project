using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.API.Helpers;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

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

        // DEMO PAYMENT SUCCESS (No real gateway)
        [HttpPost("demo-success/{orderId:guid}")]
        public async Task<IActionResult> DemoPayment(Guid orderId)
        {
            var userId = ClaimsHelper.GetUserId(User);

            await _paymentService.DemoPaymentSuccessAsync(userId, orderId);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.PaymentOrderCreated,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
