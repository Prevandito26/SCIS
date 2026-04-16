using App.Data.BodyRequest;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.GR
{
    public class GeneralResponsesHelperAPIGR
    {
        public int Code { get; set; }
        public string Reason { get; set; }
        public string Payload { get; set; }
        public ResultDataAPI DataAPI { get; set; }
    }

    public class ResultDataAPI
    {
        public string ENTRYSHEET_NUMBER { get; set; }
        public string GR_NUMBER { get; set; }
        public string GR_YEAR { get; set; }
        public string MESSAGE_TYPE { get; set; }
        public string MESSAGE_ID { get; set; }
        public string MESSAGE_TEXT { get; set; }
    }

    public class HelperAPIGR
    {
        public GeneralResponsesHelperAPIGR SAPConnectionGR(PayloadGR entityBody)
        {
            try
            {
                string environment = ConfigurationManager.AppSettings["Environment"];
                var UrlTest = "http://awptuplsap089.tu.tmt.co.id:50200/RESTAdapter/SCIS/GR";
                var UrlDev = "http://awptuplsap087.tu.tmt.co.id:50200/RESTAdapter/SCIS/GR";
                var UrlQa = "http://awptuplsap088.tu.tmt.co.id:50200/RESTAdapter/SCIS/GR";
                var UrlProd = "https://tusapprd17.tu.tmt.co.id:50201/RESTAdapter/SCIS/GR";
                var Body = entityBody;
                var Url = environment == "Development" ? ConfigurationManager.AppSettings["GRSAPAPIUrl"] : ConfigurationManager.AppSettings["GRAPIUrlProd"];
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

                    var userID = ConfigurationManager.AppSettings["UserAPISAPGR"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPGR"];
                    //var userID = "SCIS_EDIWEB";
                    //var password = "WWZ10L3S1Q";
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    var payloadJson = JsonConvert.SerializeObject(Body);
                    var GetObjectDTO = new GeneralResponsesHelperAPIGR()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ENTRYSHEET_NUMBER = GetData.ENTRYSHEET_NUMBER,
                            GR_NUMBER = GetData.GR_NUMBER,
                            GR_YEAR =GetData.GR_YEAR,
                            MESSAGE_TYPE = GetData.MESSAGE_TYPE,
                            MESSAGE_ID = GetData.MESSAGE_ID,
                            MESSAGE_TEXT = GetData.MESSAGE_TEXT

                        }
                    };

                    if (response.IsSuccessStatusCode)
                    {
                        return new GeneralResponsesHelperAPIGR()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI,
                            Payload = payloadJson
                        };
                    }
                    else
                    {
                        return new GeneralResponsesHelperAPIGR()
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
                return new GeneralResponsesHelperAPIGR()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
            }
        }

    }
}
