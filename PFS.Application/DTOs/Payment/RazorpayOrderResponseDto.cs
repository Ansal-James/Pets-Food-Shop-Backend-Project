using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFS.Application.DTOs.Payment
{
    public class RazorpayOrderResponseDto
    {
        public string RazorpayOrderId { get; set; } = null!;
        public string Key { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
    }
}
