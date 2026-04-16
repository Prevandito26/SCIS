using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.EMM
{
    public partial class EMMController
    {
        protected void LogUserMM()
        {
            var userID = User.Identity.GetUserId();
            string userEmail = Session["Email"].ToString();
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            string module = "EMM";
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

        public ActionResult MMRequest()
        {
            LogUserMM();
            ViewData["Title"] = "List MM Request";
            ViewData["Controller"] = "MMRequest"; 
            return View("~/Views/EMM/MMRequestNonTrading.cshtml");
            //return View("~/Views/EMM/MMRequest.cshtml");
        }
        public ActionResult MMRequestNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request Form Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestNonTrading.cshtml");
        }
        public ActionResult MMDashboard()
        {
            LogUserMM();
            ViewData["Title"] = "MM Dashboard";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMDashboard.cshtml");
        }
        public ActionResult GuidanceManualBook()
        {
            LogUserMM();
            ViewData["Title"] = "MM Guidance Manual Book";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/GuidanceManualBook.cshtml");
        }
        public ActionResult MMCompletedList()
        {
            LogUserMM();
            ViewData["Title"] = "MM All Listed Completed Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMCompletedList.cshtml");
        }
        public ActionResult MMHistoryApprovalViewNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM History Approval View Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMHistoryApprovalViewNonTrading.cshtml");
        }
        public ActionResult MMModify()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request Modify Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMModify.cshtml");
        }
        public ActionResult MMReport()
        {
            LogUserMM();
            ViewData["Title"] = "MM Dashboard Report";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMReport.cshtml");
        }
        public ActionResult MMRequestViewTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request View Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestViewTrading.cshtml");
        }
        public ActionResult MMRequestDeletionViewNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM View Request Deletion And Modify Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestDeletionViewNonTrading.cshtml");
        }
        public ActionResult MMRequestTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request Form Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestTrading.cshtml");
        }
        public ActionResult MMApprovalViewsTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Approval View Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMApprovalViewsTrading.cshtml");
        }
        public ActionResult MMRequestViewModifyNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request View Modify NonTrading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestViewModifyNonTrading.cshtml");
        }
        public ActionResult MMRequestViewModifyTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request View Modify Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestViewModifyTrading.cshtml");
        }
        public ActionResult MMModifyTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Modify Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMModifyTrading.cshtml");
        }
        public ActionResult MMHistoryApprovalViewTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM History Approval View Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMHistoryApprovalViewTrading.cshtml");
        }
        public ActionResult MMWorkflowConfig()
        {
            LogUserMM();
            ViewData["Title"] = "MM Worklflow Config";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMWorkflowConfig.cshtml");
        }
        public ActionResult MMHiearkiApproval()
        {
            LogUserMM();
            ViewData["Title"] = "MM Hierarki Approver";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMHiearkiApproval.cshtml");
        }
        public ActionResult MMApprovalViewNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Approval View Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMApprovalViewNonTrading.cshtml");
        }
        public ActionResult MMEditRequestFormNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Edit Request Form Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMEditRequestFormNonTrading.cshtml");
        }
        public ActionResult MMRequestViewNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request View Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestViewNonTrading.cshtml");
        }
        public ActionResult MMEditRequestFormTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Edit Request Form Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMEditRequestFormTrading.cshtml");
        }
        public ActionResult MMRequestFormTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request Form Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestFormTrading.cshtml");
        }
        public ActionResult MMRequestFormNonTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Request Form Non Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMRequestFormNonTrading.cshtml");
        }
        public ActionResult MMApprovalViewNonTradingSAP()
        {
            LogUserMM();
            ViewData["Title"] = "MM Approval View Non Trading SAP";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMApprovalViewNonTradingSAP.cshtml");
        }
        public ActionResult MMApprovalRequestViewTrading()
        {
            LogUserMM();
            ViewData["Title"] = "MM Approval Request View Trading";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMApprovalRequestViewTrading.cshtml");
        }
        public ActionResult MMApprovalRequestView()
        {
            LogUserMM();
            ViewData["Title"] = "MM Approval Request View";
            ViewData["Controller"] = "MMRequest";
            return View("~/Views/EMM/MMApprovalRequestView.cshtml");
        }
    }
}