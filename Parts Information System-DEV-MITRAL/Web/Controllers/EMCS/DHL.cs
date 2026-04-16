using App.Domain;
using App.Web.App_Start;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
//using App.Web.Models.EMCS;
using App.Data.Domain.EMCS;
using System.Text;
using System.Net.Http;
using Newtonsoft.Json;
using RestSharp;
using System.Net;
using System.Configuration;

namespace App.Web.Controllers.EMCS
{
    public partial class EmcsController
    {
        string Username = "trakindoutaID";
        string Password = "N!5hL$4jX^0n";
        string ApplicationDevelopment = ConfigurationManager.AppSettings["ApplicationDevelopment"];
            
        // GET: DHL
        //[AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult DhlView()
        {
            var userId = User.Identity.GetUserId();
            var detail = Service.DTS.DeliveryRequisition.GetDetailUser(userId);
            ViewBag.userFullName = detail.FullName;
            ViewBag.userPhone = detail.Phone;
            ViewBag.userID = userId;

            return View();
        }


        [HttpPost]
        public JsonResult RateRequest(DHL form)
        {
            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //Uri baseAddress = new Uri("http://wsbexpress.dhl.com/rest/sndpt/RateRequest");
                string strDhLRateRequest = "";
                if (ApplicationDevelopment == "True")
                {
                    strDhLRateRequest = @"http://wsbexpress.dhl.com/rest/sndpt/RateRequest";
                }
                else
                {
                    strDhLRateRequest = @"http://wsbexpress.dhl.com/rest/gbl/RateRequest";
                }
                Uri baseAddress = new Uri(strDhLRateRequest);

                var userId = User.Identity.GetUserId();
                HttpClient client = new HttpClient();
                client.BaseAddress = baseAddress;

                DHLForm RateRequestMdl = RateRequestParam(form);
                string data = JsonConvert.SerializeObject(RateRequestMdl.RateRequestForm);

                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(Username + ":" + Password);
                string val = System.Convert.ToBase64String(plainTextBytes);
                client.DefaultRequestHeaders.Add("Authorization", "Basic " + val);

                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var response = client.PostAsync(client.BaseAddress, content).Result;
                client.DefaultRequestHeaders.ConnectionClose = true;

                var dataResponse = response.Content.ReadAsStringAsync();

                DHLForm ObjIntegrateDHLModels = JsonConvert.DeserializeObject<DHLForm>(dataResponse.Result);

                var DHLLogReq = Service.EMCS.DHL.DHLLogRequestInsert(0, 0, "RateRequest", data, userId);
                foreach (var item in ObjIntegrateDHLModels.RateResponse.Provider)
                {
                    foreach (var itemdata in item.Notification)
                    {
                        var DHLLogResp = Service.EMCS.DHL.DHLLogResponseInsert(DHLLogReq.DHLLogRequestID, "", itemdata.Code, itemdata.Message, userId);
                    }
                }

                return Json(ObjIntegrateDHLModels, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                DHLForm ObjIntegrateDHLModels_Err = new DHLForm();
                //List<RateResponse> ListRateResp_Err = new List<RateResponse>();
                RateResponse RateResp_Err = new RateResponse();

                List<Provider> ListProv_Err = new List<Provider>();
                Provider Prov_Err = new Provider();

                List<Notification> ListNotif_Err = new List<Notification>();
                Notification Notif_Err = new Notification();
                Notif_Err.Message = err.InnerException.InnerException.Message.ToString();
                ListNotif_Err.Add(Notif_Err);

                Prov_Err.Notification = ListNotif_Err;
                ListProv_Err.Add(Prov_Err);

                RateResp_Err.Provider = ListProv_Err;
                //ListRateResp_Err.Add(RateResp_Err);
                ObjIntegrateDHLModels_Err.RateResponse = RateResp_Err;

                return Json(ObjIntegrateDHLModels_Err, JsonRequestBehavior.AllowGet);
            }
        }

        public DHLForm RateRequestParam(DHL form)
        {
            DHLForm RateRequestMdl = new DHLForm();

            RateRequestForm ListRateRequestForm = new RateRequestForm();
            RateRequest ListRateRequest = new RateRequest();
            ListRateRequest.ClientDetails = null;

            RequestedShipment ListRequestedShipment = new RequestedShipment();
            ListRequestedShipment.DropOffType = form.DropOffType;
            ListRequestedShipment.ShipTimestamp = form.ShipTimestamp;
            ListRequestedShipment.UnitOfMeasurement = form.UnitOfMeasurement;
            ListRequestedShipment.Content = form.Content;
            ListRequestedShipment.PaymentInfo = form.PaymentInfo;
            ListRequestedShipment.NextBusinessDay = form.NextBusinessDay;
            ListRequestedShipment.Account = form.Account;

            Ship ListShip = new Ship();
            //ListShip.Shipper = new List<ListShipper>();
            //ListShip.Recipient = new List<ListRecipient>();

            Shipper ListShipper = new Shipper();
            ListShipper.City = form.ShipperCity;
            ListShipper.PostalCode = form.ShipperPostalCode;
            ListShipper.CountryCode = form.ShipperCountryCode;

            Recipient ListRecipient = new Recipient();
            ListRecipient.City = form.RecipientCity;
            ListRecipient.PostalCode = form.RecipientPostalCode;
            ListRecipient.CountryCode = form.RecipientCountryCode;

            Packages ListPackages = new Packages();
            ListPackages.RequestedPackages = new List<RequestedPackage>();

            List<RequestedPackage> ListRequestedPackage = new List<RequestedPackage>();
            RequestedPackage ObjRequestedPackage = new RequestedPackage();
            Weight ListWeight = new Weight();
            Dimensions ListDimensions = new Dimensions();

            foreach (var ar in form.RequestedPackages)
            {
                var NumberPackage = ar.Number;
                var ValuesPackage = ar.Weight;
                var LengthPackage = ar.Length;
                var WidthPackage = ar.Width;
                var HeightPackage = ar.Height;

                ListWeight.Value = ValuesPackage;
                ListDimensions.Length = LengthPackage;
                ListDimensions.Width = WidthPackage;
                ListDimensions.Height = HeightPackage;

                ObjRequestedPackage.number = NumberPackage;
                ObjRequestedPackage.Weight = ListWeight;
                ObjRequestedPackage.Dimensions = ListDimensions;

                ListRequestedPackage.Add(ObjRequestedPackage);
            }
            ListPackages.RequestedPackages = ListRequestedPackage;

            ListShip.Shipper = ListShipper;
            ListShip.Recipient = ListRecipient;
            ListRequestedShipment.Ship = ListShip;

            ListRequestedShipment.Packages = ListPackages;
            ListRateRequest.RequestedShipment = ListRequestedShipment;
            //RateRequestMdl.RateRequest.Add(ListRateRequest);

            ListRateRequestForm.RateRequest = ListRateRequest;
            RateRequestMdl.RateRequestForm = ListRateRequestForm;

            return RateRequestMdl;
        }

        [HttpPost]
        public JsonResult ShipmentRequest(App.Data.Domain.EMCS.DHL form)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                //Uri baseAddress = new Uri("http://wsbexpress.dhl.com/rest/sndpt/ShipmentRequest");
                string strDhLShipmentRequest = "";
                if (ApplicationDevelopment == "True")
                {
                    strDhLShipmentRequest = @"http://wsbexpress.dhl.com/rest/sndpt/ShipmentRequest";
                }
                else
                {
                    strDhLShipmentRequest = @"http://wsbexpress.dhl.com/rest/gbl/ShipmentRequest";
                }
                Uri baseAddress = new Uri(strDhLShipmentRequest);

                HttpClient client = new HttpClient();
                client.BaseAddress = baseAddress;

                App.Data.Domain.EMCS.DHLForm ShipmentRequestMdl = ShipmentRequestParam(form);
                string data = JsonConvert.SerializeObject(ShipmentRequestMdl.ShipmentRequestForm);

                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(Username + ":" + Password);
                string val = System.Convert.ToBase64String(plainTextBytes);
                client.DefaultRequestHeaders.Add("Authorization", "Basic " + val);

                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var response = client.PostAsync(client.BaseAddress, content).Result;
                client.DefaultRequestHeaders.ConnectionClose = true;

                var dataResponse = response.Content.ReadAsStringAsync();

                DHLForm ObjIntegrateDHLModels = JsonConvert.DeserializeObject<DHLForm>(dataResponse.Result);

                var vCode = "0";
                foreach (var item in ObjIntegrateDHLModels.ShipmentResponse.Notification)
                {
                    vCode = item.Code;
                }

                if (vCode == "0")
                {
                    var IdentityNumber = ObjIntegrateDHLModels.ShipmentResponse.ShipmentIdentificationNumber;
                    var ConfirmNumber = ObjIntegrateDHLModels.ShipmentResponse.DispatchConfirmationNumber;

                    var DhlShipmentSvc = Service.EMCS.DHL.DHLShipmentInsert(form, IdentityNumber, ConfirmNumber, userId);
                    var DhlRateSvc = Service.EMCS.DHL.DHLRateInsert(form, DhlShipmentSvc.DHLShipmentID, userId);
                    var DhlPackageSvc = Service.EMCS.DHL.DHLPackageInsert(form, DhlShipmentSvc.DHLShipmentID, userId);
                    var DhlTrackNumbSvc = Service.EMCS.DHL.DHLTrackingNumberInsert(ObjIntegrateDHLModels, DhlShipmentSvc.DHLShipmentID, userId);
                    var DhlUpdStatCiplSvc = Service.EMCS.DHL.DHLUpdateStatusCipl(DhlShipmentSvc.DHLShipmentID, "ONPROGRESS", userId);
                    var Sendmail = Service.EMCS.SvcShipmentDhl.DHLSendmailShipmentRequest(DhlShipmentSvc.DHLShipmentID);

                    foreach (var item in ObjIntegrateDHLModels.ShipmentResponse.LabelImage)
                    {
                        var DhlLabelImgSvc = Service.EMCS.DHL.DHLAttachmentInsert(item.LabelImageFormat, item.GraphicImage, DhlShipmentSvc.DHLShipmentID, userId);
                    }

                    var DHLLogReq = Service.EMCS.DHL.DHLLogRequestInsert(DhlShipmentSvc.DHLShipmentID, 0, "ShipmentRequest", data, userId);
                    foreach (var item in ObjIntegrateDHLModels.ShipmentResponse.Notification)
                    {
                        var DHLLogResp = Service.EMCS.DHL.DHLLogResponseInsert(DHLLogReq.DHLLogRequestID, "SUCCESS", item.Code, item.Message, userId);
                    }

                    return Json(ObjIntegrateDHLModels, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var DHLLogReq = Service.EMCS.DHL.DHLLogRequestInsert(0, 0, "ShipmentRequest", data, userId);
                    foreach (var item in ObjIntegrateDHLModels.ShipmentResponse.Notification)
                    {
                        var DHLLogResp = Service.EMCS.DHL.DHLLogResponseInsert(DHLLogReq.DHLLogRequestID, "ERROR", item.Code, item.Message, userId);
                    }

                    return Json(ObjIntegrateDHLModels, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception err)
            {
                DHLForm ObjIntegrateDHLModels_Err = new DHLForm();
                ShipmentResponse ShipmentResp_Err = new ShipmentResponse();

                List<NotificationResponse> ListNotif_Err = new List<NotificationResponse>();
                NotificationResponse Notif_Err = new NotificationResponse();
                Notif_Err.Message = "Exception : " + err.Message.ToString();
                ListNotif_Err.Add(Notif_Err);

                ShipmentResp_Err.Notification = ListNotif_Err;
                ObjIntegrateDHLModels_Err.ShipmentResponse = ShipmentResp_Err;

                return Json(ObjIntegrateDHLModels_Err, JsonRequestBehavior.AllowGet);
            }
        }

        public App.Data.Domain.EMCS.DHLForm ShipmentRequestParam(App.Data.Domain.EMCS.DHL form)
        {
            App.Data.Domain.EMCS.DHLForm ShipmentRequestMdl = new App.Data.Domain.EMCS.DHLForm();

            App.Data.Domain.EMCS.ShipmentRequestForm ListShipmentRequestForm = new App.Data.Domain.EMCS.ShipmentRequestForm();
            App.Data.Domain.EMCS.ShipmentRequest ListShipmentRequest = new App.Data.Domain.EMCS.ShipmentRequest();

            App.Data.Domain.EMCS.RequestedShipmentShip ListRequestedShipmentShip = new App.Data.Domain.EMCS.RequestedShipmentShip();
            ListRequestedShipmentShip.ShipTimestamp = form.ShipTimestamp;
            ListRequestedShipmentShip.PickupLocationCloseTime = form.PickupLocationCloseTime;
            ListRequestedShipmentShip.PickupLocation = form.PickupLocation;
            ListRequestedShipmentShip.SpecialPickupInstruction = form.SpecialPickupInstruction;
            ListRequestedShipmentShip.PaymentInfo = form.PaymentInfo;

            //----- SHIPMENT INFO
            App.Data.Domain.EMCS.ShipmentInfo ListShipmentInfo = new App.Data.Domain.EMCS.ShipmentInfo();
            ListShipmentInfo.DropOffType = form.DropOffType;
            ListShipmentInfo.ServiceType = form.ServiceType;
            ListShipmentInfo.Account = form.Account;
            ListShipmentInfo.Currency = form.Currency;
            ListShipmentInfo.UnitOfMeasurement = form.UnitOfMeasurement;
            ListShipmentInfo.PackagesCount = form.PackagesCount;
            ListShipmentInfo.LabelType = form.LabelType;
            ListShipmentInfo.LabelTemplate = form.LabelTemplate;

            ListRequestedShipmentShip.ShipmentInfo = ListShipmentInfo;

            //----- INTERNATIONAL DETAIL
            App.Data.Domain.EMCS.InternationalDetail ListInternationalDetail = new App.Data.Domain.EMCS.InternationalDetail();
            ListInternationalDetail.Content = form.Content;

            App.Data.Domain.EMCS.Commodities ListCommodities = new App.Data.Domain.EMCS.Commodities();
            ListCommodities.Description = form.CommoditiesDescription;
            ListCommodities.CountryOfManufacture = form.CommoditiesCountryOfManufacture;
            ListCommodities.Quantity = form.CommoditiesQuantity;
            ListCommodities.UnitPrice = form.PackagesPrice;
            ListCommodities.CustomsValue = form.PackagesPrice;

            ListInternationalDetail.Commodities = ListCommodities;
            ListRequestedShipmentShip.InternationalDetail = ListInternationalDetail;

            //----- SHIP
            App.Data.Domain.EMCS.ShipShipment ListShipShipment = new App.Data.Domain.EMCS.ShipShipment();

            App.Data.Domain.EMCS.ShipperShipment ListShipperShipment = new App.Data.Domain.EMCS.ShipperShipment();
            App.Data.Domain.EMCS.Contact ListContactShipper = new App.Data.Domain.EMCS.Contact();
            ListContactShipper.PersonName = form.ShipperPersonName;
            ListContactShipper.CompanyName = form.ShipperCompanyName;
            ListContactShipper.PhoneNumber = form.ShipperPhoneNumber;
            ListContactShipper.EmailAddress = form.ShipperEmailAddress;

            App.Data.Domain.EMCS.Address ListAddressShipper = new App.Data.Domain.EMCS.Address();
            ListAddressShipper.StreetLines = form.ShipperStreetLines;
            ListAddressShipper.City = form.ShipperCity;
            ListAddressShipper.PostalCode = form.ShipperPostalCode;
            ListAddressShipper.CountryCode = form.ShipperCountryCode;

            App.Data.Domain.EMCS.RegistrationNumbers ListRegistrationNumbers = new App.Data.Domain.EMCS.RegistrationNumbers();
            ListRegistrationNumbers.RegistrationNumber = new List<App.Data.Domain.EMCS.RegistrationNumber>();

            List<App.Data.Domain.EMCS.RegistrationNumber> ListRegistrationNumber = new List<App.Data.Domain.EMCS.RegistrationNumber>();
            App.Data.Domain.EMCS.RegistrationNumber ObjRegistrationNumber = new App.Data.Domain.EMCS.RegistrationNumber();
            ObjRegistrationNumber.NumberTypeCode = form.RegistrationNumberCode;
            ObjRegistrationNumber.Number = form.RegistrationNumber;
            ObjRegistrationNumber.NumberIssuerCountryCode = form.RegistrationNumberCountryCode;
            ListRegistrationNumber.Add(ObjRegistrationNumber);

            ListRegistrationNumbers.RegistrationNumber = ListRegistrationNumber;

            ListShipperShipment.Contact = ListContactShipper;
            ListShipperShipment.Address = ListAddressShipper;
            ListShipperShipment.RegistrationNumbers = ListRegistrationNumbers;

            App.Data.Domain.EMCS.RecipientShipment ListRecipientShipment = new App.Data.Domain.EMCS.RecipientShipment();
            App.Data.Domain.EMCS.Contact ListContactRecipient = new App.Data.Domain.EMCS.Contact();
            ListContactRecipient.PersonName = form.RecipientPersonName;
            ListContactRecipient.CompanyName = form.RecipientCompanyName;
            ListContactRecipient.PhoneNumber = form.RecipientPhoneNumber;
            ListContactRecipient.EmailAddress = form.RecipientEmailAddress;

            App.Data.Domain.EMCS.Address ListAddressRecipient = new App.Data.Domain.EMCS.Address();
            ListAddressRecipient.StreetLines = form.RecipientStreetLines;
            ListAddressRecipient.City = form.RecipientCity;
            ListAddressRecipient.PostalCode = form.RecipientPostalCode;
            ListAddressRecipient.CountryCode = form.RecipientCountryCode;

            ListRecipientShipment.Contact = ListContactRecipient;
            ListRecipientShipment.Address = ListAddressRecipient;

            ListShipShipment.Shipper = ListShipperShipment;
            ListShipShipment.Recipient = ListRecipientShipment;
            ListRequestedShipmentShip.Ship = ListShipShipment;

            //----- PACKAGE SHIPMENT
            App.Data.Domain.EMCS.PackagesShipment ListPackagesShipment = new App.Data.Domain.EMCS.PackagesShipment();
            ListPackagesShipment.RequestedPackages = new List<App.Data.Domain.EMCS.RequestedPackageShipment>();

            List<App.Data.Domain.EMCS.RequestedPackageShipment> ListRequestedPackageShipment = new List<App.Data.Domain.EMCS.RequestedPackageShipment>();
            App.Data.Domain.EMCS.RequestedPackageShipment ObjRequestedPackageShipment = new App.Data.Domain.EMCS.RequestedPackageShipment();
            App.Data.Domain.EMCS.Dimensions ListDimensions = new App.Data.Domain.EMCS.Dimensions();

            foreach (var datalist in form.RequestedPackages)
            {
                var NumberPackage = datalist.Number;
                var InsuredValue = datalist.InsuredValue;
                var ValuesPackage = datalist.Weight;
                var LengthPackage = datalist.Length;
                var WidthPackage = datalist.Width;
                var HeightPackage = datalist.Height;
                var CustomerReferences = datalist.CustomerReferences;

                ListDimensions.Length = LengthPackage;
                ListDimensions.Width = WidthPackage;
                ListDimensions.Height = HeightPackage;

                ObjRequestedPackageShipment.Number = NumberPackage;
                ObjRequestedPackageShipment.InsuredValue = InsuredValue;
                ObjRequestedPackageShipment.Weight = ValuesPackage;
                ObjRequestedPackageShipment.Dimensions = ListDimensions;
                ObjRequestedPackageShipment.CustomerReferences = CustomerReferences;

                ListRequestedPackageShipment.Add(ObjRequestedPackageShipment);
            }
            ListPackagesShipment.RequestedPackages = ListRequestedPackageShipment;
            ListRequestedShipmentShip.Packages = ListPackagesShipment;

            ListShipmentRequest.RequestedShipment = ListRequestedShipmentShip;
            ListShipmentRequestForm.ShipmentRequest = ListShipmentRequest;
            ShipmentRequestMdl.ShipmentRequestForm = ListShipmentRequestForm;

            return ShipmentRequestMdl;
        }

        /*
        [HttpPost]
        public JsonResult CheckAPIOthers()
        {
            var client = new RestClient("http://devapps.trakindo.co.id:8025/TUService.svc/GetEmpFamilyDataByETLDate?startDate=20220101&endDate=20220110");
            //client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);
            var dataResponse = response.Content;

            return Json(dataResponse, JsonRequestBehavior.AllowGet);
        }
        */

        /*
        [HttpPost]
        public JsonResult TrackingRequest(DHL form)
        {
            var userId = User.Identity.GetUserId();
            var DHLTrackingShipmentCheck = Service.EMCS.DHL.DHLTrackingShipmentCheckStatus(form.DHLShipmentID, userId);
            var DHLTrackingShipmentCheckStatus = DHLTrackingShipmentCheck.TrackingStat;

            if (DHLTrackingShipmentCheckStatus == "PROCESS")
            {
                //var client = new RestClient("https://wsbexpress.dhl.com/rest/gbl/TrackingRequest");
                ////client.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
                //client.Timeout = -1;                
                //var request = new RestRequest(Method.POST);

                var client = new RestClient("http://wsbexpress.dhl.com");
                var request = new RestRequest("/rest/gbl/TrackingRequest", Method.POST);
                var body = @"{
                        " + "\n" +
                    @"  ""trackShipmentRequest"": {
                        " + "\n" +
                    @"    ""trackingRequest"": {
                        " + "\n" +
                    @"      ""TrackingRequest"": {
                        " + "\n" +
                    @"        ""Request"": {
                        " + "\n" +
                    @"          ""ServiceHeader"": {
                        " + "\n" +
                    @"            ""MessageTime"": ""2021-11-02T00:17:20Z"",
                        " + "\n" +
                    @"            ""MessageReference"": ""TEST Trakindo check tracking prod""
                        " + "\n" +
                    @"          }
                        " + "\n" +
                    @"        },
                        " + "\n" +
                    @"        ""AWBNumber"": {
                        " + "\n" +
                    @"          ""ArrayOfAWBNumberItem"": 5118003892
                        " + "\n" +
                    @"        },
                        " + "\n" +
                    @"        ""LevelOfDetails"": ""ALL_CHECKPOINTS"",
                        " + "\n" +
                    @"        ""PiecesEnabled"": ""B""
                        " + "\n" +
                    @"      }
                        " + "\n" +
                    @"    }
                        " + "\n" +
                    @"  }
                        " + "\n" +
                    @"}";

                request.AddHeader("Authorization", "Basic dHJha2luZG91dGFJRDpOITVoTCQ0alheMG4=");
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                string testmessage = "test";

                RestResponse iresponse = (RestResponse)client.Execute(request);

                try
                {
                    //var response = iresponse.Content; 
                    var dataResponse = iresponse.Content;

                    string strstatus = iresponse.ResponseStatus.ToString();
                    string strcode = iresponse.StatusCode.ToString();
                    testmessage = testmessage + " :: second" + " :: " + strstatus + " :: " + strcode;

                    return Json(testmessage, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    string strCode = iresponse.ResponseStatus.ToString();
                    string strErrExp = iresponse.ErrorException.Message.ToString();

                    string err = strCode + " :: " + ex.Message + " :: " + strErrExp;
                    return Json(err, JsonRequestBehavior.AllowGet);
                }
            }
            else if (DHLTrackingShipmentCheckStatus == "NOTFOUND")
            {
                return Json("Shipment ID Not Found.", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("Transaction number has been delivered.", JsonRequestBehavior.AllowGet);
            }
        }
        */

        /*
        [HttpPost]
        public JsonResult TrackingRequest(DHL form)
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            
            Uri baseAddress = new Uri("http://wsbexpress.dhl.com/rest/gbl/TrackingRequest");

            HttpClient client = new HttpClient();
            client.BaseAddress = baseAddress;

            DHLForm RateRequestMdl = TrackingRequestParam(form);
            string data = JsonConvert.SerializeObject(RateRequestMdl.trackShipmentRequest);

            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(Username + ":" + Password);
            string val = System.Convert.ToBase64String(plainTextBytes);
            client.DefaultRequestHeaders.Add("Authorization", "Basic " + val);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");            

            var post = client.PostAsync(client.BaseAddress, content);
            //client.DefaultRequestHeaders.ConnectionClose = true;

            try
            {
                //post.Wait();
                var response = post.Result;
                var dataResponse = response.Content.ReadAsStringAsync().Result;
                client.DefaultRequestHeaders.ConnectionClose = true;

                return Json(dataResponse, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                string err = "exc2 - " + e.InnerException.InnerException.Message.ToString();
                
                return Json(err, JsonRequestBehavior.AllowGet);
            }
            //catch (AggregateException e)
            //{
            //    string err = "exc - ";
            //    foreach (Exception ie in e.InnerExceptions)
            //    {
            //        Console.WriteLine("{0}: {1}", ie.GetType().Name, ie.Message);
            //        err = err + ie.GetType().Name.ToString() + " :: " + ie.Message.ToString() + " =1= ";
            //    }
            //    return Json(err, JsonRequestBehavior.AllowGet);
            //}
        }
        */
        
        [HttpPost]
        public JsonResult TrackingRequest(DHL form)
        {
            var userId = User.Identity.GetUserId();
            var DHLTrackingShipmentCheck = Service.EMCS.DHL.DHLTrackingShipmentCheckStatus(form.DHLShipmentID, userId);
            var DHLTrackingShipmentCheckStatus = DHLTrackingShipmentCheck.TrackingStat;

            if (DHLTrackingShipmentCheckStatus == "PROCESS")
            {
                try
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    //Uri baseAddress = new Uri("http://wsbexpress.dhl.com/rest/gbl/TrackingRequest");
                    //Uri baseAddress = new Uri("http://wsbexpress.dhl.com/rest/sndpt/TrackingRequest");
                    string strDhLTrackingRequest = "";
                    if (ApplicationDevelopment == "True")
                    {
                        strDhLTrackingRequest = @"http://wsbexpress.dhl.com/rest/sndpt/TrackingRequest";
                    }
                    else
                    {
                        strDhLTrackingRequest = @"http://wsbexpress.dhl.com/rest/gbl/TrackingRequest";
                    }
                    Uri baseAddress = new Uri(strDhLTrackingRequest);

                    HttpClient client = new HttpClient();
                    client.BaseAddress = baseAddress;

                    DHLForm RateRequestMdl = TrackingRequestParam(form);
                    string data = JsonConvert.SerializeObject(RateRequestMdl.trackShipmentRequest);

                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(Username + ":" + Password);
                    string val = System.Convert.ToBase64String(plainTextBytes);
                    client.DefaultRequestHeaders.Add("Authorization", "Basic " + val);

                    StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                    var response = client.PostAsync(client.BaseAddress, content).Result;
                    client.DefaultRequestHeaders.ConnectionClose = true;
                    var dataResponse = response.Content.ReadAsStringAsync();

                    DHLForm ObjIntegrateDHLModels = JsonConvert.DeserializeObject<DHLForm>(dataResponse.Result);

                    string strTrackingStat = ObjIntegrateDHLModels.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Status.ActionStatus;
                    if (strTrackingStat == "Success")
                    {
                        var DHLTrackingShipmentSvc = Service.EMCS.DHL.DHLTrackingShipmentInsert(ObjIntegrateDHLModels, form.DHLShipmentID, userId);
                        var DHLTrackingShipmentID = DHLTrackingShipmentSvc.DHLTrackingShipmentID;
                        var DHLTrackingShipmentEventSvc = Service.EMCS.DHL.DHLTrackingShipmentEventInsert(ObjIntegrateDHLModels, DHLTrackingShipmentID, userId);
                        var DHLTrackingShipmentPieceSvc = Service.EMCS.DHL.DHLTrackingShipmentPieceInsert(ObjIntegrateDHLModels, DHLTrackingShipmentID, userId);
                        var DHLTrackingShipmentPieceEventSvc = Service.EMCS.DHL.DHLTrackingShipmentPieceEventInsert(ObjIntegrateDHLModels, DHLTrackingShipmentID, userId);
                        var DHLUpdateStatusCipl = Service.EMCS.DHL.DHLTrackingShipmentCheckStatus(form.DHLShipmentID, userId);

                        //----Insert Log
                        var DHLLogReq = Service.EMCS.DHL.DHLLogRequestInsert(0, DHLTrackingShipmentID, "TrackingRequest", data, userId);
                        var DHLLogResp = Service.EMCS.DHL.DHLLogResponseInsert(DHLLogReq.DHLLogRequestID, "SUCCESS", "", "", userId);

                        return Json(ObjIntegrateDHLModels, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //----Insert Log
                        var itemcode = ObjIntegrateDHLModels.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Status.Condition.ArrayOfConditionItem.ConditionCode;
                        var itemmsg = ObjIntegrateDHLModels.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Status.Condition.ArrayOfConditionItem.ConditionData;

                        var DHLLogReq = Service.EMCS.DHL.DHLLogRequestInsert(0, 0, "TrackingRequest", data, userId);
                        var DHLLogResp = Service.EMCS.DHL.DHLLogResponseInsert(DHLLogReq.DHLLogRequestID, "ERROR", itemcode.ToString(), itemmsg.ToString(), userId);

                        return Json(ObjIntegrateDHLModels, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception err)
                {
                    return Json(err.InnerException.InnerException.Message.ToString(), JsonRequestBehavior.AllowGet);
                }
            }
            else if (DHLTrackingShipmentCheckStatus == "NOTFOUND")
            {               
                return Json("Shipment ID Not Found.", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("Transaction number has been delivered.", JsonRequestBehavior.AllowGet);
            }
            
        }
        

        public DHLForm TrackingRequestParam(DHL form)
        {
            DHLForm RateRequestMdl = new DHLForm();

            TrackShipmentRequestForm ListTrackShipmentRequestForm = new TrackShipmentRequestForm();
            TrackShipmentRequest ListTrackShipmentRequest = new TrackShipmentRequest();
            TrackingRequest ListTrackingRequest = new TrackingRequest();

            TrackingRequest2 ListTrackingRequest2 = new TrackingRequest2();
            ListTrackingRequest2.LevelOfDetails = form.LevelOfDetails;
            ListTrackingRequest2.PiecesEnabled = form.PiecesEnabled;

            Request ListRequest = new Request();
            ServiceHeader ListServiceHeader = new ServiceHeader();
            ListServiceHeader.MessageReference = form.MessageReference;
            ListServiceHeader.MessageTime = form.MessageTime;

            AWBNumber ListAWBNumber = new AWBNumber();
            ListAWBNumber.ArrayOfAWBNumberItem = form.AWBNumber;

            ListRequest.ServiceHeader = ListServiceHeader;
            ListTrackingRequest2.Request = ListRequest;
            ListTrackingRequest2.AWBNumber = ListAWBNumber;

            ListTrackingRequest.TrackingRequest2 = ListTrackingRequest2;
            ListTrackShipmentRequest.trackingRequest = ListTrackingRequest;
            ListTrackShipmentRequestForm.trackShipmentRequest = ListTrackShipmentRequest;

            RateRequestMdl.trackShipmentRequest = ListTrackShipmentRequestForm;

            return RateRequestMdl;
        }

    }
}