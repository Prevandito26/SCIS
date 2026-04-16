using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using App.Data;
using App.Data.Domain;
using App.Data.Domain.DTS;
using App.Service.Master;
using App.Web.App_Start;
using App.Web.Helper.Service.DTS;
using Newtonsoft.Json;

namespace App.Web.Controllers.DTS
{
    public partial class DtsController
    {
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult DeliveryRequisitionListAccV1()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            Session["AllowRead_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowRead;
            Session["AllowCreated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowCreated;
            Session["AllowUpdated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowUpdated;
            Session["AllowDeleted_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowDeleted;

            return View();
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult DeliveryRequisitionListAcc()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            Session["AllowRead_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowRead;
            Session["AllowCreated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowCreated;
            Session["AllowUpdated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowUpdated;
            Session["AllowDeleted_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowDeleted;

            return View("v2/DeliveryRequisitionListAcc");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult DeliveryRequisitionListView()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = false;
            ViewBag.AllowUpdate = false;
            ViewBag.AllowDelete = false;

            Session["AllowRead_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowRead;
            Session["AllowCreated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowCreated;
            Session["AllowUpdated_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowUpdated;
            Session["AllowDeleted_DeliveryRequisitionAcc"] = AuthorizeAcces.AllowDeleted;

            return View("v2/DeliveryRequisitionListAcc");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionListAcc")]
        [HttpPost]
        [ValidateInput(false)]
        public JsonResult DeliveryValidateProccess(DeliveryRequisition formColl)
        {
            var ResultRejectNote = EmailRecipients.ValidateInputHtmlInjection(formColl.RejectNote, "`^<>");

            if (!ResultRejectNote) return JsonMessage("Please Enter a Valid Notes", 1, "i");

            var rd = HttpContext.Request.RequestContext.RouteData;
            var appUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');

            var whiteList = appUrl + "/" + rd.GetRequiredString("controller") + "/" + "DeliveryValidateProccess";
            var url = Request.Url.AbsoluteUri;
            if (whiteList != url) return Json(new { status = 1, Msg = "Unauthorized" }, JsonRequestBehavior.DenyGet);

            ViewBag.crudMode = "U";
            var id = Request.Form["ID"];
            var status = Request.Form["type"] ?? "";
            var rejectNote = Request.Form["RejectNote"] ?? "";
            var referrence = Request.Form["Referrence"] ?? "";

            //field Revise
            var destinationField = Request.Form["FieldDestination"];
            var subDistField = Request.Form["FieldSubDistrict"];
            var distField = Request.Form["FieldDistrict"];
            var provinceField = Request.Form["FieldProvince"];
            var attachmentField = Request.Form["FieldAttachment"];
            var origin = Request.Form["FieldOrigin"];
            var ddp = Request.Form["FieldDdp"];
            var shiproute = Request.Form["FieldShipmmentRoute"];
            var transportationObligation = Request.Form["FieldTransportationObligation"];

            if (id != null)
            {
                var idData = Convert.ToInt64(id);
                var item = Service.DTS.DeliveryRequisition.GetId(idData);
                if (status == "Reject" && item.Status == "booked") item.IsDemob = true;
                if (item.Status == "rerouted")
                    item.Status = "request rerouted";
                else
                    item.Status = status.ToLower();

                item.OtherRecipients = formColl.OtherRecipients;
                item.OtherRecipientsComplete = formColl.OtherRecipientsComplete;
                item.ExpectedTimeLoading = formColl.ExpectedTimeLoading;
                item.ExpectedTimeArrival = formColl.ExpectedTimeArrival;
                item.ApprovalNotes = formColl.ApprovalNotes;
                if (item.Status.ToLower() == "reject" || item.Status.ToLower() == "revise")
                {
                    item.RejectNote = rejectNote;
                    item.ActivityTracking = "Rejected";
                    if (item.Status.ToLower() == "reject")
                        using (var db = new RepositoryFactory(new DTSContext()))
                        {
                            var noOfRowDeleted = db.DbContext.Database
                                .ExecuteSqlCommand("DELETE from DeliveryRequisitionUnit where HeaderId=" + item.ID);
                        }
                }

                if (item.Status.ToLower() == "approve")
                {
                    item.SendEmailToCkbBalikpapan = formColl.SendEmailToCkbBalikpapan;
                    item.SendEmailToCkbBanjarmasin = formColl.SendEmailToCkbBanjarmasin;
                    item.SendEmailToCkbCakungStandartKit = formColl.SendEmailToCkbCakungStandartKit;
                    item.SendEmailToCkbMakassar = formColl.SendEmailToCkbMakassar;
                    item.SendEmailToCkbSurabaya = formColl.SendEmailToCkbSurabaya;
                    item.SendEmailToCkbPontianak = formColl.SendEmailToCkbPontianak;
                    item.SendEmailToCkbSumatera = formColl.SendEmailToCkbSumatera;
                    item.RejectNote = rejectNote;
                    item.ActivityTracking = "Preparation";
                }

                item.ModaTransport = formColl.ModaTransport;

                item.SalesEmailAdditional = formColl.SalesEmailAdditional;


                //TU WAREHOUSE
                item.SendEmailToCakung = formColl.SendEmailToCakung;
                item.SendEmailToBalikPapan = formColl.SendEmailToBalikPapan;
                item.SendEmailToMakasar = formColl.SendEmailToMakasar;
                item.SendEmailToSurabaya = formColl.SendEmailToSurabaya;
                item.SendEmailToBanjarMasin = formColl.SendEmailToBanjarMasin;
                item.SendEmailToCileungsi = formColl.SendEmailToCileungsi;
                item.SendEmailToSumatera = formColl.SendEmailToSumatera;
                //TU CKB

                item.SendEmailToCkbSurabaya = formColl.SendEmailToCkbSurabaya;
                item.SendEmailToCkbMakassar = formColl.SendEmailToCkbMakassar;
                item.SendEmailToCkbCakungStandartKit = formColl.SendEmailToCkbCakungStandartKit;
                item.SendEmailToCkbBalikpapan = formColl.SendEmailToCkbBalikpapan;
                item.SendEmailToCkbBanjarmasin = formColl.SendEmailToCkbBanjarmasin;
                item.SendEmailToCkbPontianak = formColl.SendEmailToCkbPontianak;
                item.SendEmailToCkbSumatera = formColl.SendEmailToCkbSumatera;
                //TU Service           
                item.SendEmailToServiceTUAmbon = formColl.SendEmailToServiceTUAmbon;
                item.SendEmailToServiceTUGorontalo = formColl.SendEmailToServiceTUGorontalo;
                item.SendEmailToServiceTUGosowong = formColl.SendEmailToServiceTUGosowong;
                item.SendEmailToServiceTUMerauke = formColl.SendEmailToServiceTUMerauke;
                item.SendEmailToServiceTUSorong = formColl.SendEmailToServiceTUSorong;

                item.SendEmailToServiceTUJayapura = formColl.SendEmailToServiceTUJayapura;
                item.SendEmailToServiceTUKendari = formColl.SendEmailToServiceTUKendari;
                item.SendEmailToServiceTUKualaKencana = formColl.SendEmailToServiceTUKualaKencana;
                item.SendEmailToServiceTUMakassar = formColl.SendEmailToServiceTUMakassar;
                item.SendEmailToServiceTUManokwari = formColl.SendEmailToServiceTUManokwari;
                item.SendEmailToServiceTUManado = formColl.SendEmailToServiceTUManado;
                item.SendEmailToServiceTUNabire = formColl.SendEmailToServiceTUNabire;
                item.SendEmailToServiceTUPalu = formColl.SendEmailToServiceTUPalu;
                item.SendEmailToServiceTUSoroako = formColl.SendEmailToServiceTUSoroako;
                item.SendEmailToServiceTUTernate = formColl.SendEmailToServiceTUTernate;
                item.SendEmailToServiceTUTimika = formColl.SendEmailToServiceTUTimika;
                item.SendEmailToServiceTUBatuhijau = formColl.SendEmailToServiceTUBatuhijau;
                item.SendEmailToServiceTUDenpasar = formColl.SendEmailToServiceTUDenpasar;
                item.SendEmailToServiceTUKupang = formColl.SendEmailToServiceTUKupang;
                item.SendEmailToServiceTUMataram = formColl.SendEmailToServiceTUMataram;
                item.SendEmailToServiceTUSemarang = formColl.SendEmailToServiceTUSemarang;
                item.SendEmailToServiceTUSurabaya = formColl.SendEmailToServiceTUSurabaya;
                item.SendEmailToServiceTUBalikpapan = formColl.SendEmailToServiceTUBalikpapan;
                item.SendEmailToServiceTUBengalon = formColl.SendEmailToServiceTUBengalon;
                item.SendEmailToServiceTUBontang = formColl.SendEmailToServiceTUBontang;
                item.SendEmailToServiceTULati = formColl.SendEmailToServiceTULati;
                item.SendEmailToServiceTUMelak = formColl.SendEmailToServiceTUMelak;
                item.SendEmailToServiceTUSamarinda = formColl.SendEmailToServiceTUSamarinda;
                item.SendEmailToServiceTUSangatta = formColl.SendEmailToServiceTUSangatta;
                item.SendEmailToServiceTUSepari = formColl.SendEmailToServiceTUSepari;
                item.SendEmailToServiceTUTarakan = formColl.SendEmailToServiceTUTarakan;
                item.SendEmailToServiceTUTjRedeb = formColl.SendEmailToServiceTUTjRedeb;

                item.SendEmailToServiceTUMedan = formColl.SendEmailToServiceTUMedan;
                item.SendEmailToServiceTUPadang = formColl.SendEmailToServiceTUPadang;
                item.SendEmailToServiceTUPekanBaru = formColl.SendEmailToServiceTUPekanBaru;
                item.SendEmailToServiceTUBandaAceh = formColl.SendEmailToServiceTUBandaAceh;
                item.SendEmailToServiceTUMeulaboh = formColl.SendEmailToServiceTUMeulaboh;

                item.SendEmailToServiceTUBanjarmasin = formColl.SendEmailToServiceTUBanjarmasin;
                item.SendEmailToServiceTUBatuKajang = formColl.SendEmailToServiceTUBatuKajang;
                item.SendEmailToServiceTUBatulicin = formColl.SendEmailToServiceTUBatulicin;
                item.SendEmailToServiceTUMuaraTeweh = formColl.SendEmailToServiceTUMuaraTeweh;
                item.SendEmailToServiceTUPangkalanBun = formColl.SendEmailToServiceTUPangkalanBun;
                item.SendEmailToServiceTUPontianak = formColl.SendEmailToServiceTUPontianak;
                item.SendEmailToServiceTURantau = formColl.SendEmailToServiceTURantau;
                item.SendEmailToServiceTUSatui = formColl.SendEmailToServiceTUSatui;
                item.SendEmailToServiceTUTanjung = formColl.SendEmailToServiceTUTanjung;
                item.SendEmailToServiceTUBandarLampung = formColl.SendEmailToServiceTUBandarLampung;
                item.SendEmailToServiceTUBangkaBelitung = formColl.SendEmailToServiceTUBangkaBelitung;
                item.SendEmailToServiceTUBengkulu = formColl.SendEmailToServiceTUBengkulu;
                item.SendEmailToServiceTUJambi = formColl.SendEmailToServiceTUJambi;
                item.SendEmailToServiceTUPalembang = formColl.SendEmailToServiceTUPalembang;
                item.SendEmailToServiceTUTanjungEnim = formColl.SendEmailToServiceTUTanjungEnim;
                item.SendEmailToServiceTULubukLinggau = formColl.SendEmailToServiceTULubukLinggau;
                item.SendEmailToServiceTUPrabumulih = formColl.SendEmailToServiceTUPrabumulih;
                item.SendEmailToServiceTUBandung = formColl.SendEmailToServiceTUBandung;
                item.SendEmailToServiceTUBatam = formColl.SendEmailToServiceTUBatam;
                item.SendEmailToServiceTUBSD = formColl.SendEmailToServiceTUBSD;
                item.SendEmailToServiceTUCilegon = formColl.SendEmailToServiceTUCilegon;
                item.SendEmailToServiceTUCirebon = formColl.SendEmailToServiceTUCirebon;
                item.SendEmailToServiceTUKarimun = formColl.SendEmailToServiceTUKarimun;

                var files = new List<DeliveryRequisitionAttachment>();

                for (var i = 0;
                     Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DR_Id"] != null;
                     i++)
                {
                    var result = DoUpload(Request.Files[$"deliveryRequisitionAttachmentRef.{i}.file"],
                        null, idData.ToString());

                    var newFile = new DeliveryRequisitionAttachment
                    {
                        CreatedAt = DateTime.Now,
                        DocumentName =
                            Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentName"],
                        DocumentType = "Approval",
                        FileName = Request.Form[$"deliveryRequisitionAttachmentRef.{i}.FileName"],
                        DR_Id = idData,
                        DocumentURL = result.Item1
                            ? result.Item2.ToString()
                            : Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentURL"],
                        CreatedBy = Request.Form[$"deliveryRequisitionAttachmentRef.{i}.CreatedBy"]
                    };
                    files.Add(newFile);
                }

                if (files.Any())
                    Service.DTS.DeliveryRequisition.UploadDrAttachmentApproval(files, idData);

                // if (ModelState.IsValid)
                // {
                Service.DTS.DeliveryRequisition.crud(item, "U");
                ViewBag.crudMode = "U";
                // sendingEmailDR(item.Status, item.ID);

                if (item.Status.ToLower() == "approve")
                {
                    sendingEmailDR(item.ID, "APPROVE_CKB_DR");
                    //if (!string.IsNullOrEmpty(item.OtherRecipients) || item.OtherRecipients != "null")
                    //    sendingEmailDR(item.ID, "APPROVE_CKB_DR_OTHER");
                }
                else if (item.Status.ToLower() == "complete")
                {
                    sendingEmailDR(item.ID, "APPROVE_CKB_DR_UPDATED");
                }

                if (item.Status.ToLower() == "revise") {
                    sendingEmailDR(item.ID, "REVISE_DR");

                    Service.DTS.DeliveryRequisition.SaveReviseLog(idData, destinationField, subDistField, distField, provinceField, attachmentField, origin, ddp, shiproute, transportationObligation);
                }
                    
                if (item.Status.ToLower() == "reject") sendingEmailDR(item.ID, "REJECT_DR");
                return JsonCRUDMessage(ViewBag.crudMode, item);
                // }

                // return Json(new { status = 1, Msg = "Save failed2" }, JsonRequestBehavior.DenyGet);
            }

            return Json(new { status = 1, Msg = "Save failed2" }, JsonRequestBehavior.DenyGet);
        }

        public JsonResult DeliveryCompleteProccess(DeliveryRequisitionRef formColl)
        {
            var SAPMessage = "";
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var header =
                                Service.DTS.DeliveryRequisition.GetDataWithReference(formColl.RefNoType,
                                    formColl.ID.ToString());
                            if (header.RefNoStatus == "PENDING" && formColl.ForceComplete != true)
                                return Json(new { status = 1, Msg = formColl.RefNoType + " status is still booking" },
                                    JsonRequestBehavior.DenyGet);
                            // string Attachment1 = null, Attachment2 = null;
                            if (Request.ContentType.Contains("multipart/form-data"))
                            {
                                var strJson = Request.Form["detailUnits"];
                                if (strJson != null && strJson != "")
                                    formColl.detailUnits =
                                        JsonConvert.DeserializeObject<List<DeliveryRequisitionUnit>>(strJson);
                                // var result = DoUpload(Request.Files["Attachment1"], null, formColl.ID.ToString());
                                // if (result.Item1) Attachment1 = result.Item2.ToString();
                                // result = DoUpload(Request.Files["Attachment2"], null, formColl.ID.ToString());
                                // if (result.Item1) Attachment2 = result.Item2.ToString();
                                // if (Attachment1 != null || Attachment2 != null)
                                // {
                                //     header.SupportingDocument3 = Attachment1;
                                //     header.SupportingDocument4 = Attachment2;
                                // }

                                // if (header.Status == "rerouted")
                                // {
                                //     var result1 = DoUpload(Request.Files["SDOC"], null, header.ID.ToString());
                                //     if (result1.Item1) header.SupportingDocument2 = result1.Item2.ToString();
                                //
                                //     result1 = DoUpload(Request.Files["SDOC1"], null, header.ID.ToString());
                                //     if (result1.Item1) header.SupportingDocument2 = result1.Item2.ToString();
                                //
                                //     result1 = DoUpload(Request.Files["SDOC2"], null, header.ID.ToString());
                                //     if (result.Item1) header.SupportingDocument2 = result1.Item2.ToString();
                                // }

                                header.ModaTransport = formColl.ModaTransport;

                                header.SalesEmailAdditional = formColl.SalesEmailAdditional;

                                //CKB
                                header.ExpectedTimeArrival = formColl.ExpectedTimeArrival;
                                header.ExpectedTimeLoading = formColl.ExpectedTimeLoading;
                                header.SendEmailToCkbSurabaya = formColl.SendEmailToCkbSurabaya;
                                header.SendEmailToCkbMakassar = formColl.SendEmailToCkbMakassar;
                                header.SendEmailToCkbCakungStandartKit = formColl.SendEmailToCkbCakungStandartKit;
                                header.SendEmailToCkbBalikpapan = formColl.SendEmailToCkbBalikpapan;
                                header.SendEmailToCkbBanjarmasin = formColl.SendEmailToCkbBanjarmasin;
                                header.SendEmailToCkbSumatera = formColl.SendEmailToCkbSumatera;
                                //TU WAREHOUSE
                                header.SendEmailToCakung = formColl.SendEmailToCakung;
                                header.SendEmailToBalikPapan = formColl.SendEmailToBalikPapan;
                                header.SendEmailToMakasar = formColl.SendEmailToMakasar;
                                header.SendEmailToSurabaya = formColl.SendEmailToSurabaya;
                                header.SendEmailToBanjarMasin = formColl.SendEmailToBanjarMasin;
                                header.SendEmailToSumatera = formColl.SendEmailToSumatera;

                                header.SendEmailToCileungsi = formColl.SendEmailToCileungsi;
                                //TU SERVICE
                                header.SendEmailToServiceTUAmbon = formColl.SendEmailToServiceTUAmbon;

                                //header.SendEmailToServiceTUJambi = formColl.SendEmailToServiceTUJambi;
                                //header.SendEmailToServiceTUBengkulu = formColl.SendEmailToServiceTUBengkulu;
                                //header.SendEmailToServiceTUTanjungEnim = formColl.SendEmailToServiceTUTanjungEnim;
                                //header.SendEmailToServiceTUMedan = formColl.SendEmailToServiceTUMedan;
                                //header.SendEmailToServiceTUPadang = formColl.SendEmailToServiceTUPadang;
                                //header.SendEmailToServiceTUBangkaBelitung = formColl.SendEmailToServiceTUBangkaBelitung;
                                //header.SendEmailToServiceTUBandarLampung = formColl.SendEmailToServiceTUBandarLampung;
                                //header.SendEmailToServiceTUBSD = formColl.SendEmailToServiceTUBSD;
                                //header.SendEmailToServiceTUSurabaya = formColl.SendEmailToServiceTUSurabaya;
                                //header.SendEmailToServiceTUManado = formColl.SendEmailToServiceTUManado;
                                //header.SendEmailToServiceTUJayapura = formColl.SendEmailToServiceTUJayapura;
                                //header.SendEmailToServiceTUSorong = formColl.SendEmailToServiceTUSorong;
                                //header.SendEmailToServiceTUSamarinda = formColl.SendEmailToServiceTUSamarinda;
                                //header.SendEmailToServiceTUBalikpapan = formColl.SendEmailToServiceTUBalikpapan;
                                //header.SendEmailToServiceTUMakassar = formColl.SendEmailToServiceTUMakassar;
                                //header.SendEmailToServiceTUSemarang = formColl.SendEmailToServiceTUSemarang;
                                //header.SendEmailToServiceTUPontianak = formColl.SendEmailToServiceTUPontianak;
                                //header.SendEmailToServiceTUSangatta = formColl.SendEmailToServiceTUSangatta;
                                //header.SendEmailToServiceTUKendari = formColl.SendEmailToServiceTUKendari;
                                //header.SendEmailToServiceTUMeulaboh = formColl.SendEmailToServiceTUMeulaboh;
                                header.SendEmailToServiceTUAmbon = formColl.SendEmailToServiceTUAmbon;
                                header.SendEmailToServiceTUGorontalo = formColl.SendEmailToServiceTUGorontalo;
                                header.SendEmailToServiceTUGosowong = formColl.SendEmailToServiceTUGosowong;
                                header.SendEmailToServiceTUMerauke = formColl.SendEmailToServiceTUMerauke;
                                header.SendEmailToServiceTUSorong = formColl.SendEmailToServiceTUSorong;
                                header.SendEmailToServiceTUJayapura = formColl.SendEmailToServiceTUJayapura;
                                header.SendEmailToServiceTUKendari = formColl.SendEmailToServiceTUKendari;
                                header.SendEmailToServiceTUKualaKencana = formColl.SendEmailToServiceTUKualaKencana;
                                header.SendEmailToServiceTUMakassar = formColl.SendEmailToServiceTUMakassar;
                                header.SendEmailToServiceTUManokwari = formColl.SendEmailToServiceTUManokwari;
                                header.SendEmailToServiceTUManado = formColl.SendEmailToServiceTUManado;
                                header.SendEmailToServiceTUNabire = formColl.SendEmailToServiceTUNabire;
                                header.SendEmailToServiceTUPalu = formColl.SendEmailToServiceTUPalu;
                                header.SendEmailToServiceTUSoroako = formColl.SendEmailToServiceTUSoroako;
                                header.SendEmailToServiceTUTernate = formColl.SendEmailToServiceTUTernate;
                                header.SendEmailToServiceTUTimika = formColl.SendEmailToServiceTUTimika;

                                header.SendEmailToServiceTUBatuhijau = formColl.SendEmailToServiceTUBatuhijau;
                                header.SendEmailToServiceTUDenpasar = formColl.SendEmailToServiceTUDenpasar;
                                header.SendEmailToServiceTUKupang = formColl.SendEmailToServiceTUKupang;
                                header.SendEmailToServiceTUMataram = formColl.SendEmailToServiceTUMataram;
                                header.SendEmailToServiceTUSemarang = formColl.SendEmailToServiceTUSemarang;
                                header.SendEmailToServiceTUSurabaya = formColl.SendEmailToServiceTUSurabaya;

                                header.SendEmailToServiceTUBalikpapan = formColl.SendEmailToServiceTUBalikpapan;
                                header.SendEmailToServiceTUBengalon = formColl.SendEmailToServiceTUBengalon;
                                header.SendEmailToServiceTUBontang = formColl.SendEmailToServiceTUBontang;
                                header.SendEmailToServiceTULati = formColl.SendEmailToServiceTULati;
                                header.SendEmailToServiceTUMelak = formColl.SendEmailToServiceTUMelak;
                                header.SendEmailToServiceTUSamarinda = formColl.SendEmailToServiceTUSamarinda;
                                header.SendEmailToServiceTUSangatta = formColl.SendEmailToServiceTUSangatta;
                                header.SendEmailToServiceTUSepari = formColl.SendEmailToServiceTUSepari;
                                header.SendEmailToServiceTUTarakan = formColl.SendEmailToServiceTUTarakan;
                                header.SendEmailToServiceTUTjRedeb = formColl.SendEmailToServiceTUTjRedeb;

                                header.SendEmailToServiceTUMedan = formColl.SendEmailToServiceTUMedan;
                                header.SendEmailToServiceTUPadang = formColl.SendEmailToServiceTUPadang;
                                header.SendEmailToServiceTUPekanBaru = formColl.SendEmailToServiceTUPekanBaru;
                                header.SendEmailToServiceTUBandaAceh = formColl.SendEmailToServiceTUBandaAceh;
                                header.SendEmailToServiceTUMeulaboh = formColl.SendEmailToServiceTUMeulaboh;
                                header.SendEmailToServiceTUBanjarmasin = formColl.SendEmailToServiceTUBanjarmasin;
                                header.SendEmailToServiceTUBatuKajang = formColl.SendEmailToServiceTUBatuKajang;
                                header.SendEmailToServiceTUBatulicin = formColl.SendEmailToServiceTUBatulicin;
                                header.SendEmailToServiceTUMuaraTeweh = formColl.SendEmailToServiceTUMuaraTeweh;
                                header.SendEmailToServiceTUPangkalanBun = formColl.SendEmailToServiceTUPangkalanBun;
                                header.SendEmailToServiceTUPontianak = formColl.SendEmailToServiceTUPontianak;
                                header.SendEmailToServiceTURantau = formColl.SendEmailToServiceTURantau;
                                header.SendEmailToServiceTUSatui = formColl.SendEmailToServiceTUSatui;
                                header.SendEmailToServiceTUTanjung = formColl.SendEmailToServiceTUTanjung;
                                header.SendEmailToServiceTUBandarLampung = formColl.SendEmailToServiceTUBandarLampung;
                                header.SendEmailToServiceTUBangkaBelitung = formColl.SendEmailToServiceTUBangkaBelitung;
                                header.SendEmailToServiceTUBengkulu = formColl.SendEmailToServiceTUBengkulu;
                                header.SendEmailToServiceTUJambi = formColl.SendEmailToServiceTUJambi;
                                header.SendEmailToServiceTUPalembang = formColl.SendEmailToServiceTUPalembang;
                                header.SendEmailToServiceTUTanjungEnim = formColl.SendEmailToServiceTUTanjungEnim;
                                header.SendEmailToServiceTULubukLinggau = formColl.SendEmailToServiceTULubukLinggau;
                                header.SendEmailToServiceTUPrabumulih = formColl.SendEmailToServiceTUPrabumulih;
                                header.SendEmailToServiceTUBandung = formColl.SendEmailToServiceTUBandung;
                                header.SendEmailToServiceTUBatam = formColl.SendEmailToServiceTUBatam;
                                header.SendEmailToServiceTUBSD = formColl.SendEmailToServiceTUBSD;
                                header.SendEmailToServiceTUCilegon = formColl.SendEmailToServiceTUCilegon;
                                header.SendEmailToServiceTUCirebon = formColl.SendEmailToServiceTUCirebon;
                                header.SendEmailToServiceTUKarimun = formColl.SendEmailToServiceTUKarimun;


                                header.SendEmailNotes = formColl.SendEmailNotes;
                                header.ForceComplete = formColl.ForceComplete;
                                header.ActivityTracking = "Pick Up";
                                header.OtherRecipients = formColl.OtherRecipients;
                                header.OtherRecipientsComplete = formColl.OtherRecipientsComplete;
                                header.ApprovalNotes = formColl.ApprovalNotes;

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
                                        DocumentType = "Approval",
                                        FileName = Request.Form[$"deliveryRequisitionAttachmentRef.{i}.FileName"],
                                        DR_Id = header.ID,
                                        DocumentURL = result.Item1
                                            ? result.Item2.ToString()
                                            : Request.Form[$"deliveryRequisitionAttachmentRef.{i}.DocumentURL"],
                                        CreatedBy = Request.Form[$"deliveryRequisitionAttachmentRef.{i}.CreatedBy"]
                                    };
                                    files.Add(newFile);
                                }

                                if (files.Any())
                                    Service.DTS.DeliveryRequisition.UploadDrAttachmentApproval(files, header.ID);

                                Service.DTS.DeliveryRequisition.crud(header.CastToDR(), "U");
                            }

                            var id = Convert.ToInt64(formColl.ID);

                            GenerateCVAPdf(id);

                            ViewBag.crudMode = "U";
                            if (id > 0)
                            {
                                var item = Service.DTS.DeliveryRequisition.GetId(id);
                                var status = "";
                                if (item.Status == "approve" || item.Status == "booked")
                                {
                                    status = "complete";
                                    item.Status = status.ToLower();
                                }
                                else if (item.Status == "rerouted")
                                {
                                    status = "complete";
                                    item.Status = status.ToLower();
                                }
                                else if (item.Status == "complete")
                                {
                                    status = "complete_updated";
                                    item.Status = "complete";
                                }

                                if (formColl.detailUnits != null && formColl.detailUnits.Count() > 0)
                                    foreach (var unit in formColl.detailUnits)
                                        Service.DTS.DeliveryRequisitionUnit.crud(unit, "U");

                                Service.DTS.DeliveryRequisition.crud(item, "U");

                                if (status != "complete_updated")
                                {
                                    sendingEmailDR(item.Status, item.ID);
                                    //sendingEmailDR(item.ID, "COMPLETE_WAREHOUSE");
                                }
                                else
                                {
                                    sendingEmailDR("complete_updated", item.ID);
                                }


                                if (item.Status == "complete")
                                    SAPMessage = SAPService.SyncDataDelivery(header.CastToDR(), formColl.detailUnits);
                                return Json(new { status = 0, Msg = SAPMessage }, JsonRequestBehavior.DenyGet);
                            }

                            return Json(new { status = 1, Msg = "Save failed" }, JsonRequestBehavior.DenyGet);
                        }
                        catch (Exception ex)
                        {
                            //Rollback transaction if exception occurs  
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = 1, Msg = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public JsonResult DeliveryRequisitionUnitUpdate(DeliveryRequisitionRef formColl)
        {
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var DR = Service.DTS.DeliveryRequisition.GetId(Convert.ToInt64(formColl.ID));
                            var keyType = DR == null ? "SO" : DR.RefNoType;
                            var details = new List<DeliveryRequisitionUnit>();

                            foreach (var unit in formColl.detailUnits) {
                                unit.ActualCost = unit.BaseActualCost + unit.FreightCost;

                                if (keyType == "SO" && !unit.RefNo.StartsWith("70") && !unit.RefNo.StartsWith("75")) {

                                    unit.VarianceCost = unit.StandardCost - unit.ActualCost;

                                    if (unit.StandardCost == 0 || unit.VarianceCost == 0) {
                                        unit.PercentageVariance = 0;
                                    }
                                    else {
                                        unit.PercentageVariance = (unit.VarianceCost / unit.StandardCost) * 100;
                                    }
                                }

                                Service.DTS.DeliveryRequisitionUnit.crud(unit, "U");
                            }

                            dbTran.Commit();

                            details = Service.DTS.DeliveryRequisitionUnit.GetListUnit(DR.ID);
                            return Json(new { status = 0, Msg = "Success", Detail = details});
                        }
                        catch (Exception ex)
                        {
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = 1, Msg = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public JsonResult EditDeliveryTermAs(string keyCustom, string trans, string supportofdel) {
            try {
                using (var db = new RepositoryFactory(new DTSContext())) {
                    using (var dbTran = db.DbContext.Database.BeginTransaction()) {
                        try {
                            var header =
                                Service.DTS.DeliveryRequisition.GetByKeyCustom(keyCustom);

                            header.SupportingOfDelivery = supportofdel;
                            header.Incoterm = trans;

                            Service.DTS.DeliveryRequisition.crud(header, "U");

                            dbTran.Commit();
                            return Json(new { status = 0, Msg = "Success" });
                        }
                        catch (Exception ex) {
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex) {
                return Json(new { status = 1, Msg = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        public JsonResult ExpectedTimeLoadingSave(DeliveryRequisitionRef formColl)
        {
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var id = Convert.ToInt64(formColl.ID);

                            ViewBag.crudMode = "U";
                            if (id > 0)
                            {
                                var item = Service.DTS.DeliveryRequisition.GetId(id);
                                item.ExpectedTimeLoading = formColl.ExpectedTimeLoading;

                                Service.DTS.DeliveryRequisition.crud(item, "U");

                                return Json(new { status = 0, Msg = "Save succes" }, JsonRequestBehavior.DenyGet);
                            }

                            return Json(new { status = 1, Msg = "Save failed" }, JsonRequestBehavior.DenyGet);
                        }
                        catch (Exception ex)
                        {
                            //Rollback transaction if exception occurs  
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = 1, Msg = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        [HttpPost]
        public JsonResult DeliveryRequisitionReRouteForm(DeliveryRequisitionRef formColl)
        {
            try
            {
                var formType = "U";
                formColl.ExpectedTimeLoading =
                    formColl.ExpectedTimeLoading == null ? DateTime.Now : formColl.ExpectedTimeLoading;
                formColl.ExpectedTimeArrival =
                    formColl.ExpectedTimeArrival == null ? DateTime.Now : formColl.ExpectedTimeArrival;

                var header = Service.DTS.DeliveryRequisition.GetId(Convert.ToInt64(formColl.ID));
                header.RefNoType = formColl.RefNoType;
                header.RefNo = formColl.RefNo;
                header.SoNo = formColl.SoNo;
                header.SoDate = formColl.SoDate;
                header.CustID = formColl.CustID;
                header.CustName = formColl.CustName;
                header.CustAddress = formColl.CustAddress;
                header.PicName = formColl.PicName;
                header.PicHP = formColl.PicHP;
                header.Kecamatan = formColl.Kecamatan;
                header.Kabupaten = formColl.Kabupaten;
                header.Province = formColl.Province;
                header.Status = formColl.Status;
                if (formColl.RefNoType != "STR") header.ReRouted = true;


                if (Request.ContentType.Contains("multipart/form-data"))
                {
                    var result = DoUpload(Request.Files["SDOC"], null, header.ID.ToString());
                    if (result.Item1) header.SupportingDocument = result.Item2.ToString();
                    result = DoUpload(Request.Files["SDOC1"], null, header.ID.ToString());
                    if (result.Item1) header.SupportingDocument1 = result.Item2.ToString();
                    result = DoUpload(Request.Files["SDOC2"], null, header.ID.ToString());
                    if (result.Item1) header.SupportingDocument2 = result.Item2.ToString();
                }

                ViewBag.crudMode = formType;
                var res = Service.DTS.DeliveryRequisition.crud(header, formType);
                if (res > 0)
                {
                    if (header.Status == "rerouted")
                        //sendingEmailDR(header.ID, "REROUTE_DR");
                        sendingEmailDR("rerouted_dr", header.ID);
                    return JsonCRUDMessage(ViewBag.crudMode);
                }

                return Json(new { Status = 1, Msg = "Failed Update data" }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = 1, Msg = ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }
    }
}