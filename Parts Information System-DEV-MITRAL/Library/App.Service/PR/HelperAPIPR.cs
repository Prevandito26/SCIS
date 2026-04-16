using App.Data.BodyRequest;
using Microsoft.SqlServer.Server;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using App.Data.Domain.EMCS;
using DotNet.Highcharts.Helpers;
using System.Security.Policy;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Configuration;

namespace App.Service.PR
{
    public class GeneralResponsesHelperAPI
    {
        public int Code { get; set; }
        public string Reason { get; set; }
        public string Payload { get; set; }

        public ResultDataAPI DataAPI { get; set; }
    }

    public class ResultDataAPI
    {
        public string prNumber { get; set; }
        public string messageType { get; set; }
        public string messageID { get; set; }
        public string messageText { get; set; }
    }


    public class HelperAPIPR
    {
        public GeneralResponsesHelperAPI SAPConnectionPR(PayloadPR entityBody)
        {
            try
            {
                var Url = ConfigurationManager.AppSettings["PRSAPAPIUrl"];
                var UrlDev = "http://awptuplsap087.tu.tmt.co.id:50200/RESTAdapter/SCIS/PRRequest";
                var UrlQa = "http://awptuplsap088.tu.tmt.co.id:50200/RESTAdapter/SCIS/PRRequest";
                var UrlProd = "https://tusapprd17.tu.tmt.co.id:50201/RESTAdapter/SCIS/PRRequest"; 
                var Body = entityBody;
                //var BodyExample = new RequestPR()
                //{
                //    prNumber = "1Z02-O-0111",
                //    headerNote = "Test Create PR OPEX",
                //    prType = "ZRO1",
                //    items = new List<PRItem>()
                //    {
                //        new PRItem()
                //        {
                //            accountAssignment = "K",
                //            itemCategory = "0",
                //            portalSequence = "00001",
                //            material = "590",
                //            shortText = "CARTRIDGE PRINTER HP CC643W (COLOR)",
                //            currency = "USD",
                //            unitOfMeasure = "EA",
                //            deliveryDate = "20230913",
                //            materialGroup = "N2201",
                //            plant = "1Z02",
                //            purchasingGroup = "SCI",
                //            purchasingOrganization = "1001",
                //            requestedBy = "Ade",
                //            trackingNumber = "RE",
                //            serviceNo = "",
                //            quantity = "1",
                //            grossPrice = "590",
                //            glAccount = "7000003504",
                //            costCenter = "10Z0299KB",
                //            order = "",
                //            vendorMaterialNumber = "",
                //            itemText = "",
                //            fixedVendor = "",
                //            wbsElement = "",
                //            deleteIndicator = ""
                //        }
                //    }
                //};

                var spHandler = new HttpClientHandler()
                {
                    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) =>
                    {
                        Console.WriteLine($"Sender: {sender}");
                        Console.WriteLine($"cert: {cert}");
                        Console.WriteLine($"chain: {chain}");
                        Console.WriteLine($"sslPolicyErrors: {sslPolicyErrors}");
                        return true;
                    }
                };

                using (HttpClient client = new HttpClient(spHandler))
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // .NET 4.5
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // .NET 4.0
                    
                    var userID = ConfigurationManager.AppSettings["UserAPISAPPR"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPPR"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    
                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    var payloadJson = JsonConvert.SerializeObject(Body);
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            prNumber = GetData.prNumber,
                            messageType = GetData.messageType,
                            messageID = GetData.messageID,
                            messageText = GetData.messageText
                            
                        }
                    };

                    if (response.IsSuccessStatusCode)
                    {
                        return new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI,
                            Payload = payloadJson
                        };
                    }
                    else
                    {
                        return new GeneralResponsesHelperAPI()
                        {
                            Code = 300,
                            Reason = "Error" + response.ReasonPhrase,
                            DataAPI = null
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
            }
        }

    }
}
