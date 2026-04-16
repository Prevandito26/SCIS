using App.Data.Domain;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {

        #region View
        public ActionResult EMailLogs()
        {
            ViewBag.Title = "E-Mail Logs";
            return View();
        }
        #endregion

        #region Datatables
        [HttpPost]
        public JsonResult EMailLogsDatatable(DatatableRequestModel req)
        {
            RespondModel<Outbox> respond = new RespondModel<Outbox>();
            var outboxs = Service.SVT.OutboxService.GetList();
            respond.draw = req.draw;
            respond.recordsTotal = outboxs.Count;
            respond.recordsFiltered = outboxs.Count;
            respond.data = Service.SVT.OutboxService.GetListFilter(req.start, req.length);
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region View
        [HttpGet]
        public ActionResult EMailLogsView(long Id)
        {
            ViewBag.crudMode = "U";
            var model = Service.SVT.OutboxService.GetOneById(Id);
            return PartialView("EMailLogsModal", model);
        }
        #endregion

    }
}