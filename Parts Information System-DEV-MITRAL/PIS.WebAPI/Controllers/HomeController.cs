using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PIS.WebAPI.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }
        public ActionResult Swagger()
        {
            ViewBag.Title = "EPR - Swagger";
           
            return Redirect("~/swagger/ui/index");
        }
    }
}
