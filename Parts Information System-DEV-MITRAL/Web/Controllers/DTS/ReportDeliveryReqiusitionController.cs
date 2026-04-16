using App.Data.Domain;
using App.Domain;
using App.Web.App_Start;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace App.Web.Controllers.DTS
{
    public partial class DtsController
    {
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DailyReport")]
        public ActionResult ReportDeliveryRequisition()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTRN");

            return View("~/Views/DTS/v2/ReportDeliveryRequisition.cshtml");
        }
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead,UrlMenu = "DailyReport")]
        public ActionResult ReportDeliveryRequisitionPage()
        {
            PaginatorBoot.Remove("SessionTRN");
            return ReportDeliveryRequisitionPageXt();
        }
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DailyReport")]
        public ActionResult ReportDeliveryRequisitionPageXt()
        {
            Func<App.Data.Domain.DTS.ReportDeliveryRequisitionFilter, List<Data.Domain.ReportDeliveryRequisition>> func = delegate (App.Data.Domain.DTS.ReportDeliveryRequisitionFilter filter)
            {
                var param = Request["params"];
                if (!string.IsNullOrEmpty(param))
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    filter = ser.Deserialize<App.Data.Domain.DTS.ReportDeliveryRequisitionFilter>(param);
                }

                var list = Service.DTS.DeliveryRequisition.GetReportListFilter(filter);
                return list.ToList();
            };

            var paging = PaginatorBoot.Manage("SessionTRN", func).Pagination.ToJsonResult();
            return Json(paging, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GetSNOption(string key)
        {
            List<Data.Domain.DeliveryRequisitionUnitRef> details = new List<Data.Domain.DeliveryRequisitionUnitRef>();
            details = Service.DTS.DeliveryRequisition.GetListSNOption(key);          

       
            return Json(details, JsonRequestBehavior.AllowGet);
        }
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "DeliveryRequisitionListAcc")]
        public FileResult DownloadToExcelReportDR(string guid)
        {
            return Session[guid] as FileResult;
        }
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead,UrlMenu = "DeliveryRequisitionListAcc")]
        public ActionResult DownloadReportDR(App.Data.Domain.DTS.ReportDeliveryRequisitionFilter filter)
        {
            Guid guid = Guid.NewGuid();
            Helper.Service.DTS.DownloadDRController data = new Helper.Service.DTS.DownloadDRController();

            Session[guid.ToString()] = data.DownloadReportToExcel(filter);

            return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult getMasterPickUpStatus()
        {
            try
            {
                var data = Service.DTS.MasterPickUpStatus.GetListFilter();
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult UpdatePickUpStatus(string HeaderID, Int64 dataselected)
        {
            try
            {
                string[] substrings = Regex.Split(HeaderID, "_");
                int HeaderIDNew = Int32.Parse(substrings[1]);
                var data = Service.DTS.MasterPickUpStatus.UpdatePickupStatus(HeaderIDNew, dataselected);
                return Json(new { status = "SUCCESS", result = "SUCCESS" }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.DenyGet);
            }
        }
    }
}