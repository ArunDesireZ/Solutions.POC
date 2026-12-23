using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JsonWebToken;
using JsonWebToken.Internal;
using PaymentService.Core.WebAPI.Helpers;
using PaymentService.Core.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace PaymentService.Core.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1")]
    //[Route("api/[controller]")]
    public class JwtTokenController : ControllerBase
    {
        private readonly ILogger<JwtTokenController> logger;

        private readonly IConfiguration configuration;

        private readonly IHttpContextAccessor httpContextAccessor;

        public SymmetricJwk SigningKey { get; }

        public SymmetricJwk EncryptionKey { get; }

        public IDictionary<string, JObject> Payloads { get; set; }

        public IDictionary<string, JwtDescriptor> Descriptors { get; set; }

        //private readonly string Salt;

        public JwtTokenController(ILogger<JwtTokenController> logger, IConfiguration configuration)
        {
            this.logger = logger;
            this.configuration = configuration;

            var signingKey = CreateSigningKey();
            var encryptionKey = CreateEncryptionKey();
            SigningKey = signingKey;
            EncryptionKey = encryptionKey;

            //this.Salt = "R9MyWaEoyiMYViVWo8Fk4T";//"R9MyWaEoyiMYViVWo8Fk4TUGWiSoaW6U1nOqXri8_XU";

            logger.LogTrace("{ TimeStamp } This is a trace log", DateTime.UtcNow);
            logger.LogDebug("{ TimeStamp } This is a Debug log", DateTime.UtcNow);
            logger.LogInformation("{ TimeStamp } This is a Information log", DateTime.UtcNow);
            logger.LogWarning("{ TimeStamp } This is a Warning log", DateTime.UtcNow);
            logger.LogError("{ TimeStamp } This is a Error log", DateTime.UtcNow);
            logger.LogTrace("{ TimeStamp } This is a trace log", DateTime.UtcNow);
            logger.LogCritical("{ TimeStamp } This is a Critical log", DateTime.UtcNow);
        }

        //[HttpGet]
        //[Route("GetDemoToken")]
        //public string GetDemoToken() //[FromBody]JwtToken model
        //{
        //    var payloads = new Dictionary<string, JObject>
        //    {
        //        {
        //            "0", new JObject
        //            {
        //                { "jti", Guid.NewGuid()},
        //                { "iat", UnixTimeHelper.ToUnixTime(DateTime.UtcNow)}, //DateTime.UtcNow  1508184845
        //                { "iss", "https://idp.example.com/"},
        //                { "exp", UnixTimeHelper.ToUnixTime(DateTime.UtcNow.AddHours(1))}, //DateTime.UtcNow.AddHours(1)  1628184845
        //                { "OrgUnitId",  "1508184845"}
        //            }
        //        }
        //    };
        //    var descriptors = CreateDescriptors(payloads, SigningKey, EncryptionKey);
        //    Descriptors = descriptors;
        //    Payloads = payloads;
        //    IDictionary<string, string> token = CreateTokens(this.Descriptors);

        //    return token.First().Value;
        //}

        [HttpPost]
        [Route("createjwttoken")]
        public ActionResult<string> CreateJwtToken([FromBody] OrderDetails model) //[FromBody]JwtToken model
        {
            string token = string.Empty;

            Request.Headers.TryGetValue("X-Authorization", out var traceValue);
            Response.Headers.Add("X-Authorization", "true");

            try
            {
                //-------------------------------
                var payloads = CreatePayloads(model);//model
                var descriptors = CreateDescriptors(payloads, SigningKey, EncryptionKey);
                Descriptors = descriptors;
                Payloads = payloads;
                IDictionary<string, string> tokenDictionary = CreateTokens(this.Descriptors);

                token = tokenDictionary.First().Value;
                //-------------------------------------------
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "{ Time } " + ex.Message + " " + token + " " + SigningKey, DateTime.UtcNow);
            }

            return token;

            ////JwtToken JwtToken = new JwtToken();

            ////// Creates a symmetric key defined for the 'HS256' algorithm
            ////var key = SymmetricJwk.FromBase64Url(this.Salt);

            //// Creates a JWS descriptor with all its properties
            //var descriptor = new JwsDescriptor()
            //{
            //    IssuedAt = DateTime.UtcNow,
            //    Issuer = "https://idp.example.com/",
            //    ExpirationTime = DateTime.UtcNow.AddHours(1),
            //    //"OrgUnitId" = "SopraSteria Pvt. Ltd.",

            //    SigningKey = key,
            //    Algorithm = SignatureAlgorithm.HmacSha256,
            //    //JwtId = new Guid().ToString(),



            //    Audience = "636C69656E745F6964"
            //    //OrgUnitId: "565607c18b946e058463ds8r"
            //};

            //// Generates the UTF-8 string representation of the JWT
            //var writer = new JwtWriter();
            //var token = writer.WriteTokenString(descriptor);

            ////return token; 


            //---------------------------
            //// Creates a symmetric key for encryption
            //var encryptionKey = SymmetricJwk.FromBase64Url(this.Salt);//"R9MyWaEoyiMYViVWo8Fk4T"

            //JwtToken jwtload = new JwtToken
            //{
            //    JwtId = Guid.NewGuid().ToString(),
            //    IssuedAt = DateTime.UtcNow,
            //    Issuer = "https://idp.example.com/",
            //    ExpirationTime = DateTime.UtcNow.AddHours(1),
            //    OrgUnitId = "565607c18b946e058463ds8r",
            //    Audience = "636C69656E745F6964"
            //};


            //// Creates a JWE descriptor with all its properties
            //var payload = JsonConvert.SerializeObject(jwtload);
            //var descriptor = new PlaintextJweDescriptor(payload)
            //{
            //    EncryptionKey = encryptionKey,
            //    EncryptionAlgorithm = EncryptionAlgorithm.Aes128CbcHmacSha256,
            //    Algorithm = KeyManagementAlgorithm.Aes128KW,
            //};

            //// Generates the UTF-8 string representation of the JWT
            //var writer = new JwtWriter();
            //var token = writer.WriteTokenString(descriptor);

            //return token;
            //----------------------------------------------
        }


        [HttpPost]
        [Route("validatejwttoken")]
        public ActionResult<TokenState> ValidateJwtToken([FromBody] VerifyJwtToken model) //async Task<IActionResult>
        {
            TokenValidationResult result = new TokenValidationResult();

            try
            {
                //DateTime centuryBegin = new DateTime(1970, 1, 1);
                //var exp = new TimeSpan(DateTime.Now.AddYears(1).Ticks - centuryBegin.Ticks).TotalSeconds;
                //var now = new TimeSpan(DateTime.Now.Ticks - centuryBegin.Ticks).TotalSeconds;
                //var payload = new System.IdentityModel.Tokens.Jwt.JwtPayload
                //{
                //    {"iat", (long)now},
                //    {"exp", (long)exp}
                //};


                if (ModelState.IsValid)
                {
                    Request.Headers.TryGetValue("X-Authorization", out var traceValue);
                    Response.Headers.Add("X-Authorization", "true");

                    // Creates a symmetric key defined for the 'HS256' algorithm
                    var signatureKey = SymmetricJwk.FromBase64Url(configuration.GetSection("SigningKey").Value);//"R9MyWaEoyiMYViVWo8Fk4TUGWiSoaW6U1nOqXri8_XU"

                    // Creates a symmetric key for encryption
                    //var encryptionKey = SymmetricJwk.GenerateKey(128, KeyManagementAlgorithm.Aes128KW); ; // new SymmetricJwk(this.Salt);

                    var policy = new TokenValidationPolicyBuilder()
                                            .RequireSignature(signatureKey, SignatureAlgorithm.HmacSha256)
                                            .RequireIssuer(this.configuration.GetSection("Issuer").Value)//"https://idp.example.com/"
                                                                                                         //.RequireClaim("exp")
                                            .EnableLifetimeValidation(true, Convert.ToInt32(this.configuration.GetSection("ClockSkew").Value))// Set the CLock Skew from Configuration.                                         
                                            .Build(); //if(DateTime.UtcNow >= "exp" * 1000) return false;

                    var reader = new JwtReader();

                    //Convert.ToDouble(this.configuration.GetSection("HoursforTokentoExpire").Value)

                    //var result3fromget = reader.TryReadToken("eyJhbGciOiJIUzI1NiJ9.eyJqdGkiOiIzMzIxY2M5YS1kZTgzLTQ2M2MtYTJhZi0zMGMzOGE4NjcyZTAiLCJpYXQiOjE2MDc4NTg3MzYsImlzcyI6Imh0dHBzOi8vaWRwLmV4YW1wbGUuY29tLyIsImV4cCI6MTYwNzg2MjMzNiwiT3JnVW5pdElkIjoiMTUwODE4NDg0NSJ9.Ts9Fl4Bc5vVC481KelbsY2VeNLFSInCUHgoUusoGHDc", policy);

                    result = reader.TryReadToken(model.JWTToken, policy);
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "{ Time }  + ex.Message ", DateTime.UtcNow);
            }

            return new TokenState(model.JWTToken, Enum.GetName(result.Status), result.Succedeed);
        }

        private SymmetricJwk CreateSigningKey()
        {
            return SymmetricJwk.FromBase64Url(this.configuration.GetSection("SigningKey").Value);
            //return SymmetricJwk.GenerateKey(128, SignatureAlgorithm.HmacSha256);
        }

        private SymmetricJwk CreateEncryptionKey()
        {
            return SymmetricJwk.GenerateKey(128, KeyManagementAlgorithm.Aes128KW);
        }

        private IDictionary<string, JObject> CreatePayloads(OrderDetails model) //JwtToken model
        {
            string OrgUnitId = this.configuration.GetSection("OrgUnitId").Value;

            //DateTime centuryBegin = new DateTime(1970, 1, 1);
            //var exp = new TimeSpan(DateTime.Now.AddYears(1).Ticks - centuryBegin.Ticks).TotalSeconds;

            string jti = Guid.NewGuid().ToString();
            DateTime iat = DateTime.UtcNow; //DateTime.TryParse(model.IssuedAt.ToString(), out IssuedAt) ? (DateTime.MinValue != IssuedAt) ? model.IssuedAt : DateTime.UtcNow : DateTime.UtcNow;
            string iss = this.configuration.GetSection("Issuer").Value;
            DateTime exp = DateTime.UtcNow.AddMinutes(Convert.ToDouble(this.configuration.GetSection("AddMinutestoTokenforExpireDate").Value));  //DateTime.TryParse(model.ExpirationTime.ToString(), out ExpirationTime) ? (DateTime.MinValue != ExpirationTime) ? model.ExpirationTime : DateTime.UtcNow.AddHours(1) : DateTime.UtcNow.AddHours(1);


            var payloads = new Dictionary<string, JObject>
                {
                    {
                        "0", new JObject
                        {
                            { "jti", jti},
                            { "iat", UnixTimeHelper.ToUnixTime(iat)}, //DateTime.UtcNow  1508184845  UnixTimeHelper.ToUnixTime(DateTime.UtcNow)
                            { "iss", iss},
                            { "exp", UnixTimeHelper.ToUnixTime(exp)}, //UnixTimeHelper.ToUnixTime(exp) DateTime.UtcNow.AddHours(1)  1628184845, 1500000000
                            { "OrgUnitId",  OrgUnitId},
                            { "Amount", model.Amount},
                            { "CurrencyCode", model.CurrencyCode},
                        }
                    }
                    //{
                    //    "Payload" ,  new JObject
                    //    {
                    //       {
                    //            "OrderDetails", new JObject
                    //            {
                    //                {
                    //                      { "Amount", model.Amount },
                    //                      { "CurrencyCode", model.CurrencyCode }
                    //                }
                    //            }
                    //        }
                    //    }
          
                    



            //,{ 
            //    "1", new JObject
            //    {
            //        "Otherization", "true"
            //    }
            //}
        };

            //payloads.Add("Payload", ToJwtObject("OrderDetails", ""));

            return payloads;
        }


        private IDictionary<string, JwtDescriptor> CreateDescriptors(IDictionary<string, JObject> payloads, SymmetricJwk signingKey, SymmetricJwk encryptionKey)
        {
            var descriptors = new Dictionary<string, JwtDescriptor>();

            // var payld = CreateJws(payloads["0"], TokenValidationStatus.Expired);

            foreach (var payload in payloads)
            {
                var descriptor = new JwsDescriptor()
                {
                    //-------------------------------------
                    //Algorithm = SignatureAlgorithm.None
                    //-------------------------------------
                    SigningKey = signingKey, //signingKey.SignatureAlgorithm 
                    Algorithm = SignatureAlgorithm.HmacSha256,

                    //-----------------------------------------
                    //Payload = descriptor,
                    //EncryptionKey = encryptionKey,
                    //EncryptionAlgorithm = EncryptionAlgorithm.Aes128CbcHmacSha256,
                    //Algorithm = KeyManagementAlgorithm.Aes128KW,
                    //ContentType = "JWT"
                    //-----------------------------------------

                    //JwtId = Guid.NewGuid().ToString(),
                    //IssuedAt = DateTime.UtcNow,
                    //ExpirationTime = DateTime.UtcNow.AddHours(1),
                    //Issuer = configuration.GetSection("OrgUnitId").Value


                };

                // descriptor.Validate();
                foreach (var property in payload.Value.Properties())
                {
                    switch (property.Name)
                    {
                        case "jti":
                            descriptor.AddClaim(property.Name, property.Value.ToString());
                            break;
                        case "iat":
                            descriptor.AddClaim(property.Name, EpochTime.ToDateTime((long)property.Value));
                            break;
                        case "iss":
                            descriptor.AddClaim(property.Name, property.Value.ToString());
                            break;
                        case "exp":
                            descriptor.AddClaim(property.Name, EpochTime.ToDateTime((long)property.Value)); // "dddd, dd MMMM yyyy HH:mm:ss"
                            break;
                        case "OrgUnitId":
                            descriptor.AddClaim(property.Name, property.Value.ToString());
                            break;
                        default:
                            descriptor.AddClaim(property.Name, (string)property.Value);
                            break;
                    }
                }

                descriptors.Add("JWT ", descriptor);//+ (payload.Key == "0" ? "" : payload.Key)
            }

            return descriptors;
        }

        /// <summary>
        /// CreateTokens
        /// </summary>
        /// <param name="descriptors"></param>
        /// <returns></returns>
        private static IDictionary<string, string> CreateTokens(IDictionary<string, JwtDescriptor> descriptors)
        {
            var writer = new JwtWriter();
            return descriptors.ToDictionary(k => k.Key, k => writer.WriteTokenString(k.Value));
        }

        private static JwsDescriptor CreateJws(JObject descriptor, TokenValidationStatus status, string? claim = null)
        {
            var payload = new JObject();
            foreach (var kvp in descriptor)
            {
                switch (status)
                {
                    case TokenValidationStatus.InvalidClaim:
                        if (kvp.Key == "aud" && claim == "aud")
                        {
                            payload.Add(kvp.Key, kvp.Value + "XXX");
                            continue;
                        }
                        if (kvp.Key == "iss" && claim == "iss")
                        {
                            payload.Add(kvp.Key, kvp.Value + "XXX");
                            continue;
                        }
                        break;
                    case TokenValidationStatus.MissingClaim:
                        if (kvp.Key == "exp" & claim == "exp")
                        {
                            continue;
                        }
                        if (kvp.Key == "aud" & claim == "aud")
                        {
                            continue;
                        }
                        if (kvp.Key == "iss" && claim == "iss")
                        {
                            continue;
                        }
                        break;
                    case TokenValidationStatus.Expired:
                        if (kvp.Key == "exp")
                        {
                            payload.Add(kvp.Key, 1500000000);
                            continue;
                        }
                        if (kvp.Key == "nbf")
                        {
                            payload.Add(kvp.Key, 1400000000);
                            continue;
                        }
                        break;
                    case TokenValidationStatus.NotYetValid:
                        if (kvp.Key == "exp")
                        {
                            payload.Add(kvp.Key, 2100000000);
                            continue;
                        }
                        if (kvp.Key == "nbf")
                        {
                            payload.Add(kvp.Key, 2000000000);
                            continue;
                        }
                        break;
                }

                payload.Add(kvp.Key, kvp.Value);
            }

            return new JwsDescriptor(new JwtObject(), ToJwtObject(payload));
        }


        //public string GenerateJwt(string apiKey, string apiIdentifier, string orgUnitId)
        //{
        //    var payload = new Dictionary<string, object>
        //    {
        //        {"exp", DateTime.UtcNow.AddDays(365).ToUnixTime()},
        //        {"iat", DateTime.UtcNow.ToUnixTime()},
        //        {"jti", Guid.NewGuid()},
        //        {"iss", apiIdentifier},
        //        {"OrgUnitId", orgUnitId},
        //        {
        //            "Payload", new Order
        //            {
        //                OrderDetails = new OrderDetails
        //                {
        //                    OrderNumber = Guid.NewGuid().ToString()
        //                }
        //            }
        //        }
        //    };

        //    return JsonWebToken.Encode(payload, apiKey, JwtHashAlgorithm.HS256);
        //}

        public static JwtObject ToJwtObject(JObject json)
        {
            var jwtObject = new JwtObject();
            foreach (var property in json.Properties())
            {
                JwtProperty jwtProperty;
                switch (property.Value.Type)
                {
                    case JTokenType.Object:
                        jwtProperty = new JwtProperty(property.Name, ToJwtObject(property.Value.Value<JObject>()));
                        break;
                    case JTokenType.Array:
                        jwtProperty = new JwtProperty(property.Name, ToJwtArray(property.Value.Value<JArray>()));
                        break;
                    case JTokenType.Integer:
                        jwtProperty = new JwtProperty(property.Name, property.Value.Value<long>());
                        break;
                    case JTokenType.Float:
                        jwtProperty = new JwtProperty(property.Name, property.Value.Value<double>());
                        break;
                    case JTokenType.String:
                        jwtProperty = new JwtProperty(property.Name, property.Value.Value<string>());
                        break;
                    case JTokenType.Boolean:
                        jwtProperty = new JwtProperty(property.Name, property.Value.Value<bool>());
                        break;
                    case JTokenType.Null:
                        jwtProperty = new JwtProperty(property.Name);
                        break;
                    default:
                        throw new NotSupportedException();
                }

                jwtObject.Add(jwtProperty);
            }

            return jwtObject;
        }

        private static JwtArray ToJwtArray(JArray array)
        {
            var list = new List<JwtValue>(array.Count);
            for (int i = 0; i < array.Count; i++)
            {
                var value = array[i];
                switch (value.Type)
                {
                    case JTokenType.Object:
                        list.Add(new JwtValue(ToJwtObject((JObject)value)));
                        break;
                    case JTokenType.Array:
                        list.Add(new JwtValue(ToJwtArray((JArray)value)));
                        break;
                    case JTokenType.Integer:
                        list.Add(new JwtValue((long)value));
                        break;
                    case JTokenType.Float:
                        list.Add(new JwtValue((double)value));
                        break;
                    case JTokenType.String:
                        list.Add(new JwtValue((string)value));
                        break;
                    case JTokenType.Boolean:
                        list.Add(new JwtValue((bool)value));
                        break;
                    case JTokenType.Null:
                        list.Add(new JwtValue());
                        break;
                    default:
                        throw new NotSupportedException();
                }
            }

            return new JwtArray(list);
        }
    }
}
