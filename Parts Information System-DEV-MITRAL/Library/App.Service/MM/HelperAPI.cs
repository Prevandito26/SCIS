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
using App.Data.Domain.MM;
using System.Data.SqlTypes;
using App.Data;

namespace App.Service.MM 
{
    public class GeneralResponsesHelperAPI
    {
        public int Code { get; set; }
        public string Reason { get; set; }
        public string SAPUrl { get; set; }

        public ResultDataAPI DataAPI { get; set; }
        public APIRequestMM DataPayload { get; set; }
    }

    public class ResultDataAPI
    {
        public DataAPI ROW { get; set; }

    }
    public class DataAPI
    {
        public string MATNR { get; set; }
        public string MSGTY { get; set; }
        public string MSGID { get; set; }
        public string MSGTX { get; set; }
    }


    public class HelperAPI : PRContext
    {
        public GeneralResponsesHelperAPI SAPConnectionMMDummy()
        {
            try
            {
                var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/TESTMM";
                var Body = new APIRequestMM()
                {
                    MATNR = "1",
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = "1A10",
                    MAKTX = "Wallmount Rack",
                    MEINS = "UN",
                    MATKL = "N1105",
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = "",
                    BKLAS = "Z517",
                    LVORM = ""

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
                  
                    var byteArray = Encoding.ASCII.GetBytes("ediweb:ediweb");
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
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
                    Reason = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        
        public GeneralResponsesHelperAPI SAPConnectionMM(MMRequestDetail Entity)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data= SAPConnectionMMDEV(Entity);
               
              
                return Data;
            }
            else
            {
                var Data =SAPConnectionMMPROD(Entity);
                return Data;
            }
        }

        public GeneralResponsesHelperAPI SAPConnectionTradingMM(MMRequestDetail Entity)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = SAPConnectionTradingMMDEV(Entity);


                return Data;
            }
            else
            {
                var Data = SAPConnectionTradingMMPROD(Entity);
                return Data;
            }
        }


        public GeneralResponsesHelperAPI SAPConnectionTradingMMDEV(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
               
                
                
                
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZACC",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = Entity.ItemCategoryGroup,
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "01",
                    PRDHA = Entity.ProdHierarchy,
                    EMNFR = Entity.ExternalManufacturer,
                    MFRPN = Entity.Manufacturer,
                    MTVFP = Entity.Availabilitys,
                    TRAGR = Entity.TransGrp,
                    LADGR = Entity.LoadingGrp,
                    PRCTR = Entity.ProfitCentre,
                    DISMM = Entity.MRPType,
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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


        public GeneralResponsesHelperAPI SAPConnectionTradingMMPROD(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZACC",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = Entity.ItemCategoryGroup,
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "01",
                    PRDHA = Entity.ProdHierarchy,
                    EMNFR = Entity.ExternalManufacturer,
                    MFRPN = Entity.Manufacturer,
                    MTVFP = Entity.Availabilitys,
                    TRAGR = Entity.TransGrp,
                    LADGR = Entity.LoadingGrp,
                    PRCTR = Entity.ProfitCentre,
                    DISMM = Entity.MRPType,
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI SAPConnectionNonReqModifyMM(MMRequestDetail Entity)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = SAPConnectionMMModifyDEV(Entity);


                return Data;
            }
            else
            {
                var Data = SAPConnectionMMModifyPROD(Entity);
                return Data;
            }
        }
        public GeneralResponsesHelperAPI SAPNonReqConnectionMM(MMNonRequestDetail Entity,int step)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = DeletionNonReqSAPConnectionMMDEV(Entity,step);


                return Data;
            }
            else
            {
                var Data = DeletionNonReqSAPConnectionMMPROD(Entity,step);
                return Data;
            }
        }

        public GeneralResponsesHelperAPI DeletionNonReqSAPConnectionMMDEV(MMNonRequestDetail Entity,int step)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.MATNR,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass
                   

                };

                if(step==10)
                {
                    Body.LVORM = "X";
                }
                else
                {
                    Body.LVORM = "";
                }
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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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
        public GeneralResponsesHelperAPI DeletionNonReqSAPConnectionMMPROD(MMNonRequestDetail Entity,int step)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.MATNR,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass


                };

                if (step == 10)
                {
                    Body.LVORM = "X";
                }
                else
                {
                    Body.LVORM = "";
                }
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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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


        public GeneralResponsesHelperAPI ExtendSAPNonReqConnectionMM(MMNonRequestDetail Entity)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = ExtendNonReqSAPConnectionMMDEV(Entity);


                return Data;
            }
            else
            {
                var Data = ExtendNonReqSAPConnectionMMPROD(Entity);
                return Data;
            }
        }
        public GeneralResponsesHelperAPI ExtendNonReqSAPConnectionMMDEV(MMNonRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.MATNR,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = "All",
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass,
                    LVORM=""

                };

                var serializedPayloadSAP = JsonConvert.SerializeObject(Body);
                this.Database.ExecuteSqlCommand(
                      "INSERT INTO SAPExtendPayloadLog (RequestNumber,MATNR,MaterialDescription,UOM,MaterialGroup,PurchasingGroup,ValuationClass,Payload,ExtendDate) values(@p0,@p1,@p2,@p3,@p4," +
                      "@p5,@p6,@p7,@p8) ",
                      Entity.RequestNumber,
                      Entity.MATNR,
                      Entity.MaterialDescription,
                      Entity.UOM,
                      Entity.MaterialGroup,
                      Entity.PurchasingGroup,
                      Entity.ValuationClass,
                      serializedPayloadSAP,
                      DateTime.Now
                );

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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


        public GeneralResponsesHelperAPI ExtendNonReqSAPConnectionMMPROD(MMNonRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.MATNR,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = "ALL",
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

                };

                var serializedPayloadSAP = JsonConvert.SerializeObject(Body);
                this.Database.ExecuteSqlCommand(
                      "INSERT INTO SAPExtendPayloadLog (RequestNumber,MATNR,MaterialDescription,UOM,MaterialGroup,PurchasingGroup,ValuationClass,Payload,ExtendDate) values(@p0,@p1,@p2,@p3,@p4," +
                      "@p5,@p6,@p7,@p8) ",
                      Entity.RequestNumber,
                      Entity.MATNR,
                      Entity.MaterialDescription,
                      Entity.UOM,
                      Entity.MaterialGroup,
                      Entity.PurchasingGroup,
                      Entity.ValuationClass,
                      serializedPayloadSAP,
                      DateTime.Now                      
                );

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI DeletionSAPConnectionMM(MMRequestDetail Entity, string Prefix)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = DeletionConnectionMMDEV(Entity,Prefix);


                return Data;
            }
            else
            {
                var Data = DeletionConnectionMMPROD(Entity,Prefix);
                return Data;
            }
        }


        public GeneralResponsesHelperAPI DeletionSAPTradingConnectionMM(MMRequestDetail Entity, string Prefix)
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

            if (environment == "Development")
            {
                var Data = DeletionConnectionMMTradingDEV(Entity, Prefix);


                return Data;
            }
            else
            {
                var Data = DeletionConnectionMMTradingPROD(Entity, Prefix);
                return Data;
            }
        }



        public GeneralResponsesHelperAPI DeletionConnectionMMDEV(MMRequestDetail Entity, string Prefix)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = Prefix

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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
        public GeneralResponsesHelperAPI DeletionConnectionMMPROD(MMRequestDetail Entity, string Prefix)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = Prefix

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI DeletionConnectionMMTradingPROD(MMRequestDetail Entity, string Prefix)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZACC",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = Entity.ItemCategoryGroup,
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "01",
                    PRDHA = Entity.ProdHierarchy,
                    EMNFR = Entity.ExternalManufacturer,
                    MFRPN = Entity.Manufacturer,
                    MTVFP = Entity.Availabilitys,
                    TRAGR = Entity.TransGrp,
                    LADGR = Entity.LoadingGrp,
                    PRCTR = Entity.ProfitCentre,
                    DISMM = Entity.MRPType,
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = Prefix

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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


        public GeneralResponsesHelperAPI DeletionConnectionMMTradingDEV(MMRequestDetail Entity,string Prefix)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZACC",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = Entity.ItemCategoryGroup,
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "01",
                    PRDHA = Entity.ProdHierarchy,
                    EMNFR = Entity.ExternalManufacturer,
                    MFRPN = Entity.Manufacturer,
                    MTVFP = Entity.Availabilitys,
                    TRAGR = Entity.TransGrp,
                    LADGR = Entity.LoadingGrp,
                    PRCTR = Entity.ProfitCentre,
                    DISMM = Entity.MRPType,
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = Prefix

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI,
                            SAPUrl = Url,
                            DataPayload=Body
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

        public GeneralResponsesHelperAPI SAPConnectionMMDEV(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = "",
                    //EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI SAPConnectionMMModifyDEV(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlDev"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI SAPConnectionMMModifyPROD(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM,
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup,
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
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

        public GeneralResponsesHelperAPI SAPConnectionMMPROD(MMRequestDetail Entity)
        {
            var Url = ConfigurationManager.AppSettings["SAPAPIUrlProd"];
            string messages = "";
            string stringresponses = "";
            try
            {
                //var Url = "https://awptuplsap088.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                //var Url = "https://awptuplsap087.tu.tmt.co.id:50201/RESTAdapter/SCIS/MMRequest";
                var Body = new APIRequestMM()
                {
                    MATNR = Entity.RequestNumber,
                    MTART = "ZNTD",
                    MBRSH = "M",
                    WERKS = Entity.PlantCode,
                    MAKTX = Entity.MaterialDescription,
                    MEINS = Entity.UOM.Split('-')[0].ToString(),
                    MATKL = Entity.MaterialGroup,
                    MTPOS_MARA = "NLAG",
                    BRGEW = "",
                    NTGEW = "",
                    VOLUM = "",
                    GEWEI = "",
                    VOLEH = "",
                    STAWN = "",
                    SPART = "",
                    PRDHA = "",
                    EMNFR = "",
                    MFRPN = "",
                    MTVFP = "",
                    TRAGR = "",
                    LADGR = "",
                    PRCTR = "",
                    DISMM = "",
                    EKGRP = Entity.PurchasingGroup.Split('-')[0].ToString(),
                    BKLAS = Entity.ValuationClass,
                    LVORM = ""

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
                    var userID = ConfigurationManager.AppSettings["UserAPISAPMM"];
                    var password = ConfigurationManager.AppSettings["PassAPISAPMM"];
                    var credentials = $"{userID}:{password}";
                    var byteArray = Encoding.ASCII.GetBytes(credentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    HttpResponseMessage response = client.PostAsJsonAsync(Url, Body).Result;
                    var responseData = response.Content.ReadAsStringAsync().Result;
                    var GetData = JsonConvert.DeserializeObject<ResultDataAPI>(responseData);
                    stringresponses = responseData;
                    var GetObjectDTO = new GeneralResponsesHelperAPI()
                    {
                        DataAPI = new ResultDataAPI()
                        {
                            ROW = new DataAPI()
                            {
                                MATNR = GetData.ROW.MATNR,
                                MSGTY = GetData.ROW.MSGTY,
                                MSGID = GetData.ROW.MSGID,
                                MSGTX = GetData.ROW.MSGTX

                            }
                        }
                    };
                    messages = GetData.ROW.MSGTX;
                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        var Return = new GeneralResponsesHelperAPI()
                        {
                            Code = 200,
                            Reason = "OK",
                            DataAPI = GetObjectDTO.DataAPI,
                            SAPUrl=Url,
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
                    Reason = messages + ex.Message+" "+ex.InnerException + stringresponses

                };
                return Return;
            }
        }
  
    
    }
}
