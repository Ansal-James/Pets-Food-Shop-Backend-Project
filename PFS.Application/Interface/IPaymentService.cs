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
        Task DemoPaymentSuccessAsync(Guid userId, Guid orderId);
    }
}
