using Microsoft.Extensions.Configuration;
using PFS.Application.DTOs.Payment;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Domain.Enums;
using PFS.Infrastructure.Data;
using RazorpayOrder = Razorpay.Api.Order;
using RazorpayClient = Razorpay.Api.RazorpayClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PFS.Domain.Entites;
using PFS.Domain.Enums;

namespace PFS.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ICartService _cartService;

        public PaymentService(AppDbContext context, IConfiguration configuration, ICartService cartService)
        {
            _context = context;
            _configuration = configuration;
            _cartService = cartService;
        }

        public async Task<RazorpayOrderResponseDto> CreatePaymentOrderAsync(
            Guid userId,
            CreatePaymentDto dto)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.UserId == userId);

            if (order == null)
                throw new NotFoundException("Order not found");

            if (order.Status != OrderStatus.Pending)
                throw new BadRequestException("Payment already initiated or completed");

            var key = _configuration["Razorpay:Key"];
            var secret = _configuration["Razorpay:Secret"];

            var client = new RazorpayClient(key, secret);

            var options = new Dictionary<string, object>
            {
                { "amount", (int)(order.TotalAmount * 100) }, // INR paise
                { "currency", "INR" },
                { "receipt", order.Id.ToString() }
            };

            RazorpayOrder razorpayOrder = client.Order.Create(options);

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                RazorpayOrderId = razorpayOrder["id"].ToString(),
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return new RazorpayOrderResponseDto
            {
                RazorpayOrderId = payment.RazorpayOrderId,
                Key = key!,
                Amount = order.TotalAmount,
                Currency = "INR"
            };
        }

        public async Task VerifyPaymentAsync(Guid userId, RazorpayVerifyDto dto)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.UserId == userId);

            if (order == null)
                throw new NotFoundException("Order not found");

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == order.Id);

            if (payment == null)
                throw new NotFoundException("Payment record not found");

            var secret = _configuration["Razorpay:Secret"]!;

            var payload = $"{dto.RazorpayOrderId}|{dto.RazorpayPaymentId}";
            var generatedSignature = GenerateSignature(payload, secret);

            if (generatedSignature != dto.RazorpaySignature)
            {
                payment.Status = PaymentStatus.Failed;
                await _context.SaveChangesAsync();
                throw new BadRequestException("Invalid payment signature");
            }

            payment.RazorpayPaymentId = dto.RazorpayPaymentId;
            payment.Status = PaymentStatus.Success;

            order.Status = OrderStatus.Confirmed;

            await _cartService.ClearCartAsync(order.UserId);

            await _context.SaveChangesAsync();
        }

        private static string GenerateSignature(string payload, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLower();
        }
    }
}