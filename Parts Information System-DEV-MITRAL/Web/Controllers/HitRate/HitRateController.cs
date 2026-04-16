using App.Data.DTO.GR;
using System.Configuration;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace App.Web.Controllers.HitRate
{
    public partial class HRController
    {
        public ActionResult Index()
        {
            var userID = User.Identity.GetUserId();
            var userEmail = Session["Email"];
            var userType = User.Identity.GetUserType().ToLower();
            string RoleName = Service.POST.Global.GetRoleName(userID);
            string Sid = System.Web.HttpContext.Current.Session.SessionID;
            var authCookie = System.Web.HttpContext.Current.Request.Cookies.Get(".ASPXAUTH");
            var authcookievalue = authCookie.Value;
            ViewData["UserId"] = userID;
            ViewData["UserType"] = userType;
            ViewData["Role"] = RoleName;
            ViewData["Cookie"] = authcookievalue;
            ViewData["Email"] = userEmail;
            ViewData["Title"] = "Hit Rate";
            ViewData["Controller"] = "HRController";
            return View("~/Views/HitRate/index.cshtml");
        }
    }
}

