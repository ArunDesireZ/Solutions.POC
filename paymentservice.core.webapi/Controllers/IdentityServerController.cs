//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using JsonWebToken;
//using JsonWebToken.Internal;
//using PaymentService.Core.WebAPI.Helpers;
//using PaymentService.Core.WebAPI.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;

//namespace PaymentService.Core.WebAPI.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class IdentityServerController : ControllerBase
//    {
//        private readonly ILogger<IdentityServerController> _logger;

//        private readonly IConfiguration _configuration;

//        public SymmetricJwk SigningKey { get; }

//        public SymmetricJwk EncryptionKey { get; }

//        public IDictionary<string, JObject> Payloads { get; set; }

//        public IDictionary<string, JwtDescriptor> Descriptors { get; set; }
//        public IdentityServerController(ILogger<IdentityServerController> logger, IConfiguration configuration)
//        {
//            _logger = logger;
//            _configuration = configuration;

//            var signingKey = CreateSigningKey(configuration);
//            var encryptionKey = CreateEncryptionKey();
//            SigningKey = signingKey;
//            EncryptionKey = encryptionKey;
//        }

//        [HttpPost]
//        [Route("validateToken")]
//        public bool validateToken([FromBody] VerifyJwtToken model) //
//        {

//            return true;
//        }

//        private static SymmetricJwk CreateSigningKey(IConfiguration configuration)
//        {
//            return SymmetricJwk.FromBase64Url(configuration.GetSection("SigningKey").Value);
//            //return SymmetricJwk.GenerateKey(128, SignatureAlgorithm.HmacSha256);
//        }

//        private static SymmetricJwk CreateEncryptionKey()
//        {
//            return SymmetricJwk.GenerateKey(128, KeyManagementAlgorithm.Aes128KW);
//        }
//    }
//}
