using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PaymentService.Core.WebAPI.Models
{
    public class ResponsePaymentService
    {
        public bool success { get; set; }
        public string error_code { get; set; }
        public string message { get; set; }
        public Data data { get; set; }

    }
}
