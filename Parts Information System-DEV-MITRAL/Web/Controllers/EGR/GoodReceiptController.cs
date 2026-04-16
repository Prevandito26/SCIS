using App.Data.DTO.GR;
using System.Configuration;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace App.Web.Controllers.EGR
{
    public partial class EGRController
    {
        public ActionResult GoodReceipt()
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
            ViewData["Title"] = "List PO";
            ViewData["Controller"] = "GoodReceipt";
            return View("~/Views/EGR/GoodReceipt.cshtml");
        }

        public ActionResult GoodReceiptForm(string data)
        {
            // Check if data is present
            if (string.IsNullOrEmpty(data))
            {
                // Redirect to another view
                return RedirectToAction("GoodReceipt", "EGR");
            }
            ViewData["Title"] = "E-GR/E-SA Form";
            ViewData["Controller"] = "GoodReceiptForm";
            //string environment = ConfigurationManager.AppSettings["Environment"];
            //ViewData["Environment"] = environment;

            var decodedData = System.Web.HttpUtility.UrlDecode(data);

            // Deserialize the JSON string back to your original array or object
            var serializer = new JavaScriptSerializer();
            var dataArray = serializer.Deserialize<POToGR[]>(decodedData);

            // Use the array as needed
            // ...

            // Example: Pass the array to the view
            ViewBag.ReceivedArray = dataArray;

            return View("~/Views/EGR/GoodReceiptForm.cshtml");
        }
        public ActionResult GoodReceiptReport()
        {
            ViewData["Title"] = "GR/SA Dashboard Report";
            ViewData["Controller"] = "GoodReceiptReport";
            return View("~/Views/EGR/GoodReceiptReport.cshtml");
        }

        public ActionResult GoodReceiptReportDetail()
        {
            ViewData["Title"] = "GR/SA Dashboard Report Detail";
            ViewData["Controller"] = "GoodReceiptReportDetail";
            return View("~/Views/EGR/GoodReceiptReportDetail.cshtml");
        }

        [Route("EGR/GuidanceManualBook")]
        public ActionResult GuidanceManualBook()
        {
            ViewData["Title"] = "Guidance Manual Book";
            ViewData["Controller"] = "GuidanceManualBook";
            return View("~/Views/EGR/GuidanceManualBook.cshtml");
        }
    }
}

