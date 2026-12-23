using PaymentService.Core.WebAPI.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentService.Core.WebAPI.Models
{
    public class JwtToken
    {
        public string JwtId { get; set; }

        public DateTime IssuedAt { get; set; }

        public string Issuer { get; set; }

        public DateTime ExpirationTime { get; set; }

        public string OrgUnitId { get; set; }

        //public JwtToken()
        //{
        //    JwtId = Guid.NewGuid().ToString();
        //    //IssuedAt = DateTime.UtcNow;
        //    Issuer = "https://idp.example.com/";
        //    //ExpirationTime = DateTime.UtcNow.AddHours(1);
        //    OrgUnitId = "1508184845";
        //}
    }
}
