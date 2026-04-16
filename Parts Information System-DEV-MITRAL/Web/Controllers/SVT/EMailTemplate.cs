using App.Data.Domain;
using App.Framework.Mvc;
using App.Service.SVT;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Mail;
using System.Net;
using System.IO;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {

        #region View
        public ActionResult EMailTemplate()
        {
            ViewBag.Title = "E-Mail Template";
            return View();
        }
        #endregion

        #region Datatables
        [HttpPost]
        public JsonResult EMailTemplateDatatable(DatatableRequestModel req)
        {
            RespondModel<EmailTemplate> respond = new RespondModel<EmailTemplate>();
            var emailTemplates = Service.SVT.EmailTemplateService.GetList(req.search.value);
            respond.draw = req.draw;
            respond.recordsTotal = emailTemplates.Count;
            respond.recordsFiltered = emailTemplates.Count;
            respond.data = Service.SVT.EmailTemplateService.GetListFilter(req.start, req.length, req.search.value);
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult EMailTemplateCreate()
        {
            ViewBag.crudMode = "I";
            var model = new App.Data.Domain.EmailTemplate();

            return PartialView("EMailTemplateModal", model);
        }
        #endregion

        #region Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EMailTemplateCreate(EmailTemplate item)
        {
            if (ModelState.IsValid)
            {
                Service.SVT.EmailTemplateService.AddBranch(item); 
                return JsonCRUDMessage("I");
            }

            ViewBag.crudMode = "I";
            var model = new App.Data.Domain.EmailTemplate();

            return PartialView("EMailTemplateModal", model);
        }
        #endregion

        #region Edit
        [HttpGet]
        public ActionResult EMailTemplateEdit(long Id)
        {
            ViewBag.crudMode = "U";
            var model = Service.SVT.EmailTemplateService.GetOneById(Id);
            return PartialView("EMailTemplateModal", model);
        }
        #endregion

        #region Post Edit
        [HttpPost, ValidateInput(false)] // sementara ValidateInput = false (dari FE sudah sanitize) sampai menemukan solusi lain
        //[HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult EMailTemplateEdit(EmailTemplate item)
        {
            var model = Service.SVT.EmailTemplateService.SaveEmailTemplate(item);
            if (model)
            {
                return JsonCRUDMessage("U");
            }
            return Json(new JsonObject { Status = 0, Msg = "Email Template Has Been Updated!"});
        }
        #endregion

        #region Post Delete
        [HttpPost]
        public JsonResult EMailTemplateDelete(long Id)
        {
            var model = Service.SVT.EmailTemplateService.RemoveEmailTemplate(Id);
            if (model)
            {
                return JsonCRUDMessage("D");
            }
            return Json(new { success = false });
        }
        #endregion

    }
}