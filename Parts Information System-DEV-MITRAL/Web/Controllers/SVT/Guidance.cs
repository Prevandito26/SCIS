using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.DTO.SVT;
using App.Framework.Mvc;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Windows.Interop;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController 
    {

        #region View
        public ActionResult Guidance()
        {
            var documents = Service.SVT.DocumentService.GetList();

            ViewBag.Title = "Guidance";
            ViewBag.Documents = documents;

            return View();
        }
        #endregion
    }
}