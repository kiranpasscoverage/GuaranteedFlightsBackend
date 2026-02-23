using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Payement
{
    public class RefundRequest
    {
        public string PaymentIntentId { get; set; }
        public long? Amount { get; set; }

    }
}
