using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Xml.Linq;
using App.Data.Domain;
using App.Domain;
using App.Web.App_Start;

namespace App.Web.Controllers
{
    public class AuthClientController : App.Framework.Mvc.BaseController
    {
        [HttpPost]
        [AllowAnonymous]
        public JsonResult ValidateUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                using (var db = new Data.EfDbContext())
                {
                    string UserID = Domain.SiteConfiguration.UserName.ToString();
                    var uaserAccess = (from p in db.UserAccesses where p.UserID == UserID select p).FirstOrDefault();
                    if (uaserAccess != null)
                    {
                        return Json(new App.Framework.Mvc.JsonObject { 
                            Status = 1,
                            data = new
                            {
                                uaserAccess.UserID,
                                uaserAccess.FullName,
                                uaserAccess.Email,
                            },
                            Msg = "Success"
                        });
                    }
                }
            }

            //return RedirectToAction("SignIn", "Account");
            return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Invalid session" });
        }

    }
}