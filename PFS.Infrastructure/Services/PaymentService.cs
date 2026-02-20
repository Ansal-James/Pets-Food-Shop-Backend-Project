using Microsoft.EntityFrameworkCore;
using PFS.Application.DTOs.Payment;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Domain.Enums;
using PFS.Infrastructure.Data;

namespace PFS.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly ICartService _cartService;

        private const string DemoOrderId = "DEMO_ORDER";
        private const string DemoPaymentId = "DEMO_PAYMENT";

        public PaymentService(AppDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public async Task DemoPaymentSuccessAsync(Guid userId, Guid orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
                throw new NotFoundException(FailureApiMessages.OrderNotFound);

            if (order.Status == OrderStatus.Confirmed)
                throw new BadRequestException(FailureApiMessages.OrderAlreadyConfirmed);

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == order.Id);

            if (payment == null)
            {
                payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    RazorpayOrderId = DemoOrderId,
                    RazorpayPaymentId = DemoPaymentId,
                    Status = PaymentStatus.Success,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Payments.Add(payment);
            }
            else
            {
                payment.Status = PaymentStatus.Success;
                payment.RazorpayPaymentId = DemoPaymentId;
            }

            //  CONFIRM ORDER
            order.Status = OrderStatus.Confirmed;

            //  CLEAR CART ONLY AFTER PAYMENT SUCCESS
            await _cartService.ClearCartAsync(userId);

            await _context.SaveChangesAsync();
        }
    }
}
