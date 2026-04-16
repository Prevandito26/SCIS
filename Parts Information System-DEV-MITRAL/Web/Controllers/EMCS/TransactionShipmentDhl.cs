using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using App.Domain;
using App.Web.App_Start;
using System.Web.Script.Serialization;
using App.Web.Models.EMCS;
using System.IO;
using System.Text.RegularExpressions;

namespace App.Web.Controllers.EMCS
{
    public partial class EmcsController
    {
        // GET: TransactionShipmentDhl
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult ShipmentDhlList()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "ShipmentDhlList")]
        public ActionResult ShipmentDhlListPage()
        {
            this.PaginatorBoot.Remove("SessionTRN");
            return ShipmentDhlListPageXt();
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "ShipmentDhlList")]
        public ActionResult ShipmentDhlListPageXt()
        {
            Func<App.Data.Domain.EMCS.ShipmentDhlListFilter, List<Data.Domain.EMCS.SpShipmentDhlList>> func = delegate (App.Data.Domain.EMCS.ShipmentDhlListFilter filter)
            {
                var param = Request.Params["SearchName"];

                //filter.ConsigneeName = param;
                filter.AwbNo = param;
                var list = Service.EMCS.SvcShipmentDhl.ShipmentDhlList(filter);
                return list.ToList();
            };

            var paging = PaginatorBoot.Manage("SessionTRN", func).Pagination.ToJsonResult();
            return Json(paging, JsonRequestBehavior.AllowGet);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "CargoList")]
        public ActionResult ShipmentDhlForm()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        [HttpGet]
        public ActionResult ShipmentDhlEdit(long dhlShipmentId)
        {
            ApplicationTitle();
            ViewBag.AwbId = dhlShipmentId;
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            ViewBag.crudMode = "I";
            //var detail = new CargoFormModel();
            PaginatorBoot.Remove("SessionTRN");
            //return View("CargoForm", detail);
            return View("ShipmentDhlForm");
        }

        [HttpGet]
        public ActionResult ShipmentDhlTrack(long dhlShipmentId)
        {
            ApplicationTitle();
            ViewBag.AwbId = dhlShipmentId;
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            ViewBag.crudMode = "I";
            //var detail = new CargoFormModel();
            PaginatorBoot.Remove("SessionTRN");
            //return View("CargoForm", detail);
            return View("ShipmentDhlTracking");
        }

        [HttpGet]
        public ActionResult ShipmentDhlView(long dhlShipmentId)
        {
            ApplicationTitle();
            ViewBag.AwbId = dhlShipmentId;
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;

            ViewBag.crudMode = "R";
            //var detail = new CargoFormModel();
            PaginatorBoot.Remove("SessionTRN");
            //return View("CargoForm", detail);
            return View("ShipmentDhlForm");
        }

        public ActionResult GetShipmentDhlData(long AwbId)
        {
            try
            {
                var header = Service.EMCS.SvcShipmentDhl.GetDhlShipmentById(AwbId);
                var picPic = Service.EMCS.SvcShipmentDhl.GetDhlPic(AwbId, "PIC");
                var picRecipient = Service.EMCS.SvcShipmentDhl.GetDhlPic(AwbId, "RECIPIENT");
                var picShipper = Service.EMCS.SvcShipmentDhl.GetDhlPic(AwbId, "SHIPPER");
                var cipllist = Service.EMCS.SvcShipmentDhl.GetShipmentDhlReferenceById(AwbId);

                return Json(new { header, picPic, picRecipient, picShipper, cipllist }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                throw;
            }
        }

        public ActionResult GetShipmentDhlTrackingData(long AwbId)
        {
            try
            {
                var header = Service.EMCS.SvcShipmentDhl.GetDhlShipmentById(AwbId);

                return Json(new { header }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                throw;
            }
        }

        public JsonResult GetCiplDhlAvailable(Data.Domain.EMCS.SpGetShipmentDhlAvailable filter)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetCiplDhlAvailable(filter);
            //var data = Service.EMCS.SvcCipl.GetCiplAvailable(filter);
            return Json(new { data }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCiplDhlListItem(Data.Domain.EMCS.GridListFilter filter)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetCiplDhlListItem(filter);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCiplDhlTrackingEvent(Data.Domain.EMCS.GridListFilter filter)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetCiplDhlTrackingEvent(filter);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAccountNumber()
        {
            var data = Service.EMCS.SvcShipmentDhl.GetListAccountNumber();
            return Json(new { data }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetReceipentCountry()
        {
            var data = Service.EMCS.SvcShipmentDhl.GetListCountry();
            return Json(new { data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertDhlShipment(Data.Domain.EMCS.DHL form)
        {
            try
            {
                var DhlShipmentSvc = Service.EMCS.DHL.DHLShipmentInsert(form, "-", "-", SiteConfiguration.UserName);
                var DhlShipmentSvc1 = Service.EMCS.SvcShipmentDhl.DHLShipmentInsertDetail(DhlShipmentSvc.DHLShipmentID);
                //var ciplData = "-";
                return JsonCRUDMessage("I", new { DhlShipmentSvc });
            }
            catch (Exception ex)
            {
                return JsonMessage("Error", 1, ex);
            }
        }

        [HttpPost]
        public JsonResult SaveDhlShipment(Data.Domain.EMCS.DHL form)
        {
            try
            {
                var DhlShipmentSvc = Service.EMCS.DHL.DHLShipmentInsert(form, "-", "-", SiteConfiguration.UserName);
                var DhlPackageSvc = Service.EMCS.DHL.DHLPackageInsert(form, DhlShipmentSvc.DHLShipmentID, SiteConfiguration.UserName);
                //var ciplData = "-";
                return JsonCRUDMessage("I", new { DhlShipmentSvc });
            }
            catch (Exception ex)
            {
                return JsonMessage("Error", 1, ex);
            }
        }

        [HttpPost]
        public bool PackagesItemUpdate(List<Data.Domain.EMCS.PackagesItemInsert> data)
        {
            var id = Service.EMCS.SvcShipmentDhl.UpdatePackagesItem(data);
            return id;
        }

        [HttpPost]
        public ActionResult GetTotalHeader(long AwbId)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetTotalHeader(AwbId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public long DeleteDhlShipment(long id)
        {
            id = Service.EMCS.SvcShipmentDhl.DHLShipmentDelete(id);
            return id;
        }

        [HttpPost]
        public JsonResult GetDhlPackagesItem(long AwbId)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetDhlPackagesItem(AwbId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownLoadLabel(long Id)
        {

            var data = Service.EMCS.SvcShipmentDhl.GetAttachmentDhl(Id);

            byte[] fileAttch = Convert.FromBase64String(data.GraphicImage);
            //var aa = data.;
            return File(fileAttch, "application/pdf", "LabelDhlShipment_" + DateTime.Now.ToString("ddMMyyyyhhhmmss") + ".pdf"); ;
        }

        public ActionResult GetRateList(long AwbId)
        {
            var data = Service.EMCS.SvcShipmentDhl.GetDhlRateItem(AwbId);
            //var sumAmmount = data.ChargeAmount().S;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public ActionResult CreateDhlCiplItem(long id)
        //{
        //    ViewBag.AwbId = id;
        //    ViewBag.crudMode = "I";
        //    return PartialView("Modal.FormCiplDhl");
        //}

        //public JsonResult GetDhlCiplItemAvailable(long idAwb)
        //{
        //    var ciplList = Service.EMCS.SvcCargo.GetCargoReferenceById(idAwb);
        //    var newData = new List<long>();
        //    foreach (var item in ciplList)
        //    {
        //        newData.Add(item.IdCipl);
        //    }
        //    var referrenceList = string.Join(",", newData);
        //    var data = Service.EMCS.SvcCargo.GetCiplItemAvailable(referrenceList, idAwb);
        //    return Json(new { data }, JsonRequestBehavior.AllowGet);
        //}

    }
}