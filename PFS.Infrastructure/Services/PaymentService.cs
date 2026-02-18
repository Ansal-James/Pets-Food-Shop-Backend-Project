using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PFS.Application.DTOs.Payment;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Domain.Entites;
using PFS.Domain.Enums;
using PFS.Infrastructure.Data;
using RazorpayClient = Razorpay.Api.RazorpayClient;
using RazorpayOrder = Razorpay.Api.Order;
using System.Security.Cryptography;
using System.Text;

namespace PFS.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly ICartService _cartService;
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
                throw new NotFoundException("Order not found");

            if (order.Status == OrderStatus.Confirmed)
                throw new BadRequestException("Order already confirmed");

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == order.Id);

            if (payment == null)
            {
                payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    RazorpayOrderId = "DEMO_ORDER",
                    RazorpayPaymentId = "DEMO_PAYMENT",
                    Status = PaymentStatus.Success,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Payments.Add(payment);
            }
            else
            {
                payment.Status = PaymentStatus.Success;
                payment.RazorpayPaymentId = "DEMO_PAYMENT";
            }

            order.Status = OrderStatus.Confirmed;

            await _cartService.ClearCartAsync(order.UserId);
            await _context.SaveChangesAsync();
        }

    }
}
