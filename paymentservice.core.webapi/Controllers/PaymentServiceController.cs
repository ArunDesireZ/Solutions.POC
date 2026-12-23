using JsonWebToken;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using PaymentService.Core.WebAPI.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace PaymentService.Core.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1")]
    //[Route("api/[controller]")]
    public class PaymentServiceController : ControllerBase
    {
        private readonly ILogger<PaymentServiceController> logger;

        private readonly IConfiguration configuration;

        public IDictionary<string, JObject> Payloads { get; set; }

        public PaymentServiceController(ILogger<PaymentServiceController> logger, IConfiguration configuration)
        {
            this.logger = logger;
            this.configuration = configuration;

            //logger.LogTrace("{ TimeStamp } This is a trace log", DateTime.UtcNow);
            //logger.LogDebug("{ TimeStamp } This is a Debug log", DateTime.UtcNow);
            //logger.LogInformation("{ TimeStamp } This is a Information log", DateTime.UtcNow);
            //logger.LogWarning("{ TimeStamp } This is a Warning log", DateTime.UtcNow);
            //logger.LogError("{ TimeStamp } This is a Error log", DateTime.UtcNow);
            //logger.LogTrace("{ TimeStamp } This is a trace log", DateTime.UtcNow);
            //logger.LogCritical("{ TimeStamp } This is a Critical log", DateTime.UtcNow);
        }

        [HttpPost]
        [Route("payment")]
        public ActionResult<ResponsePaymentService> Payment([FromBody]OrderDetails model)//, [FromHeader(Name = "Authorization")] string Authorization
        {
            ResponsePaymentService response = new ResponsePaymentService();

            try
            {
                Request.Headers.TryGetValue("Authorization", out var jwtToken);

                var jwt = jwtToken.Count() > 0 ? jwtToken.First() : "";// "eyJhbGciOiJSUzI1NiIsImtpZCI6IkZGOEMzODYyMTAyQTI1M0I2RUMxOTQ1NkJCNUNBNjAyQ0M0QzdGM0FSUzI1NiIsInR5cCI6ImF0K2p3dCIsIng1dCI6Il80dzRZaEFxSlR0dXdaUld1MXltQXN4TWZ6byJ9.eyJuYmYiOjE2MDg2MTY2OTksImV4cCI6MTYwODYxNjk5OSwiaXNzIjoiaHR0cHM6Ly9hdXRoLmRldi5mZXMuc29wcmFzdGVyaWEuY29tIiwiYXVkIjoiRkVTX0ludGVybmFsIiwiY2xpZW50X2lkIjoiVUtWQ0FTX01vYmlsZVgiLCJzdWIiOiJmYThhN2VlNy0wZjE4LTQxODctYjAwOS0wMzM5NTM4YmVhMWMiLCJhdXRoX3RpbWUiOjE2MDg2MTY2OTgsImlkcCI6ImxvY2FsIiwiVU5BTUUiOiJmYW1pbHkzLnR0dEBkZXYuY29tIiwiVUlEIjoiZmE4YTdlZTctMGYxOC00MTg3LWIwMDktMDMzOTUzOGJlYTFjIiwiQ0xJRU5UIjoiTW9iaWxlIiwiVUFOIjoiMDgxOC0wMDAwLTA4MjAtMjEyMyIsIlVUWVBFIjoiQXBwbGljYW50Iiwic2lkIjoiQjc1MkZDNEZFMjEyRUQzMUQ1NDFFNDcxRTJDQkZGNjIiLCJpYXQiOjE2MDg2MTY2OTksInNjb3BlIjpbIm9wZW5pZCIsInByb2ZpbGUiLCJGRVNfSW50ZXJuYWwiLCJvZmZsaW5lX2FjY2VzcyJdLCJhbXIiOlsicHdkIl19.fidawaKoCxQ-EWrv_9SmgXYujcIcd8Q1dPXBbONum9VBE1tAvV8GSDsgV1z6nIHS_I0TBZV11e0UATeLISTJfaPyeewxKtSQIDiMaKW10MeQwnBrcA8FmvUg5hpypGwgPHTrJhaA9_gfJBgf5eU_yHZEW7Ow21fH3Ypbi9qVHYcP77UZ9qim0G02prFD3zS9of1GIaD9xIGOb38zEHnRlwY4dUxYjiK_7omq-1CDR_kFR3Wm6ojQfm6rIsrVHGsXbVIMl31xjP_CwFy-7Zsf1WD8EP4AYFAcJK6GtZ9lNfgvDIkLAANVywGxWWcBkU2hV87a4NZ77dgh8YKwWHMz_A";

                string UserName = this.configuration.GetSection("worldpay.username").Value;
                string Password = this.configuration.GetSection("worldpay.password").Value;

                string requestXml = FormatRequestXML(model, jwt);

                ValidatXMLagainstWordPayDTD(requestXml);

                CallWorldPay(response, UserName, Password, requestXml);
            }
            catch (WebException webex)
            {
                WebResponse errResp = webex.Response;
                using (Stream respStream = errResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(respStream);
                    string result = reader.ReadToEnd();

                    this.logger.LogError(webex, "{ Time } " + webex.Message + result, DateTime.UtcNow);
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "{ Time } " + ex.Message, DateTime.UtcNow);
            }

            return response;
        }

        private string FormatRequestXML(OrderDetails model, string jwt)
        {
            string MerchantCode = this.configuration.GetSection("worldpay.merchant.code").Value;
            string installationid = this.configuration.GetSection("worldpay.installation.id").Value;
            string dtdlocation = this.configuration.GetSection("worldpay.payment.dtd.location").Value;
            string paymentversion = this.configuration.GetSection("worldpay.payment.version").Value;
            string orderCode = GetOrderCode(GetUan(jwt)); //Need to Pass JWT Token here read from header.

            var orderDetails = new OrderDetails
            {
                Amount = model.Amount,// * 100, //adjust the expont as 2.
                CurrencyCode = model.CurrencyCode,
                Description = model.Description
            };

            string requestXml = string.Format(@"<?xml version='1.0' encoding='UTF-8'?>
                                                    <!DOCTYPE paymentService PUBLIC '-//WorldPay//DTD WorldPay PaymentService v1//EN' '{6}'>
                                                    <paymentService version='{7}' merchantCode='{3}'>
                                                        <submit>
                                                            <order orderCode='{4}' installationId='{5}'>
                                                                <description>{0}</description>
                                                                <amount value='{1:0.##}' currencyCode='{2}' exponent='2'/>
                                                                <orderContent>testing order with 3d security</orderContent>
                                                                 <paymentMethodMask>
                                                                    <include code='ALL'/>
                                                                 </paymentMethodMask>
                                                           </order>
                                                        </submit>
                                                    </paymentService>", orderDetails.Description, orderDetails.Amount, orderDetails.CurrencyCode, MerchantCode, orderCode, installationid, dtdlocation, paymentversion);
            return requestXml;
        }

        private void ValidatXMLagainstWordPayDTD(string requestXml)
        {
            //DTD Validation...
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.DTD,
                ConformanceLevel = ConformanceLevel.Auto,
                DtdProcessing = DtdProcessing.Parse,
                IgnoreWhitespace = true,
                IgnoreComments = true
            };
            //ConformanceLevel = ConformanceLevel.Fragment, IgnoreWhitespace = true, IgnoreComments = true, ProhibitDtd = false 
            settings.ValidationEventHandler += new ValidationEventHandler(OnValidationEvent);

            //new MemoryStream(Encoding.ASCII.GetBytes(requestXml))
            //new StringReader(requestXml)
            //GenerateStreamFromString(requestXml)
            using (XmlReader reader = XmlReader.Create(new MemoryStream(Encoding.ASCII.GetBytes(requestXml)), settings))
            {
                try
                {
                    // Parse the file.
                    while (reader.Read()) { }
                }
                catch (Exception ex)
                {

                    this.logger.LogInformation("{ Time } DTD Validation Failed:" + ex.Message + " " + requestXml, DateTime.UtcNow);
                }
            }
        }

        private void CallWorldPay(ResponsePaymentService response, string UserName, string Password, string requestXml)
        {
            //Log the request XML
            this.logger.LogInformation("{ Time } Request:" + requestXml, DateTime.UtcNow);

            string WorldPayurl = this.configuration.GetSection("WorldPayurl").Value;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(WorldPayurl);
            byte[] requestBytes = System.Text.Encoding.ASCII.GetBytes(requestXml);
            req.Method = "POST";
            req.ContentType = "application/json; encoding='utf-8'";

            req.ContentLength = requestBytes.Length;
            //Add Basic Authorization Header.
            req.Headers[HttpRequestHeader.Authorization] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(UserName + ":" + Password));//Authentication Header
            Stream requestStream = req.GetRequestStream();
            requestStream.Write(requestBytes, 0, requestBytes.Length);
            requestStream.Close();

            using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
            {
                if (res.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = res.GetResponseStream();
                    StreamReader sr = new StreamReader(res.GetResponseStream(), System.Text.Encoding.Default);
                    string responseStr = sr.ReadToEnd();

                    //Log the Response String from World Pay.
                    this.logger.LogInformation("{ Time } Response:" + responseStr, DateTime.UtcNow);

                    FormatResponse(response, responseStream, responseStr);

                    sr.Close();
                }
            }
        }

        private void FormatResponse(ResponsePaymentService response, Stream responseStream, string responseStr)
        {
            XmlDocument xmlDocument = new XmlDocument();

            using (XmlReader reader = XmlReader.Create(responseStream))
            {
                xmlDocument.LoadXml(responseStr);

                response.data = new Data
                {
                    orderStatus = new OrderStatus
                    {

                    }
                };

                if (xmlDocument.SelectSingleNode("//paymentService/reply") != null)
                {
                    XmlNode xmlorderStatusNode = xmlDocument.SelectSingleNode("//paymentService/reply/orderStatus");
                    if (xmlorderStatusNode != null)
                    {
                        //orderCode
                        response.data.orderStatus.orderCode = xmlorderStatusNode.Attributes["orderCode"].Value;
                    }

                    XmlNode xmlReferenceNode = xmlDocument.SelectSingleNode("//paymentService/reply/orderStatus/reference");
                    if (xmlReferenceNode != null)
                    {
                        //Redirect Url from World Pay.
                        response.data.orderStatus.returnURL = xmlReferenceNode.FirstChild.InnerText + "&successURL=" + this.configuration.GetSection("successURL").Value + "&errorURL=" + this.configuration.GetSection("errorURL").Value;
                        //Refrence ID
                        response.data.orderStatus.referenceId = xmlReferenceNode.Attributes["id"].Value;

                        response.success = true;
                        response.error_code = "0";
                        response.message = this.configuration.GetSection("WorldPayResponseMessage").Value;


                    }
                    else
                    {
                        //Business Exception Goes here...
                        XmlNode xmlErrorNode = xmlDocument.SelectSingleNode("//paymentService/reply/error");
                        if (xmlErrorNode != null)
                        {
                            string errorDescription = xmlErrorNode.InnerText;
                            string errorCode = xmlErrorNode.Attributes["code"].Value;

                            response.success = false;
                            response.error_code = errorCode;
                            response.message = errorDescription;
                            response.data = null;

                            this.logger.LogWarning("{ Time } Error From WorldPay - ErrorCode:{ ErrorCode }, ErrorDescription:{ErrorDescription}  " + "Response from WorldPay:" + responseStr, DateTime.UtcNow, errorCode, errorDescription);
                        }
                    }

                }
            }
        }

        /// <summary>
        /// GetUan
        /// </summary>
        /// <param name="jwtToken"></param>
        /// <returns></returns>
        private String GetUan(String jwtToken)
        {
            string uan = string.Empty;

            var jwtReader = new JwtReader();
            var builder = new TokenValidationPolicyBuilder().IgnoreSignature();//.AcceptUnsecureToken();
            TokenValidationResult jwtResult = jwtReader.TryReadToken(jwtToken, builder);
            if (jwtResult.Succedeed)
            {
                var payloadstring = jwtResult.Token.Payload;

                string payload = ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(jwtToken.Split('.')[1]));
                JObject jObject = JObject.Parse(payload);
                uan = (string)jObject["UAN"];
            }

            return uan;
        }

        private static string GetOrderCode(string uan)
        {
            return uan + "-" + String.Format("{0:d9}", (DateTime.Now.Ticks / 10) % 1000000000);
        }

        private void OnValidationEvent(object sender, ValidationEventArgs e)
        {
            if (e.Severity == XmlSeverityType.Warning)
            {
                this.logger.LogWarning("{Time} DTD Validation Event Happened. Warning: Matching schema not found.  No validation occurred. " + e.Message, DateTime.UtcNow);
            }
            else if (e.Severity == XmlSeverityType.Error)
            {
                this.logger.LogError("{Time} DTD Validation Event Happened. Error: " + e.Message, DateTime.UtcNow);
            }
            else // Error
            {
                //DTD Validation Goes Here.
                this.logger.LogError("{Time} DTD Validation Event Happened. Error: " + e.Message, DateTime.UtcNow);
            }

        }

        public static Stream GenerateStreamFromString(string s)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
    }
}
