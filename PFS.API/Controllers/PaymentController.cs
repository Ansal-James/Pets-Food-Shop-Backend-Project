using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Cmp;
using PFS.API.Helpers;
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

        [HttpPost("demo-success/{orderId:guid}")]
        public async Task<IActionResult> DemoPayment(Guid orderId)
        {
            var userId = ClaimsHelper.GetUserId(User);

            await _paymentService.DemoPaymentSuccessAsync(userId, orderId);

            return Ok(ApiResponse<string>.SuccessResponse(SuccessApiMessages.PamentSuccessfull));
        }
    }
}
