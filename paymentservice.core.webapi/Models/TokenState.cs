using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentService.Core.WebAPI.Models
{
    public class TokenState
    {
        public TokenState(string jwt, string tokenValidationStatus, bool isValidated)
        {
            Jwt = jwt;
            TokenValidationStatus = tokenValidationStatus;
            IsValidated = isValidated;
        }

        public string Jwt { get; }

        public string TokenValidationStatus { get; }

        public bool IsValidated { get; }
    }
}
