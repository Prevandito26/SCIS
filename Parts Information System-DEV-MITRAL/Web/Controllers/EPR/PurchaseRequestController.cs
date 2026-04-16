using System.Web.Mvc;

namespace App.Web.Controllers.EPR
{
    public partial class EPRController
    {
        public ActionResult PurchaseRequest()
        {
            var userID = User.Identity.GetUserId();
            string userEmail = Session["Email"].ToString();
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            string module = "EPR";
            var authcookievalue = authCookie.Value;
            if (RoleName == "")
            {
                RoleName = "POSTPAGEVIEWER";
            }
            if (RoleName != "POSTVENDOR")
            {
                var LogStatus = Service.HitRate.HitRateService.SaveLogUser(userID, RoleName, userType, authcookievalue, userEmail, module);
            }
            ViewData["Title"] = "List Purchase Request";
            ViewData["Controller"] = "PurchaseRequest";
            return View("~/Views/EPR/PurchaseRequest.cshtml");
        }

        public ActionResult PurchaseRequestForm()
        {
            ViewData["Title"] = "Purchase Requistion Form";
            ViewData["Controller"] = "PurchaseRequestForm";
            return View("~/Views/EPR/PurchaseRequestForm.cshtml");
        }

        public ActionResult ApprovalPurchaseRequestList()
        {
            var userID = User.Identity.GetUserId();
            string userEmail = Session["Email"].ToString();
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            string module = "EGR";
            var authcookievalue = authCookie.Value;
            if (RoleName == "")
            {
                RoleName = "POSTPAGEVIEWER";
            }
            if (RoleName != "POSTVENDOR")
            {
                var LogStatus = Service.HitRate.HitRateService.SaveLogUser(userID, RoleName, userType, authcookievalue, userEmail, module);
            }
            ViewData["Title"] = "List Approval Purchase Request";
            ViewData["Controller"] = "ApprovalPurchaseRequestList";
            return View("~/Views/EPR/ApprovalPurchaseRequestList.cshtml");
        }

        [Route("EPR/ApprovalPurchaseRequest/{prNumber}")]
        public ActionResult ApprovalPurchaseRequest(string prNumber)
        {
            var userID = User.Identity.GetUserId();
            string userEmail = Session["Email"].ToString();
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            string module = "EPR";
            var authcookievalue = authCookie.Value;
            if (RoleName == "")
            {
                RoleName = "POSTPAGEVIEWER";
            }
            if (RoleName != "POSTVENDOR")
            {
                var LogStatus = Service.HitRate.HitRateService.SaveLogUser(userID, RoleName, userType, authcookievalue, userEmail, module);
            }
            ViewData["Title"] = "Detail Approval Purchase Request";
            ViewData["Controller"] = "ApprovalPurchaseRequestFormView";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/ApprovalPurchaseRequestFormView.cshtml");
        }

        [Route("EPR/PurchaseRequestViewForm/{prNumber}")]
        public ActionResult PurchaseRequestViewForm(string prNumber)
        {
            ViewData["Title"] = "Purchase Requistion View Form";
            ViewData["Controller"] = "PurchaseRequestViewForm";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/PurchaseRequestViewForm.cshtml");
        }

        [Route("EPR/PurchaseRequestEditForm/{prNumber}")]
        public ActionResult PurchaseRequestEditForm(string prNumber)
        {
            ViewData["Title"] = "Purchase Requistion Edit Form";
            ViewData["Controller"] = "PurchaseRequestEditForm";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/PurchaseRequestEditForm.cshtml");
        }

        [Route("EPR/PurchaseRequestEditFormSAP/{prNumber}")]
        public ActionResult PurchaseRequestEditFormSAP(string prNumber)
        {
            ViewData["Title"] = "Purchase Requistion Modify Form";
            ViewData["Controller"] = "PurchaseRequestEditFormSAP";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/PurchaseRequestEditFormSAP.cshtml");
        }

        //Update 27 01 2026
        [Route("EPR/PurchaseRequestEditRevised/{prNumber}")]
        public ActionResult PurchaseRequestEditRevised(string prNumber)
        {
            ViewData["Title"] = "Purchase Requistion Modify Revised Form";
            ViewData["Controller"] = "PurchaseRequestEditRevised";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/PurchaseRequestEditRevised.cshtml");
        }

        [Route("EPR/ReplicatePurchaseRequestForm/{prNumber}")]
        public ActionResult ReplicatePurchaseRequestForm(string prNumber)
        {
            ViewData["Title"] = "Replicate Purchase Requistion Form";
            ViewData["Controller"] = "ReplicatePurchaseRequestForm";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/ReplicatePurchaseRequestForm.cshtml");
        }

        [Route("EPR/PurchaseRequestEditDraftForm/{prNumber}")]
        public ActionResult PurchaseRequestEditDraftForm(string prNumber)
        {
            ViewData["Title"] = "Purchase Requistion Edit Draft Form";
            ViewData["Controller"] = "PurchaseRequestEditDraftForm";
            ViewData["PrNumber"] = prNumber;
            return View("~/Views/EPR/PurchaseRequestEditDraftForm.cshtml");
        }

        [Route("EPR/ReportPr")]
        public ActionResult ReportPr()
        {
            ViewData["Title"] = "PR Dashboard Report";
            ViewData["Controller"] = "ReportPr";
            return View("~/Views/EPR/PurchaseRequestReport.cshtml");
        }

        [Route("EPR/GuidanceManualBook")]
        public ActionResult GuidanceManualBook()
        {
            ViewData["Title"] = "Guidance Manual Book";
            ViewData["Controller"] = "GuidanceManualBook";
            return View("~/Views/EPR/GuidanceManualBook.cshtml");
        }

        [Route("EPR/DetailReportPr")]
        public ActionResult DetailReportPr(string search = null)
        {
            ViewData["Title"] = "PR Report Detail";
            ViewData["Controller"] = "DetailReportPr";
            ViewData["Search"] = search;
            return View("~/Views/EPR/PurchaseRequestReportDetail.cshtml");
        }

        [Route("EPR/DownloadExcel")]
        public ActionResult DownloadExcel()
        {
            string filePath = Server.MapPath("~/TemplateImport/PurchaseRequestImport.xlsx");
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            string downloadName = "PurchaseRequestImport.xlsx";

            return File(filePath, contentType, downloadName);
        }
    }
}

