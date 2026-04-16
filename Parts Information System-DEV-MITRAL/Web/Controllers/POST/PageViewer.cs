using System;
using System.IO;
using System.Threading.Tasks;
using System.Web.Mvc;
using App.Data.Domain.POST;
using App.Service.POST;
using App.Web.App_Start;
using App.Web.Helper;

namespace App.Web.Controllers.POST
{
    public partial class PostController
    {
        public ActionResult PageViewer()
        {
            
            System.Web.HttpCookie fetAuth = Request.Cookies.Get("FedAuth");
           
            if (fetAuth != null)
            {
                string protocol = Request.IsSecureConnection ? "https://" : "http://";
                var host = protocol + System.Configuration.ConfigurationManager.AppSettings["UrlPortal"].ToString();
                var userid = Helper.SharepointHelper.GetUserId(host, @"application/atom+xml", fetAuth);
     
                string email = Service.POST.Global.GetEmailUserId(userid);
                userid = email.Replace("@trakindo.co.id", "").Replace("fmi.co.id", "");
                string username = Service.POST.Global.GetExistUserId(userid);             
                string rolename = Service.POST.Global.GetRoleName(userid);
                             
                
                if (rolename == "")
                {
                    rolename = "POSTVIEWER";
                    userid = email.Replace("@trakindo.co.id", "").Replace("@fmi.co.id", "");

                    Web.Helper.Authentication.WriteCookie(System.Web.HttpContext.Current, userid, userid, "POSTPAGEVIEWER", "Read", rolename, email, username, "internal");
                    ApplicationTitle();
                    ViewBag.AllowRead = AuthorizeAcces.AllowRead;
                    ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
                    ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
                    ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
                    ViewBag.Menu = 6;
                    Session["EmailPOST"]= Service.POST.Global.GetEmailUserId(userid);
                    return View();
                }
                else
                {
                    var item = Service.Master.UserAcces.GetPassword(userid, "");
                    rolename = Service.POST.Global.GetRoleName(userid);
                    Authentication.WriteCookie(System.Web.HttpContext.Current, userid, userid, rolename, "Read", rolename, email, username, "internal");
                    ApplicationTitle();
                    ViewBag.AllowRead = AuthorizeAcces.AllowRead;
                    ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
                    ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
                    ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
                    ViewBag.Menu = 6;
                    if (rolename == "POST" || rolename == "POSTEXPEDITOR" || rolename == "POSTBRANCH" || rolename == "POSTVIEWER" || rolename == "POSTHOVIEWER" || rolename =="Administrator")
                    {
                        Session["EmailPOST"] = Service.POST.Global.GetEmailUserId(userid);
                        return View();
                    }
                    else
                    {
                        return RedirectToAction("Unauthorised", "Shared");
                    }
                    
                }              
            }
            else
            {
                
                string userid = GetUserLogin();
                string username = Service.POST.Global.GetExistUserId(userid);
                var item = Service.Master.UserAcces.GetPassword(userid, "");
                string rolename = Service.POST.Global.GetRoleName(userid);

                Authentication.WriteCookie(System.Web.HttpContext.Current, userid, userid, rolename, "Read", rolename, "", username, "internal");
                ApplicationTitle();
                ViewBag.AllowRead = AuthorizeAcces.AllowRead;
                ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
                ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
                ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
                ViewBag.Menu = 6;
                Session["EmailPOST"] = Service.POST.Global.GetEmailUserId(userid);
                return View();
            }
            
        }
      
        #region table
        public JsonResult GetPOByPRNoPageViewer(string search, string typename, string offset, int fetch)
        {
            try
            {

                var data = Service.POST.PageViewer.GetPOByPRNoPageViewer(search,typename, offset, fetch);
               
                return Json(data, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetPOByPRNoPageViewerDetail(string search, string typename)
        {
            try
            {

                var data = Service.POST.PageViewer.GetPOByPRNoPageViewerDetail(search, typename);
                var datacount = data.Count;
                if (data != null)
                {


                    return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "FAILED", result = data }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

    }
}