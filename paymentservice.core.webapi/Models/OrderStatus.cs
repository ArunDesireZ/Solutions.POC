using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentService.Core.WebAPI.Models
{
    public class OrderStatus
    {
        public string orderCode { get; set; }

        public string referenceId { get; set; }
        public string returnURL { get; set; }
        
    }
}
