using App.Data.BodyRequest;
using App.Data.Domain.GR;
using App.Service.GR;
using App.Service.HitRate;
using App.Web.Helper;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;

namespace App.Web.Controllers.HitRate
{
    public partial class HRController : App.Framework.Mvc.BaseController
    {
        // GET: EGR
        private readonly HitRateService _serviceDataHR = new HitRateService();

        [ActionName("GetTopEmployee")]
        public ActionResult GetTopEmployee(int year, int month, string area, string businessarea, string module, string selectTop)
        {
            try
            {
                var Data = Service.HitRate.HitRateService.GetTopEmployee(year, month, area, businessarea, module, selectTop);
                
                return Json(Data, JsonRequestBehavior.AllowGet);    
            }
            catch (Exception ex)
            {
                var innerExceptionMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { status = "FAILED", result = innerExceptionMessage }, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetHitRateCard")]
        public ActionResult GetHitRateCard(int year, int month, string area, string businessarea, string module)
        {
            try
            {
                var Data = Service.HitRate.HitRateService.GetHitRateCard(year, month, area, businessarea, module);

                return Json(Data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                var innerExceptionMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { status = "FAILED", result = innerExceptionMessage }, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetHitRateChart")]
        public ActionResult GetHitRateChart(int year, string area, string businessarea, string module)
        {
            try
            {
                var Data = Service.HitRate.HitRateService.GetHitRateChart(year,area, businessarea, module);

                return Json(Data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                var innerExceptionMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { status = "FAILED", result = innerExceptionMessage }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetArea(string search)
        {
            try
            {
                var data = Service.HitRate.HitRateService.GetArea(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetBusinessArea(string area, string search)
        {
            try
            {
                var data = Service.HitRate.HitRateService.GetBusinessAreaByArea(area, search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}