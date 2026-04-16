using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.ESM
{
    public partial class ESMController
    {
        // GET: ESMRequest
        public ActionResult SMApproval()
        {
            LogUserSM();
            ViewData["Title"] = "Service Master Approval";
            ViewData["Controller"] = "ESMAproval";
            return View("~/Views/ESM/SMAproval.cshtml");
        }
        public ActionResult SMApprovalDetail()
        {
            LogUserSM();
            ViewData["Title"] = "Service Master Approval";
            ViewData["Controller"] = "ESM";
            return View("~/Views/ESM/SMAprovalDetail.cshtml");
        }


    }
}