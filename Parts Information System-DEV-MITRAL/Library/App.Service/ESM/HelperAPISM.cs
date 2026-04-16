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
using App.Data.Domain;
using NPOI.POIFS.FileSystem;
using System.Configuration;

namespace App.Service.ESM
{
    public class HelperConstSAP
    {
        public string SM_Category { get; set; } = "SERV";
        public string SM_UOM { get; set; } = "AU";
        public string SM_Author { get; set; } = "TU";
    }
    public class GeneralResponsesHelperAPI
    {
        public int Code { get; set; }
        public string Reason { get; set; }
        public string SAPUrl { get; set; }
        public DataAPI DataAPI { get; set; }
        public APIRequestSM DataPayload { get; set; }

    }

    public class ResultDataAPI
    {
        public DataAPI ROW { get; set; }

    }
    public class DataAPI
    {
        public string SERVICE_NUMBER { get; set; }
        public string MESSAGE_TYPE { get; set; }
        public string MESSAGE_ID { get; set; }
        public string MESSAGE_TEXT { get; set; }
       
    }

    public class PayloadReqSMSAP
    {
        public string ACTIVITY_NUMBER { get; set; }
        public string SERVICE_DESCRIPTION { get; set; }
        public string SERVICE_CATEGORY { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string BASE_UOM { get; set; }
        public string VALUATION_CLASS { get; set; }
        public string AUTHORIZATION_GROUP { get; set; }
        public string DIVISION { get; set; }
        public string DELETE { get; set; }
    }
    public class HelperAPISM
    {
        public GeneralResponsesHelperAPI SAPConnectionSM(SMRequestDetail Entity, out String Payload)
        {
            Payload = string.Empty;

            try
            {
                HelperConstSAP _HelperPayload = new HelperConstSAP();
                var Url = ConfigurationManager.AppSettings["SMSAPUrl"];
                var Body = new APIRequestSM()
                {
                    ACTIVITY_NUMBER = Entity.RequestNumber,
                    SERVICE_CATEGORY = Entity.ServiceCat,
                    SERVICE_GROUP = Entity.ServiceGroup,
                    SERVICE_DESCRIPTION = Entity.ServiceDesc,
                    AUTHORIZATION_GROUP = Entity.AuthorizationGroup,
                    BASE_UOM = Entity.UOM,
                    VALUATION_CLASS = Entity.ValuationClass,
                    DIVISION = ""


                };

                Payload = JsonConvert.SerializeObject(Body);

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
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    var userID = ConfigurationManager.AppSettings["SAPSMUser"];
                    var password = ConfigurationManager.AppSettings["SAPSMPass"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<DataAPI>(responseData);
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new DataAPI()
                        {
                            //ROW = new DataAPI()
                            //{
                                SERVICE_NUMBER = GetData.SERVICE_NUMBER,
                                MESSAGE_TYPE = GetData.MESSAGE_TYPE,
                                MESSAGE_ID = GetData.MESSAGE_ID,
                                MESSAGE_TEXT = GetData.MESSAGE_TEXT,
                                

                           // }
                        }
                    };

                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI
                        };
                        return Return;
                    }
                    else
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 300,
                            Reason = "Error" + response.ReasonPhrase,
                            DataAPI = null
                        };
                        return Return;
                    }
                }
            }

            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message+" "+ex.InnerException

                };
                return Return;
            }
        }

        public GeneralResponsesHelperAPI DeletionSAPConnectionSM(SMRequestDetail Entity, string Prefix)
        {
            string Url = string.Empty;
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                Url = ConfigurationManager.AppSettings["SMSAPUrl"];
            }
            else
            {
                Url = ConfigurationManager.AppSettings["SMSAPUrl"];
            }

            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/CreateSM";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/CreateSM;

                /*
                 {
                    "ACTIVITY_NUMBER" : "3001595",
                    "SERVICE_CATEGORY" : "SERV",
                    "SERVICE_GROUP" : "N2001",
                    "SERVICE_DESCRIPTION" : "CHANGE data SAP",
                    "AUTHORIZATION_GROUP" : "TUS",
                    "BASE_UOM" : "MON",
                    "VALUATION_CLASS" : "Z517",
                    "DIVISION" : "10",
                    "DELETE" : ""
                }
                 */
                var Body = new APIRequestSM()
                {
                    ACTIVITY_NUMBER = Entity.RequestNumber,
                    SERVICE_CATEGORY = "SERV",//Entity.ServiceCat,
                    SERVICE_GROUP = Entity.ServiceGroup,
                    SERVICE_DESCRIPTION = Entity.ServiceDesc,
                    AUTHORIZATION_GROUP = "TUS",//Entity.AuthorizationGroup,
                    BASE_UOM = Entity.UOM,
                    VALUATION_CLASS = Entity.ValuationClass,
                    DIVISION = "",
                    DELETE = Prefix

                };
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
                    var userID = ConfigurationManager.AppSettings["SAPSMUser"];
                    var password = ConfigurationManager.AppSettings["SAPSMPass"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<DataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new DataAPI()
                        {
                            SERVICE_NUMBER = GetData.SERVICE_NUMBER,
                            MESSAGE_TYPE = GetData.MESSAGE_TYPE,
                            MESSAGE_ID = GetData.MESSAGE_ID,
                            MESSAGE_TEXT = GetData.MESSAGE_TEXT,

                        }
                    };
                    messages = GetData.MESSAGE_TEXT;
                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            SAPUrl = Url,
                            DataAPI = GetObjectDTO.DataAPI,
                            DataPayload = Body
                        };
                        return Return;
                    }
                    else
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 300,
                            Reason = "Error" + response.ReasonPhrase,
                            DataAPI = null,
                            SAPUrl = Url,
                            DataPayload = Body

                        };
                        return Return;
                    }
                }
            }

            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = messages + ex.Message + " " + ex.InnerException + stringresponses

                };
                return Return;
            }
        }

        public GeneralResponsesHelperAPI ModifySAPConnectionSM(SMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SMSAPUrl"];
            string messages = "";
            string stringresponses = "";
            try
            {
                var Body = new APIRequestSM()
                {
                    ACTIVITY_NUMBER = Entity.RequestNumber,
                    SERVICE_CATEGORY = "SERV",
                    SERVICE_GROUP = Entity.ServiceGroup,
                    SERVICE_DESCRIPTION = Entity.ServiceDesc,
                    AUTHORIZATION_GROUP = "TUS",
                    BASE_UOM = Entity.UOM,
                    VALUATION_CLASS = Entity.ValuationClass,
                    DIVISION = ""

                };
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
                    var userID = ConfigurationManager.AppSettings["SAPSMUser"];
                    var password = ConfigurationManager.AppSettings["SAPSMPass"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    //var t = Convert.ToBase64String(byteArray);


                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<DataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new DataAPI()
                        {
                            SERVICE_NUMBER = GetData.SERVICE_NUMBER,
                            MESSAGE_TYPE = GetData.MESSAGE_TYPE,
                            MESSAGE_ID = GetData.MESSAGE_ID,
                            MESSAGE_TEXT = GetData.MESSAGE_TEXT,

                        }
                    };
                    messages = GetData.MESSAGE_TEXT;

                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI,
                            SAPUrl = Url,
                            DataPayload = Body

                        };
                        return Return;
                    }
                    else
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 300,
                            Reason = "Error" + response.ReasonPhrase,
                            DataAPI = null,
                            SAPUrl = Url,
                            DataPayload = Body

                        };
                        return Return;
                    }
                }
            }

            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    SAPUrl = Url,
                    Reason = messages + ex.Message + " " + ex.InnerException + stringresponses

                };
                return Return;
            }
        }

    }
}
