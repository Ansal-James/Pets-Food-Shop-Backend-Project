using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFS.Application.DTOs.Payment
{
    public class CreatePaymentDto
    {
        public Guid OrderId { get; set; }
    }
}
