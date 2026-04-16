using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace App.Web.Controllers.ESM
{
    public partial class ESMController 
    {
        // GET: ESMRequest
        public ActionResult SMRequest()
        {
            LogUserSM();

            ViewData["Title"] = "Service Master Request";
            ViewData["Controller"] = "SMRequest";
            return View("~/Views/ESM/SMRequest.cshtml");
        }

        public ActionResult SMRequestForm()
        {
            LogUserSM();

            ViewData["Title"] = "Service Master Request Form";
            ViewData["Controller"] = "SMRequest";
            return View("~/Views/ESM/SMRequestForm.cshtml");
        }
        public ActionResult SMRequestFormEdit()
        {
            LogUserSM();

            ViewData["Title"] = "Service Master Request Form Edit";
            ViewData["Controller"] = "SMRequest";
            return View("~/Views/ESM/SMRequestFormEdit.cshtml");
        }
        public ActionResult SMRequestView()
        {
            LogUserSM();

            ViewData["Title"] = "Service Master Request";
            ViewData["Controller"] = "SMRequest";
            return View("~/Views/ESM/SMRequestView.cshtml");
        }

        public ActionResult SMEditRequestForm()
        {
            LogUserSM();

            ViewData["Title"] = "SM Edit Request Form";
            ViewData["Controller"] = "SMRequest";
            return View("~/Views/ESM/SMEditRequestForm.cshtml");
        }
        public ActionResult SMReport()
        {
            LogUserSM();

            ViewData["Title"] = "SM Dashboard Report";
            ViewData["Controller"] = "SMRport";
            return View("~/Views/ESM/SMReport.cshtml");
        }
        public ActionResult SMReportDetail()
        {
            LogUserSM();

            ViewData["Title"] = "SM Report Detail";
            ViewData["Controller"] = "SMRportDtl";
            return View("~/Views/ESM/SMReportDetail.cshtml");
        }

        //public ActionResult ViewPrevSMReport()
        //{
        //    ViewData["Title"] = "SM Report PREV";
        //    ViewData["Controller"] = "SMRportPrev";
        //    return View("~/Views/ESM/ViewPrevSMReport.cshtml");
        //}
        //

        public ActionResult SMCompletedList()
        {
            LogUserSM();

            ViewData["Title"] = "SM Completed List";
            ViewData["Controller"] = "SMCompletedList";
            return View("~/Views/ESM/SMCompletedList.cshtml");
        }
        public ActionResult SMApprovalViewSAP()
        {
            LogUserSM();

            ViewData["Title"] = "SM Approval View SAP";
            ViewData["Controller"] = "SMApprovalViewSAP";
            return View("~/Views/ESM/SMApprovalViewSAP.cshtml");
        }

        public ActionResult SMNonRequestFormEdit()
        {
            LogUserSM();

            ViewData["Title"] = "SM Modify SAP";
            ViewData["Controller"] = "SMNonRequestFormEdit";
            return View("~/Views/ESM/SMNonRequestFormEdit.cshtml");
        }

        public ActionResult GuidanceManualBook()
        {
            LogUserSM();

            ViewData["Title"] = "SM Guidance Manual Book";
            ViewData["Controller"] = "GuidanceManualBook";
            return View("~/Views/ESM/GuidanceManualBook.cshtml");
        }

        protected void LogUserSM()
        {
            var userID = User.Identity.GetUserId();
            string userEmail = Session["Email"].ToString();
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            string module = "ESM";
            var authcookievalue = authCookie.Value;
            if (RoleName == "")
            {
                RoleName = "POSTPAGEVIEWER";
            }
            if (RoleName != "POSTVENDOR")
            {
                var LogStatus = Service.HitRate.HitRateService.SaveLogUser(userID, RoleName, userType, authcookievalue, userEmail, module);
            }
        }

    }
}