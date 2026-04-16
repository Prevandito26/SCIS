using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using App.Data;
using App.Data.Domain;
using App.Data.Domain.DTS;
using App.Service.Master;
using App.Web.App_Start;
using App.Web.Helper.Service.DTS;
using Newtonsoft.Json;
using TheArtOfDev.HtmlRenderer.PdfSharp;
using MasterAccesories = App.Service.DTS.MasterAccesories;
using MasterCustomers = App.Service.DTS.MasterCustomers;
using MasterDistrict = App.Service.DTS.MasterDistrict;
using MasterProvince = App.Service.DTS.MasterProvince;
using MasterSubDistrict = App.Service.DTS.MasterSubDistrict;
using MasterUsers = App.Service.DTS.MasterUsers;
using MasterVendor = App.Service.DTS.MasterVendor;

namespace App.Web.Controllers.DTS
{
    public partial class DtsController
    {

        private readonly string ServerMapPath = "~/Upload/DTS/deliveryrequisition/";
        //private readonly IConverter _converter;

        //public DtsController(IConverter converter) {
        //    _converter = converter;
        //}

        public ActionResult CreateDeliveryRequisition()
        {
            var userId = User.Identity.GetUserId();
            var userData = Service.DTS.DeliveryRequisition.GetDetailUser(userId);

            ViewBag.CountNotifAll = Service.DTS.DeliveryRequisition.CountNotifAll(userId, false);
            ViewBag.TitleHeader = "Create DR";
            ViewBag.userFullName = userData.FullName.ToUpper();
            ViewBag.userPhone = userData.Phone;
            ViewBag.userID = userId;

            return View("v3/CreateDeliveryRequisition");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult DeliveryRequisitionListV1()
        {
            ViewBag.IsAdminDTS = AuthorizeAcces.AllowCreated;
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            Session["AllowRead_DeliveryRequisition"] = AuthorizeAcces.AllowRead;
            Session["AllowCreated_DeliveryRequisition"] = AuthorizeAcces.AllowCreated;
            Session["AllowUpdated_DeliveryRequisition"] = AuthorizeAcces.AllowUpdated;
            Session["AllowDeleted_DeliveryRequisition"] = AuthorizeAcces.AllowDeleted;

            var userID = User.Identity.GetUserId();
            var Detail = Service.DTS.DeliveryRequisition.GetDetailUser(userID);
            ViewBag.userFullName = Detail.FullName;
            ViewBag.userPhone = Detail.Phone;
            ViewBag.userID = userID;

            return View();
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public ActionResult DeliveryRequisitionList()
        {
            ViewBag.IsAdminDTS = AuthorizeAcces.AllowCreated;
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            Session["AllowRead_DeliveryRequisition"] = AuthorizeAcces.AllowRead;
            Session["AllowCreated_DeliveryRequisition"] = AuthorizeAcces.AllowCreated;
            Session["AllowUpdated_DeliveryRequisition"] = AuthorizeAcces.AllowUpdated;
            Session["AllowDeleted_DeliveryRequisition"] = AuthorizeAcces.AllowDeleted;

            var userID = User.Identity.GetUserId();
            var Detail = Service.DTS.DeliveryRequisition.GetDetailUser(userID);
            ViewBag.userFullName = Detail.FullName;
            ViewBag.userPhone = Detail.Phone;
            ViewBag.userID = userID;

            return View("v2/DeliveryRequisitionList");
        }

        [HttpPost]
        [ValidateInput(false)]
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public JsonResult DeliveryRequisitionProccessForm(DeliveryRequisitionRef formColl)
        {
            var userId = User.Identity.GetUserId();
            var UserName = UserInfo.EmployeeName;
            if (Service.DTS.DeliveryRequisition.GetRoleDRApproval(formColl.ID, userId))
            {
                var ResultReqHp = EmailRecipients.ValidateInputHtmlInjection(formColl.ReqHp, "`^<>");
                var ResultSales1Hp = EmailRecipients.ValidateInputHtmlInjection(formColl.Sales1Hp, "`^<>");
                var ResultSales2Hp = EmailRecipients.ValidateInputHtmlInjection(formColl.Sales2Hp, "`^<>");
                var ResultPicName = EmailRecipients.ValidateInputHtmlInjection(formColl.PicName, "`^<>");
                var ResultPicHP = EmailRecipients.ValidateInputHtmlInjection(formColl.PicHP, "`^<>");
                var ResultCustAddress = EmailRecipients.ValidateInputHtmlInjection(formColl.CustAddress, "`^<>");
                var ResultOrigin = EmailRecipients.ValidateInputHtmlInjection(formColl.Origin, "`^<>");
                var ResultTermOfDelivery = EmailRecipients.ValidateInputHtmlInjection(formColl.TermOfDelivery, "`^<>");
                var ResultSupportingOfDelivery =
                    EmailRecipients.ValidateInputHtmlInjection(formColl.SupportingOfDelivery, "`^<>");
                var ResultIncoterm = EmailRecipients.ValidateInputHtmlInjection(formColl.Incoterm, "`^<>");
                var ResultTransportation = EmailRecipients.ValidateInputHtmlInjection(formColl.Transportation, "`^<>");
                var ResultRequestNotes = EmailRecipients.ValidateInputHtmlInjection(formColl.RequestNotes, "`^<>");

                // if (!ResultReqHp)
                // {
                //     return JsonMessage("Please Enter a Valid Requester HP", 1, "i");
                // }
                // if (!ResultSales1Hp)
                // {
                //     return JsonMessage("Please Enter a Valid Sales HP 1", 1, "i");
                // }
                // if (!ResultSales2Hp)
                // {
                //     return JsonMessage("Please Enter a Valid Sales HP 2", 1, "i");
                // }
                // if (!ResultPicName)
                // {
                //     return JsonMessage("Please Enter a Valid Customer PIC Name", 1, "i");
                // }
                // if (!ResultPicHP)
                // {
                //     return JsonMessage("Please Enter a Valid Customer PIC HP", 1, "i");
                // }
                // if (!ResultCustAddress)
                // {
                //     return JsonMessage("Please Enter a Valid Destination", 1, "i");
                // }
                // if (!ResultOrigin)
                // {
                //     return JsonMessage("Please Enter a Valid Origin", 1, "i");
                // }
                // if (!ResultTermOfDelivery)
                // {
                //     return JsonMessage("Please Enter a Valid Term of Delivery Others", 1, "i");
                // }
                // if (!ResultSupportingOfDelivery)
                // {
                //     return JsonMessage("Please Enter a Valid Supporting of Delivery Others", 1, "i");
                // }
                // if (!ResultIncoterm)
                // {
                //     return JsonMessage("Please Enter a Valid Transportation service arrangement Others", 1, "i");
                // }
                // if (!ResultTransportation)
                // {
                //     return JsonMessage("Please Enter a Valid Transportation Others", 1, "i");
                // }
                // if (!ResultRequestNotes)
                // {
                //     return JsonMessage("Please Enter a Valid Notes", 1, "i");
                // }

                var rd = HttpContext.Request.RequestContext.RouteData;
                var appUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');

                var whiteList = appUrl + "/" + rd.GetRequiredString("controller") + "/" +
                                "DeliveryRequisitionProccessForm";
                var url = Request.Url.AbsoluteUri;
                if (whiteList == url)
                {
                    var formType = formColl.formType;
                    formColl.ExpectedTimeLoading = string.IsNullOrEmpty(formColl.ExpectedTimeLoading.ToString())
                        ? DateTime.Now
                        : formColl.ExpectedTimeLoading;
                    formColl.ExpectedTimeArrival = string.IsNullOrEmpty(formColl.ExpectedTimeArrival.ToString())
                        ? DateTime.Now
                        : formColl.ExpectedTimeArrival;
                    formColl.Province = Service.DTS.DeliveryRequisition.GetTerritoryName(formColl.Province, "Provinsi");
                    formColl.Kabupaten =
                        Service.DTS.DeliveryRequisition.GetTerritoryName(formColl.Kabupaten, "Kabupaten");
                    formColl.Kecamatan =
                        Service.DTS.DeliveryRequisition.GetTerritoryName(formColl.Kecamatan, "Kecamatan");
                    var header = new DeliveryRequisition();
                    header = formColl.CastToDR();
                    var ReqNameAccess = UserAcces.GetUserRoles(userId);
                    if (header.ReqName.ToLower() == UserName.ToLower() && ReqNameAccess != null)
                    {
                        if (formType != "I")
                        {
                            var _hDR = Service.DTS.DeliveryRequisition.GetId(Convert.ToInt64(formColl.ID));
                            header.ID = _hDR.ID;
                            header.KeyCustom = _hDR.KeyCustom;
                            header.CreateBy = _hDR.CreateBy;
                            header.CreateDate = _hDR.CreateDate;
                            header.CreateDate = _hDR.CreateDate;
                            header.SupportingDocument = _hDR.SupportingDocument;
                            header.SupportingDocument1 = _hDR.SupportingDocument1;
                            header.SupportingDocument2 = _hDR.SupportingDocument2;
                            header.ReqID = _hDR.ReqID;
                            header.ReqName = _hDR.ReqName;
                            header.ReqHp = _hDR.ReqHp;
                        }

                        if (Request.ContentType.Contains("multipart/form-data"))
                        {
                            var strJson = Request.Form["detailUnits"];
                            if (strJson != null && strJson != "")
                                formColl.detailUnits =
                                    JsonConvert.DeserializeObject<List<DeliveryRequisitionUnit>>(strJson);
                            if (formType == "U")
                            {
                                var files = new List<DeliveryRequisitionAttachment>();

                                for (var i = 0;
                                     Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DR_Id"] != null;
                                     i++)
                                {
                                    var result = DoUpload(Request.Files[$"deliveryRequisitionAttachmentRef.{i}.file"],
                                        null, header.ID.ToString());

                                    var newFile = new DeliveryRequisitionAttachment
                                    {
                                        CreatedAt = DateTime.Now,
                                        DocumentName =
                                            Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentName"],
                                        DocumentType =
                                            Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentType"],
                                        FileName = Request.Form[$"deliveryRequisitionAttachmentRef.{i}.FileName"],
                                        DR_Id = header.ID,
                                        DocumentURL = result.Item1
                                            ? result.Item2.ToString()
                                            : Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentURL"],
                                        CreatedBy = UserName
                                    };
                                    files.Add(newFile);
                                }

                                if (files.Any())
                                    Service.DTS.DeliveryRequisition.UploadDrAttachment(files, header.ID);

                                //Insert CVA Log
                                Service.DTS.DeliveryRequisition.InsertCVALog(header.ID);
                            }
                        }

                        var detailUnits = formColl.detailUnits;
                        return DeliveryRequisitionProccess(formType, header, detailUnits);
                    }

                    return Json(new { result = "failed", ErrorMessage = "Unauthorised" });
                }

                return Json(new { result = "failed", ErrorMessage = "Unauthorised" });
            }

            return Json(new { result = "failed", ErrorMessage = "Unauthorised" });
        }


        [HttpPost]
        public JsonResult DeliveryRequisitionProccess(string formType, DeliveryRequisition item,
            List<DeliveryRequisitionUnit> detailUnits)
        {
            var DRID = item.ID;
            item.ReRouted = false;
            item.RefNo = (item.RefNo ?? "").Trim();
            if (formType == "U")
            {
                var header = Service.DTS.DeliveryRequisition.GetId(DRID);

                var item_Reroute = new DeliveryRequisition_Reroute();

                if (header.Status == "request rerouted")
                {
                    if (item.RefNoType == "STR" || item.RefNoType == "DI")
                        return JsonMessage("Please Input SO # to Change STR # DR Re-Route", 1, "i");

                    item_Reroute = Service.DTS.DeliveryRequisition_Reroute.RerouteForm(header);

                    item_Reroute.NewCustName = item.CustName;
                    item_Reroute.NewPicName = item.PicName;
                    item_Reroute.NewPicHP = item.PicHP;
                    item_Reroute.NewCustAddress = item.CustAddress;
                    item_Reroute.NewRefNo = item.RefNo;
                    item_Reroute.NewRefNoType = item.RefNoType;
                    item_Reroute.TermOfDelivery = item.TermOfDelivery;
                    item_Reroute.SupportingOfDelivery = item.SupportingOfDelivery;
                    item_Reroute.Incoterm = item.Incoterm;
                    item_Reroute.Transportation = item.Transportation;
                    item_Reroute.ModaTransport = item.ModaTransport;

                    Service.DTS.DeliveryRequisition_Reroute.crud(item_Reroute);
                }

                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    var noOfRowDeleted = db.DbContext.Database
                        .ExecuteSqlCommand("Update DeliveryRequisitionUnit SET Refno ='" + item.RefNo +
                                           "' where HeaderId=" + DRID);
                }


                ViewBag.crudMode = formType;
                var res = 0;
                if (header.Status == "request rerouted")
                {
                    header.CustID = item.CustID;
                    header.CustName = item.CustName;
                    header.PicName = item.PicName;
                    header.PicHP = item.PicHP;
                    header.PicEmail = item.PicEmail;
                    header.PicName2 = item.PicName2;
                    header.PicHp2 = item.PicHp2;
                    header.PicEmail2 = item.PicEmail2;
                    header.CustAddress = item.CustAddress;
                    header.RefNo = item.RefNo;
                    header.RefNoType = item.RefNoType;
                    header.Province = item.Province;
                    header.Kabupaten = item.Kabupaten;
                    header.Kecamatan = item.Kecamatan;
                    header.RequestNotes = item.RequestNotes;
                    header.Status = "rerouted";
                    header.ReRouted = true;
                    header.TermOfDelivery = item.TermOfDelivery;
                    header.SupportingOfDelivery = item.SupportingOfDelivery;
                    header.Incoterm = item.Incoterm;
                    header.Transportation = item.Transportation;
                    header.ModaTransport = item.ModaTransport;
                    res = Service.DTS.DeliveryRequisition.crudreroute(formType, header, detailUnits, item_Reroute);
                }
                else
                {
                    if (header.Status == "draft" || header.Status == "revise") header = item;
                    if (item.Status == "draft" || item.Status == "revise") header = item;
                    // header.SupportingOfDelivery = item.SupportingOfDelivery;
                    // header.Incoterm = item.Incoterm;
                    res = Service.DTS.DeliveryRequisition.crud(formType, item, detailUnits);
                }

                if (res > 0)
                {
                    if (header.Status == "revised" && item.Status == "revised") {
                        Service.DTS.DeliveryRequisition.UpdateReviseLog(header.ID);
                    }

                    if (item.Status == "request rerouted" || header.Status == "request rerouted")
                        sendingEmailDR(item.Status, item.ID, "SUBMIT_REROUTE");
                    else if (item.Status == "rerouted" || header.Status == "rerouted")
                        sendingEmailDR(item.Status, item.ID, "SUBMIT_REROUTE");
                    else if ((item.Status != "draft" || header.Status != "request rerouted" ||
                              item.Status != "rerouted") &&
                             item.Status != "revise" && item.Status != "reject" && 
                             header.Status != "request rerouted")
                        sendingEmailDR(item.Status, item.ID);
                    header.ID = res;
                    return JsonCRUDMessage(ViewBag.crudMode, header);
                }

                return Json(new { Status = 1, Msg = "Failed Update data" }, JsonRequestBehavior.DenyGet);
            }
            else
            {
                //var item = formColl;
                var res = Service.DTS.DeliveryRequisition.crud(formType, item, detailUnits);
                if (res > 0)
                {
                    ViewBag.crudMode = formType;
                    var header = Service.DTS.DeliveryRequisition.GetId(res);
                    if (Request.ContentType.Contains("multipart/form-data"))
                    {
                        var result = DoUpload(Request.Files["SDOC"], null, header.ID.ToString());

                        if (result.Item1) header.SupportingDocument = result.Item2.ToString();

                        result = DoUpload(Request.Files["SDOC1"], null, header.ID.ToString());
                        if (result.Item1) header.SupportingDocument1 = result.Item2.ToString();

                        result = DoUpload(Request.Files["SDOC2"], null, header.ID.ToString());
                        if (result.Item1) header.SupportingDocument2 = result.Item2.ToString();

                        Service.DTS.DeliveryRequisition.crud(header, "U");
                    }

                    if (item.Status != "draft") sendingEmailDR(item.Status, item.ID);
                    return JsonCRUDMessage(ViewBag.crudMode, header);
                }

                return Json(new { Status = 1, Msg = "Failed save data" }, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public JsonResult DeliveryRequisitionSave()
        {
            return null;
        }

        public ActionResult DeliveryRequisitionPage()
        {
            PaginatorBoot.Remove("SessionTRN");
            return DeliveryRequisitionPageXt();
        }

        public ActionResult DeliveryRequisitionPageXt()
        {
            Func<DeliveryRequisitionFilter, List<DeliveryRequisition>> func = delegate(DeliveryRequisitionFilter filter)
            {
                var param = Request["params"];
                if (!string.IsNullOrEmpty(param))
                {
                    var ser = new JavaScriptSerializer();
                    filter = ser.Deserialize<DeliveryRequisitionFilter>(param);
                }

                var list = Service.DTS.DeliveryRequisition.GetListFilter(filter);
                return list.ToList();
            };

            var paging = PaginatorBoot.Manage("SessionTRN", func).Pagination.ToJsonResult();
            return Json(paging, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeliveryRequisitionIncomingPage()
        {
            PaginatorBoot.Remove("SessionTRN");
            return DeliveryRequisitionIncomingPageXt();
        }

        public ActionResult DeliveryRequisitionIncomingPageXt()
        {
            Func<DeliveryRequisitionFilter, List<DeliveryRequisition>> func = delegate(DeliveryRequisitionFilter filter)
            {
                var param = Request["params"];
                if (!string.IsNullOrEmpty(param))
                {
                    var ser = new JavaScriptSerializer();
                    filter = ser.Deserialize<DeliveryRequisitionFilter>(param);
                }

                var list = Service.DTS.DeliveryRequisition.GetListFilter(filter);
                return list.ToList();
            };

            var paging = PaginatorBoot.Manage("SessionTRN", func).Pagination.ToJsonResult();
            return Json(paging, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public JsonResult DeliveryRequisitionDelete(DeliveryRequisition formColl)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                if (Service.DTS.DeliveryRequisition.GetRoleDRApproval(formColl.ID, userId))
                {
                    var ID = formColl.ID;
                    var item = Service.DTS.DeliveryRequisition.GetId(ID);
                    Service.DTS.DeliveryRequisition.delete(item);
                    return JsonCRUDMessage("D");
                }

                return Json(new { result = "failed", message = "Unauthorized" }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { result = "failed", message = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        public FileResult DownloadToExcelDeliveryRequisition(string guid)
        {
            return Session[guid] as FileResult;
        }

        public ActionResult DownloadDeliveryRequisition(DeliveryRequisitionFilter filter)
        {
            var guid = Guid.NewGuid();
            var data = new DownloadDRController();
            Session[guid.ToString()] = data.DownloadToExcel(filter);
            return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult getMasterUser(string key)
        {
            var item = MasterUsers.GetListFilter(key);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public JsonResult GetMasterEmployee(string key)
        {
            var item = MasterUsers.GetEmployeeListFilter(key);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterDivisionName(string key)
        {
            var item = MasterUsers.GetFilterDivisionName(key);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterEmployeeBranchManager(string key, string location, string division)
        {
            var item = MasterUsers.GetBranchManagerByLocation(key, location, division);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterEmployeePpsr(string key, string soNumber, string refType, string location)
        {
            var item = MasterUsers.GetPpsr(key, soNumber, refType, location);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterEmployeePssr(string key, string location, string division)
        {
            var item = MasterUsers.GetPssr(key, location, division);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterEmployeeScc(string key, string location, string division)
        {
            var item = MasterUsers.GetScc(key, location, division);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMasterEmployeeService(string key, string location, string division)
        {
            var item = MasterUsers.GetService(key, location, division);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSerialNumber(long HeaderId)
        {
            var item = Service.DTS.DeliveryRequisitionUnit.GetListByHeaderID(HeaderId);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAccessories()
        {
            try
            {
                var data = MasterAccesories.GetList();
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAccessoriesUnitByHeaderId(long HeaderID)
        {
            try
            {
                var data = MasterAccesories.GetAccesoriesUnitList(HeaderID);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SaveAccesories(AccessoriesData AccessoriesData)
        {
            try
            {
                string AccId;

                AccId = MasterAccesories.SaveAccesories(AccessoriesData);

                return Json(new { status = "SUCCESS", result = AccId }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { status = "FAILED", result = e.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult AccesoriesDelete(int Id)
        {
            try
            {
                var data = MasterAccesories.AccesoriesDelete(Id);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getMasterVendor()
        {
            try
            {
                var data = MasterVendor.GetListFilter();
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllVendor(string search)
        {
            try
            {
                var data = MasterVendor.GetAllVendor(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getMasterCustomer(string key)
        {
            var item = MasterCustomers.GetListFilter(key);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateVendor(int HeaderID, int RefItemId, long dataselected)
        {
            try
            {
                var data = MasterVendor.UpdateVendorName(HeaderID, RefItemId, dataselected);
                return Json(new { status = "SUCCESS", result = "SUCCESS" }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        public JsonResult GetSelectVendorByHeaderId(int HeaderID, int RefItemId)
        {
            try
            {
                var data = MasterVendor.GetSelectVendorByHeaderId(HeaderID, RefItemId);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        public JsonResult getMasterProvince(string key)
        {
            var item = MasterProvince.GetListFilter(key);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getMasterDistrict(string key, string provinsiId)
        {
            var item = MasterDistrict.GetListFilter(key, provinsiId);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getMasterSubDistrict(string key, string districtId)
        {
            var item = MasterSubDistrict.GetListFilter(key, districtId);
            return Json(item, JsonRequestBehavior.AllowGet);
        }

        public void sendingEmailDR(long HeaderId, string MailCode, long LogId)
        {
            sendingEmailDR("", HeaderId, MailCode, LogId);
        }

        public void sendingEmailDR(long HeaderId, string MailCode)
        {
            sendingEmailDR("", HeaderId, MailCode);
        }

        public void sendingEmailDR(string type = "new", long HeaderId = 0, string MailCode = "", long LogId = 0)
        {
            if (MailCode == null || MailCode == "")
            {
                if (type == "submit" || type == "revised")
                    MailCode = "SUBMIT_DR";
                else if (type == "reject")
                    MailCode = "REJECT_DR";
                else if (type == "complete")
                    MailCode = "COMPLETE_DR";
                else if (type == "complete_updated")
                    MailCode = "COMPLETE_DR_UPDATED";
                else if (type == "approve")
                    MailCode = "APPROVE_DR";
                else if (type == "revise")
                    MailCode = "REVISE_DR";
                else if (type == "request rerouted")
                    MailCode = "SUBMIT_REROUTE";
                else if (type == "rerouted")
                    MailCode = "COMPLETE_REROUTE";
                else if (type == "rerouted_dr") MailCode = "REROUTE_DR";
            }

            try
            {
                Service.DTS.DeliveryRequisition.SendDBMail(HeaderId, "DR", MailCode, LogId);
                if (type == "submit" && MailCode == "SUBMIT_DR") sendingEmailDR("submit-requestor", HeaderId, "SUBMIT_DR_REQUESTOR");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
        }

        public void sendingEmail(string type = "new", string customKey = "", string origin = "",
            string destination = "", string unitType = "", string timeDeparture = "", string requestor = "",
            string reqID = "", string unit = "", string DINo = "", string cust_name = "")
        {
            var emailUrl = ConfigurationManager.AppSettings["EmailUrl"];
            //string emailTos = ConfigurationManager.AppSettings["ErrorEmailTo"];
            var emailTos = "teddy.sinaga@trakindo.co.id";
            //string emailTos = "baharuddin@iforce.co.id";
            var creatorDetail = Service.DTS.DeliveryRequisition.GetDetailUser(reqID);
            var json = "";

            if (type == "new" || type == "draft" || type == "submit")
            {
                json = "{\"KeyValues\":" +
                       "[" +
                       "{\"Key\":\"origin\",\"Value\":\"" + origin + "\"}," +
                       "{\"Key\":\"destination\",\"Value\":\"" + destination + "\"}," +
                       "{\"Key\":\"unitType\",\"Value\":\"" + unitType + "\"}," +
                       "{\"Key\":\"timeDeparture\",\"Value\":\"" + timeDeparture + "\"}," +
                       "{\"Key\":\"requestor\",\"Value\":\"" + requestor + "\"}," +
                       "{\"Key\":\"id\",\"Value\":\"" + customKey + "\"}," +
                       "{\"Key\":\"cust_name\",\"Value\":\"" + cust_name + "\"}," +
                       "{\"Key\":\"unit\",\"Value\":\"" + unit + "\"}" +
                       "]," +
                       "\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-new\"}";
                //"\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-new-modif\"}";
            }
            else if (type == "reject")
            {
                emailTos = creatorDetail.Email;
                json = "{\"KeyValues\":" +
                       "[" +
                       "{\"Key\":\"origin\",\"Value\":\"" + origin + "\"}," +
                       "{\"Key\":\"destination\",\"Value\":\"" + destination + "\"}," +
                       "{\"Key\":\"unitType\",\"Value\":\"" + unitType + "\"}," +
                       "{\"Key\":\"timeDeparture\",\"Value\":\"" + timeDeparture + "\"}," +
                       "{\"Key\":\"requestor\",\"Value\":\"" + requestor + "\"}," +
                       "{\"Key\":\"id\",\"Value\":\"" + customKey + "\"}," +
                       "{\"Key\":\"cust_name\",\"Value\":\"" + cust_name + "\"}," +
                       "{\"Key\":\"unit\",\"Value\":\"" + unit + "\"}" +
                       "]," +
                       "\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-reject\"}";
                //"\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-reject-modif\"}";
            }
            else if (type == "complete")
            {
                emailTos = creatorDetail.Email;
                json = "{\"KeyValues\":" +
                       "[" +
                       "{\"Key\":\"origin\",\"Value\":\"" + origin + "\"}," +
                       "{\"Key\":\"destination\",\"Value\":\"" + destination + "\"}," +
                       "{\"Key\":\"unitType\",\"Value\":\"" + unitType + "\"}," +
                       "{\"Key\":\"timeDeparture\",\"Value\":\"" + timeDeparture + "\"}," +
                       "{\"Key\":\"requestor\",\"Value\":\"" + requestor + "\"}," +
                       "{\"Key\":\"id\",\"Value\":\"" + customKey + "\"}," +
                       "{\"Key\":\"cust_name\",\"Value\":\"" + cust_name + "\"}," +
                       "{\"Key\":\"unit\",\"Value\":\"" + unit + "\"}," +
                       "{\"Key\":\"dino\",\"Value\":\"" + DINo + "\"}" +
                       "]," +
                       //"\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-complete-modif\"}";
                       "\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-complete\"}";
            }
            else if (type == "approve")
            {
                emailTos = creatorDetail.Email;
                json = "{\"KeyValues\":" +
                       "[" +
                       "{\"Key\":\"origin\",\"Value\":\"" + origin + "\"}," +
                       "{\"Key\":\"destination\",\"Value\":\"" + destination + "\"}," +
                       "{\"Key\":\"unitType\",\"Value\":\"" + unitType + "\"}," +
                       "{\"Key\":\"timeDeparture\",\"Value\":\"" + timeDeparture + "\"}," +
                       "{\"Key\":\"requestor\",\"Value\":\"" + requestor + "\"}," +
                       "{\"Key\":\"id\",\"Value\":\"" + customKey + "\"}," +
                       "{\"Key\":\"cust_name\",\"Value\":\"" + cust_name + "\"}," +
                       "{\"Key\":\"unit\",\"Value\":\"" + unit + "\"}," +
                       "{\"Key\":\"dino\",\"Value\":\"" + DINo + "\"}" +
                       "]," +
                       //"\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-approve-modif\"}";
                       "\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-approve\"}";
            }
            else if (type == "revise")
            {
                emailTos = creatorDetail.Email;
                json = "{\"KeyValues\":" +
                       "[" +
                       "{\"Key\":\"origin\",\"Value\":\"" + origin + "\"}," +
                       "{\"Key\":\"destination\",\"Value\":\"" + destination + "\"}," +
                       "{\"Key\":\"unitType\",\"Value\":\"" + unitType + "\"}," +
                       "{\"Key\":\"timeDeparture\",\"Value\":\"" + timeDeparture + "\"}," +
                       "{\"Key\":\"requestor\",\"Value\":\"" + requestor + "\"}," +
                       "{\"Key\":\"cust_name\",\"Value\":\"" + cust_name + "\"}," +
                       "{\"Key\":\"id\",\"Value\":\"" + customKey + "\"}," +
                       "{\"Key\":\"unit\",\"Value\":\"" + unit + "\"}" +
                       "]," +
                       //"\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-revised-modif\"}";
                       "\"To\":\"" + emailTos + "\",\"Cc\":\"\",\"Tag\":\"dts-revised\"}";
            }

            var client = new WebClient();
            client.Headers[HttpRequestHeader.ContentType] = "application/json";
            try
            {
                var response = client.UploadString(emailUrl, json);
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }

        public JsonResult GetStatusDR(long Id)
        {
            var header = Service.DTS.DeliveryRequisition.GetStatusDR(Id);
            var details = new List<DeliveryRequisitionUnitRef>();
            var result = Json(new { header, details }, JsonRequestBehavior.AllowGet);
            return result;
        }

        public JsonResult GetDRExist(string refNo)
        {
            var header = Service.DTS.DeliveryRequisition.GetDRExistDetail(refNo);
            var details = new List<DeliveryRequisitionUnitRef>();
            var result = Json(new { header, details }, JsonRequestBehavior.AllowGet);
            return result;
        }

        public JsonResult GetDRRerouteHistory(string KeyCustom)
        {
            var header = Service.DTS.DeliveryRequisition_Reroute.GetDRRerouteHistory(KeyCustom);
            var details = new List<DeliveryRequisitionUnitRef>();
            var result = Json(new { header, details }, JsonRequestBehavior.AllowGet);
            return result;
        }

        public JsonResult GetDRReferenceRerouteNo(string number, long ID)
        {
            var header = new DeliveryRequisitionRef();
            var details = new List<DeliveryRequisitionUnitRef>();
            try
            {
                var items = Service.DTS.DeliveryRequisition.GetReferenceReroute(number);

                var db = new DTSContext();
                var refnoSAP = items.First();
                var tb = db.DeliveryRequisition;
                var HeaderDR = tb.ToList().Where(i => i.ID == ID).FirstOrDefault();

                if (HeaderDR != null)
                {
                    header.ID = HeaderDR.ID;
                    header.Sales1ID = HeaderDR.Sales1ID;
                    header.Sales1Name = HeaderDR.Sales1Name;
                    header.Sales1Hp = HeaderDR.Sales1Hp;
                    header.ExpectedTimeArrival = HeaderDR.ExpectedTimeArrival;
                    header.ExpectedTimeLoading = HeaderDR.ExpectedTimeLoading;
                    header.Status = HeaderDR.Status;
                    header.Origin = HeaderDR.Origin;
                    header.RequestNotes = HeaderDR.RequestNotes;
                    header.SupportingDocument = HeaderDR.SupportingDocument;
                    header.SupportingDocument1 = HeaderDR.SupportingDocument1;
                    header.SupportingDocument2 = HeaderDR.SupportingDocument2;
                    header.SupportingDocument3 = HeaderDR.SupportingDocument3;
                }

                header.RefNo = number;
                header.CustID = refnoSAP.CustID;
                header.CustName = refnoSAP.CustName;
                header.CustAddress = refnoSAP.CustAddress;
                header.PicName = refnoSAP.PicName;
                header.PicHP = refnoSAP.PicHP;
                header.RefNoType = refnoSAP.RefNoType;
                var Detail = db.DeliveryRequisitionUnit;
                var Detailitem = Detail.ToList().Where(i => i.HeaderID == ID).ToList();
                foreach (var item in Detailitem)
                    details.Add(new DeliveryRequisitionUnitRef
                    {
                        RefNo = item.RefNo,
                        RefItemId = item.RefItemId,
                        Model = item.Model,
                        SerialNumber = item.SerialNumber,
                        Batch = item.Batch,
                        Checked = 1,
                        Selectable = 0
                    });

                var result = Json(new { header, details }, JsonRequestBehavior.AllowGet);
                return result;
            }
            catch (Exception ex)
            {
                var result = Json(new { header, details, message = ex.Message }, JsonRequestBehavior.AllowGet);
                return result;
            }
        }

        public JsonResult GetHistoryReroute(string keyType, string number)
        {
            var header = new DeliveryRequisition_Reroute();

            try
            {
                var items = Service.DTS.DeliveryRequisition_Reroute.GetDRRerouteHistory(number);

                var db = new DTSContext();
                var tb = db.DeliveryRequisition_Reroute;
                var Demobilization = tb.ToList().Where(i => i.RefNo == number).FirstOrDefault();

                if (items != null && items.Count() > 0) header = items.First();

                var result = Json(new { header }, JsonRequestBehavior.AllowGet);
                return result;
            }
            catch (Exception ex)
            {
                var result = Json(new { header, message = ex.Message }, JsonRequestBehavior.AllowGet);
                return result;
            }
        }


        public JsonResult GetDRReferenceNo(string keyType, string number)
        {
            var header = new DeliveryRequisitionRef();
            var details = new List<DeliveryRequisitionUnitRef>();
            try
            {
                if (keyType == "DI" || keyType == "STR" || keyType == "STO" || keyType == "PO" || keyType == "SO")
                {
                    var items = Service.DTS.DeliveryRequisition.GetReference(keyType, number);

                    var db = new DTSContext();
                    var tb = db.DeliveryRequisition;
                    var Demobilization = tb.ToList().Where(i => i.RefNo == number).FirstOrDefault();
                    if (Demobilization != null && Demobilization.IsDemob == true)
                        foreach (var item in items)
                        {
                            item.Checked = 0;
                            item.Selectable = 1;
                        }

                    if (items != null && items.Count() > 0)
                    {
                        header = items.First();
                        header.RefNoDateString = header.RefNoDate != null ? ConvertDateTostring(header.RefNoDate) : "";
                        if (header.RefType == "SO")
                        {
                            header.SoNo = header.RefNo;
                            header.SoDate = header.RefNoDate;
                        }
                        else if (header.RefType == "STR")
                        {
                            header.STRNo = header.RefNo;
                            header.STRDate = header.RefNoDate;
                        }
                        else if (header.RefType == "STO")
                        {
                            header.STONo = header.RefNo;
                            header.STODate = header.RefNoDate;
                        }
                        else if (keyType == "DI")
                        {
                            header.DINo = header.RefNo;
                            header.DIDate = header.RefNoDate;
                        }

                        foreach (var item in items)
                            details.Add(new DeliveryRequisitionUnitRef
                            {
                                RefNo = item.RefNo,
                                RefItemId = item.ItemId,
                                Model = item.Model,
                                SerialNumber = item.SerialNumber,
                                Batch = item.Batch,
                                Checked = item.Checked,
                                Selectable = item.Selectable,
                                Ddp = item.Ddp,
                                ShipmentRoute = item.ShipmentRoute,
                                VesselText = item.VesselText
                            });
                    }
                }

                var result = Json(new { header, details }, JsonRequestBehavior.AllowGet);
                return result;
            }
            catch (Exception ex)
            {
                var result = Json(new { header, details, message = ex.Message }, JsonRequestBehavior.AllowGet);
                return result;
            }
        }

        public JsonResult GenerateCVAPdf(long id) {
            try {
                var items = Service.DTS.DeliveryRequisition.GetCVA(id);

                var isNotiz = items.Any(x => x.TDID == "NOTE");

                if(items == null || items.Count() < 1){
                    var data = Json(new { status = 0, message = $"CVA not exist with ID {id}!" }, JsonRequestBehavior.AllowGet);
                    return data;
                } else if (!isNotiz) {
                    var data = Json(new { status = 0, message = $"CVA not exist with ID {id}!" }, JsonRequestBehavior.AllowGet);
                    return data;
                }
                else {
                    var drnum = items.FirstOrDefault().DR_Number;
                    var sonum = items.FirstOrDefault().SO_Number;
                    var cust = items.FirstOrDefault().CustomerName;
                    var salesName = items.FirstOrDefault().SalesName;
                    var cva = "";
                    var countzatwtb = 0;

                    foreach (var item in items) {
                        if (item.ZATWTB != null && item.ZATWTB != "") {
                            countzatwtb++;
                            if (countzatwtb == 1) {
                                cva += $"<p><b>{item.ZATWTB}</b></p><br>";
                            }
                            else if (countzatwtb == items.Count()) {
                                cva += $"<br><p><b>{item.ZATWTB}</b></p>";
                            }
                            else {
                                cva += $"<br><p><b>{item.ZATWTB}</b></p><br>";
                            }
                        }

                        if (item.CVA != null && item.CVA != "") {
                            string pattern = @"(?=\b\d{1,2}\.\s)";
                            string[] splitText = Regex.Split(item.CVA, pattern);

                            foreach (string part in splitText) {
                                if (!string.IsNullOrWhiteSpace(part)) {
                                    string cleanedPart = part.TrimEnd('.');
                                    if (!string.IsNullOrWhiteSpace(cleanedPart)) {
                                        cva += $"<p>{cleanedPart}</p>";

                                    }
                                }
                            }
                        }
                    }


                    var appUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');
                    string headerImageUrl = $"{appUrl}/Images/header_email.png";

                    //string htmlContent = $@"
                    //<html>
                    //    <head>
                    //        <style>
                    //            body {{ font-family: Arial, sans-serif; margin: 20px; }}
                    //            .header {{ text-align: center; margin-bottom: 20px; }}
                    //            .header img {{ max-width: 100%; height: auto; }}
                    //            .content p {{ margin: 10px 0; line-height: 1.5; }}
                    //        </style>
                    //    </head>
                    //    <body>
                    //        <div class='header'>
                    //            <img src='{headerImageUrl}' alt='Header Image'>
                    //        </div>
                    //        <div class='content'>
                    //            <p><b>DR Number:</b> {drnum}</p>
                    //            <p><b>SO Number:</b> {sonum}</p>
                    //            <p><b>Customer Name:</b> {cust}</p>
                    //            <p><b>Sales Name:</b> {salesName}</p>
                    //            <br>
                    //            {cva}
                    //        </div>
                    //    </body>
                    //</html>";


                    //string htmlContent = $@"
                    //<html>
                    //    <head>
                    //        <style>
                    //            @page {{
                    //                margin: 70px 20px;
                    //            }}
                    //            body {{
                    //                font-family: Arial, sans-serif;
                    //                margin: 0;
                    //            }}
                    //            .header {{
                    //                position: fixed;
                    //                top: 0;
                    //                left: 0;
                    //                width: 100%;
                    //                text-align: center;
                    //                height: 50px;
                    //            }}
                    //            .header img {{
                    //                max-width: 100%;
                    //                height: auto;
                    //            }}
                    //            .content {{
                    //                margin-top: 40px;
                    //                line-height: 1.5;
                    //            }}
                    //            table {{
                    //                width: 100%;
                    //                border-collapse: collapse;
                    //                margin-bottom: 20px;
                    //                page-break-inside: avoid; /* Mencegah tabel terpotong */
                    //            }}
                    //            td {{
                    //                padding: 5px;
                    //                vertical-align: top;
                    //            }}
                    //            td.label {{
                    //                width: 20%;
                    //                text-align: left;
                    //                font-weight: bold;
                    //                padding-right: 10px;
                    //            }}
                    //            td.value {{
                    //                width: 80%;
                    //                text-align: left;
                    //            }}
                    //            .section {{
                    //                page-break-inside: avoid; /* Mencegah div atau blok konten terpotong */
                    //                margin-bottom: 20px;
                    //            }}
                    //        </style>
                    //    </head>
                    //    <body>
                    //        <div class='header'>
                    //            <img src='{headerImageUrl}' alt='Header Image'>
                    //        </div>
                    //        <div class='content'>
                    //            <div class='section'>
                    //                <table>
                    //                    <tr>
                    //                        <td class='label'>DR Number</td>
                    //                        <td>:</td>
                    //                        <td class='value'>{drnum}</td>
                    //                    </tr>
                    //                    <tr>
                    //                        <td class='label'>SO Number</td>
                    //                        <td>:</td>
                    //                        <td class='value'>{sonum}</td>
                    //                    </tr>
                    //                    <tr>
                    //                        <td class='label'>Customer Name</td>
                    //                        <td>:</td>
                    //                        <td class='value'>{cust}</td>
                    //                    </tr>
                    //                    <tr>
                    //                        <td class='label'>Sales Name</td>
                    //                        <td>:</td>
                    //                        <td class='value'>{salesName}</td>
                    //                    </tr>
                    //                </table>
                    //            </div>
                    //            <div class='section'>
                    //                {cva}
                    //            </div>
                    //        </div>
                    //    </body>
                    //</html>";

                    string htmlContent = $@"
                    <html>
                        <head>
                            <style>
                                @page {{
                                    margin: 70px 20px;
                                }}
                                body {{
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                }}
                                .header {{
                                    position: fixed;
                                    top: 0;
                                    left: 0;
                                    width: 100%;
                                    text-align: center;
                                    height: 50px;
                                }}
                                .header img {{
                                    max-width: 100%;
                                    height: auto;
                                }}
                                .content {{
                                    margin-top: 40px;
                                    line-height: 1.5;
                                }}
                                table {{
                                    width: 100%;
                                    border-collapse: collapse;
                                    margin-bottom: 20px;
                                    page-break-inside: avoid; /* Mencegah tabel terpotong */
                                }}
                                td {{
                                    padding: 5px;
                                    vertical-align: top;
                                }}
                                td.label {{
                                    width: 20%;
                                    text-align: left;
                                    font-weight: bold;
                                    padding-right: 10px;
                                }}
                                td.value {{
                                    width: 80%;
                                    text-align: left;
                                }}
                                .section {{
                                    page-break-inside: avoid; /* Mencegah div atau blok konten terpotong */
                                    margin-bottom: 20px;
                                }}
                            </style>
                        </head>
                        <body>
                            <div class='content'>
                                <div class='section'>
                                    <table>
                                        <tr>
                                            <td class='label'>DR Number</td>
                                            <td>:</td>
                                            <td class='value'>{drnum}</td>
                                        </tr>
                                        <tr>
                                            <td class='label'>SO Number</td>
                                            <td>:</td>
                                            <td class='value'>{sonum}</td>
                                        </tr>
                                        <tr>
                                            <td class='label'>Customer Name</td>
                                            <td>:</td>
                                            <td class='value'>{cust}</td>
                                        </tr>
                                        <tr>
                                            <td class='label'>Sales Name</td>
                                            <td>:</td>
                                            <td class='value'>{salesName}</td>
                                        </tr>
                                    </table>
                                </div>
                                <div class='section'>
                                    {cva}
                                </div>
                            </div>
                        </body>
                    </html>";


                    string destinationFileName = $"CVA-{drnum}.pdf";


                    //XImage headerImage = DownloadImage(headerImageUrl);
                    //XImage footerImage = XImage.FromFile(footerImagePath);

                    byte[] pdfBytes;
                    using (var pdfDocument = PdfGenerator.GeneratePdf(htmlContent, PdfSharp.PageSize.A4)) {
                        //foreach (PdfPage page in pdfDocument.Pages) {
                        //    using (var gfx = XGraphics.FromPdfPage(page)) {
                        //        gfx.DrawImage(headerImage, 0, 0, page.Width, 50);
                        //        //gfx.DrawImage(footerImage, 0, page.Height - 50, page.Width, 50); 
                        //    }
                        //}

                        using (var memoryStream = new MemoryStream()) {
                            pdfDocument.Save(memoryStream);
                            pdfBytes = memoryStream.ToArray();  
                        }
                    }

                    var fileToUpload = new MemoryPostedFile(pdfBytes, "application/pdf", "GeneratedFile.pdf");

                    var result = UploadFileFromByteArray(pdfBytes, destinationName: destinationFileName, id: id.ToString(), _type: "DR");

                    var newFile = new DeliveryRequisitionAttachment {
                        CreatedAt = DateTime.Now,
                        DocumentName = "CVA",
                        DocumentType = "Approval",
                        FileName = destinationFileName,
                        DR_Id = id,
                        DocumentURL = result.Item1 ? result.Item2.ToString() : $"Upload/DTS/deliveryrequisition/24399/CVA-DR-{id}.pdf",
                        CreatedBy = "System"
                    };

                    Service.DTS.DeliveryRequisition.UploadDrCVAAttachment(newFile);

                    var data = Json(new { status = 1, message = "Success!", app =  appUrl}, JsonRequestBehavior.AllowGet);
                    return data;
                }
            }
            catch (Exception ex) {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //private XImage DownloadImage(string imageUrl) {
        //    using (var httpClient = new HttpClient()) {
        //        var imageBytes = httpClient.GetByteArrayAsync(imageUrl).Result;
        //        return XImage.FromStream(() => new MemoryStream(imageBytes));
        //    }
        //}


        public JsonResult GetCVA(long id) {
            try {
                var items = Service.DTS.DeliveryRequisition.GetCVA(id);

                if(items != null && items.Count() > 0) {
                    var drnum = items.FirstOrDefault().DR_Number;
                    var sonum = items.FirstOrDefault().SO_Number;
                    var cust = items.FirstOrDefault().CustomerName;
                    var salesName = items.FirstOrDefault().SalesName;
                    //var cva = new List<string>();

                    //foreach (var item in items) {
                    //    cva.Add(item.ZATWTB);

                    //    if (item.CVA != null && item.CVA != "") {
                    //        string pattern = @"(?=\d+\.\s)";
                    //        string[] splitText = Regex.Split(item.CVA, pattern);

                    //        foreach (string part in splitText) {
                    //            if (!string.IsNullOrWhiteSpace(part)) {
                    //                string cleanedPart = part.TrimEnd('.');
                    //                if (!string.IsNullOrWhiteSpace(cleanedPart)) {
                    //                    cva.Add(cleanedPart);
                    //                }
                    //            }
                    //        }
                    //    }
                    //}

                    var cva = "";

                    var countzatwtb = 0;

                    var isNotiz = items.Any(x => x.TDID == "NOTE");

                    if (isNotiz) {
                        foreach (var item in items) {
                            if (item.ZATWTB != null && item.ZATWTB != "") {
                                countzatwtb++;
                                if (countzatwtb == 1) {
                                    cva += $"<b>{item.ZATWTB}</b><br>";
                                }
                                else if (countzatwtb == items.Count()) {
                                    cva += $"<br><br><b>{item.ZATWTB}</b>";
                                }
                                else {
                                    cva += $"<br><br><b>{item.ZATWTB}</b><br><br>";
                                }
                            }

                            if (item.CVA != null && item.CVA != "") {
                                string pattern = @"(?=\b\d{1,2}\.\s)";
                                string[] splitText = Regex.Split(item.CVA, pattern);

                                foreach (string part in splitText) {
                                    if (!string.IsNullOrWhiteSpace(part)) {
                                        string cleanedPart = part.TrimEnd('.');
                                        if (!string.IsNullOrWhiteSpace(cleanedPart)) {
                                            //cva.Add(cleanedPart);

                                            cva += $"<br>{cleanedPart}";

                                        }
                                    }
                                }
                            }
                        }

                        var result = Json(new { status = 1, dr = drnum, so = sonum, customer = cust, sales = salesName, data = cva, message = "Success get CVA!" }, JsonRequestBehavior.AllowGet);
                        return result;
                    }
                    else {
                        foreach (var item in items) {
                            cva += $"<b>{item.ZATWTB}</b><br><br>";
                        }

                        var result = Json(new { status = 1, dr = drnum, so = sonum, customer = cust, sales = salesName, data = cva, message = "Success get CVA!" }, JsonRequestBehavior.AllowGet);
                        return result;
                    }
                }
                else {
                    var result = Json(new { status = 0, dr = "", so = "", customer = "", sales = "", data = "", message = $"CVA not exist with ID {id}" }, JsonRequestBehavior.AllowGet);
                    return result;
                }
                
            }
            catch (Exception ex) {
                var result = Json(new { status = 0, dr = "", so = "", customer = "", sales = "", data = "", message = ex.Message }, JsonRequestBehavior.AllowGet);
                return result;
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public JsonResult GetDRDetails(string number)
        {
            var userId = User.Identity.GetUserId();
            if (Service.DTS.DeliveryRequisition.GetRoleDRApproval(Convert.ToInt64(number), userId))
            {
                var DR = Service.DTS.DeliveryRequisition.GetId(Convert.ToInt64(number));
                var keyType = DR == null ? "SO" : DR.RefNoType;
                var header = Service.DTS.DeliveryRequisition.GetDataWithReference(keyType, number);
                var details = new List<DeliveryRequisitionUnitRef>();
                var files = new List<DeliveryRequisitionAttachment>();
                dynamic cvadata = null;

                if (header != null)
                {
                    header.RefNoDateString = header.RefNoDate != null ? ConvertDateTostring(header.RefNoDate) : "";
                    if (header.RefType == "SO")
                    {
                        header.SoNo = header.RefNo;
                        header.SoDate = header.RefNoDate;
                    }
                    else if (header.RefType == "STR")
                    {
                        header.STRNo = header.RefNo;
                        header.STRDate = header.RefNoDate;
                    }
                    else if (header.RefType == "STO")
                    {
                        header.STONo = header.RefNo;
                        header.STODate = header.RefNoDate;
                    }
                    else if (keyType == "DI")
                    {
                        header.DINo = header.RefNo;
                        header.DIDate = header.RefNoDate;
                    }

                    header.PicName2 = DR?.PicName2;
                    header.PicHp2 = DR?.PicHp2;
                    header.PicEmail2 = DR?.PicEmail2;
                    details = Service.DTS.DeliveryRequisitionUnit.GetList(header.ID.ToString(), keyType,
                        (header.RefNo ?? "").Trim());

                    files = Service.DTS.DeliveryRequisitionUnit.GetListFiles(header.ID);
                }

                var items = Service.DTS.DeliveryRequisition.GetCVA(Convert.ToInt64(number));

                if (items != null && items.Count() > 0) {
                    var drnum = items.FirstOrDefault().DR_Number;
                    var sonum = items.FirstOrDefault().SO_Number;
                    var cust = items.FirstOrDefault().CustomerName;
                    var salesName = items.FirstOrDefault().SalesName;
                    //var cva = new List<string>();
                    var cva = "";
                    var countzatwtb = 0;

                    var isNotiz = items.Any(x => x.TDID == "NOTE");

                    if (isNotiz) {
                        foreach (var item in items) {
                            if (item.ZATWTB != null && item.ZATWTB != "") {
                                countzatwtb++;
                                if (countzatwtb == 1) {
                                    cva += $"<b>{item.ZATWTB}</b><br>";
                                }
                                else if (countzatwtb == items.Count()) {
                                    cva += $"<br><br><b>{item.ZATWTB}</b>";
                                }
                                else {
                                    cva += $"<br><br><b>{item.ZATWTB}</b><br><br>";
                                }
                            }

                            if (item.CVA != null && item.CVA != "") {
                                string pattern = @"(?=\b\d{1,2}\.\s)";
                                string[] splitText = Regex.Split(item.CVA, pattern);

                                foreach (string part in splitText) {
                                    if (!string.IsNullOrWhiteSpace(part)) {
                                        string cleanedPart = part.TrimEnd('.');
                                        if (!string.IsNullOrWhiteSpace(cleanedPart)) {
                                            //cva.Add(cleanedPart);

                                            cva += $"<br>{cleanedPart}";

                                        }
                                    }
                                }
                            }
                        }

                        cvadata = new { status = 1, dr = drnum, so = sonum, customer = cust, sales = salesName, data = cva, message = "Success get CVA!" };
                    }
                    else {
                        foreach (var item in items) {
                            cva += $"<b>{item.ZATWTB}</b><br><br>";
                        }

                        cvadata = new { status = 1, dr = drnum, so = sonum, customer = cust, sales = salesName, data = cva, message = "Success get CVA!" };
                    }

                    
                }

                var fieldToBeRevised = Service.DTS.DeliveryRequisition.GetFieldToBeRevised(Convert.ToInt64(number));

                var result = Json(new { header, details, files, cvadata, fieldToBeRevised}, JsonRequestBehavior.AllowGet);
                return result;
            }
            else
            {
                var result = Json(new { }, JsonRequestBehavior.AllowGet);
                return result;
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionList")]
        public JsonResult GetDRUnits(long number)
        {
            var details = Service.DTS.DeliveryRequisitionUnit.GetListByHeaderID(number);
            return Json(details, JsonRequestBehavior.AllowGet);
        }
    }
}
