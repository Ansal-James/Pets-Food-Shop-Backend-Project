using PFS.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFS.Application.Interface
{
    public interface IPaymentService
    {
        Task<RazorpayOrderResponseDto> CreatePaymentOrderAsync(Guid userId,CreatePaymentDto dto);
        Task VerifyPaymentAsync(Guid userId,RazorpayVerifyDto dto);
    }
}
