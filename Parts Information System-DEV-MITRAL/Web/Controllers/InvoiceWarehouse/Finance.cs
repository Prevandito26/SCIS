using App.Data.Domain.IW.Request;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Net.Mime;
using System.Web.Mvc;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController
    {
        public ActionResult DashboardFinance()
        {
            return View();
        }

        public ActionResult Detail()
        {
            return View("Finance/Detail");
        }

        [HttpPost]
        public ActionResult GetBatches(InvoiceWarehouseFilterRequest param)
        {
            var dataModel = new List<BatchesViewModel>();
            var dbResult = _batchHelper.GetBatches(param);
            if (dbResult != null)
            {
                var mapper = Mapper.Map<List<BatchesViewModel>>(dbResult);
                dataModel = mapper;
            }

            var list = JsonConvert.SerializeObject(dataModel, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            return Content(list, "application/json");
        }

        [HttpPost]
        public ActionResult GetDetailInvoice(InvoiceWarehouseFilterRequest param)
        {
            var dataModel = new List<DetailInvoiceListViewModel>();
            var dbResult = _batchHelper.GetDetailInvoiceList(param);
            if (dbResult != null)
            {
                var mapper = Mapper.Map<List<DetailInvoiceListViewModel>>(dbResult);
                dataModel = mapper;
            }

            var list = JsonConvert.SerializeObject(new { data = dataModel }, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            return Content(list, "application/json");
        }

        [HttpPost]
        public ActionResult DownloadBatchGlAccount(GetInvoiceFinanceRequest param)
        {
            var workbook = _batchHelper.GenerateSummaryGlAccount(param);
            var title = _batchHelper.GetTitleById(param);
            string excelFile = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                var fileBytes = stream.ToArray();
                var contentDisposition = new ContentDisposition
                {
                    FileName = title + ".xlsx",
                    Inline = false
                };

                Response.Headers.Add("Content-Disposition", contentDisposition.ToString());
                Response.Headers.Add("Content-Type", excelFile);
                stream.Close();
                return File(fileBytes, excelFile);
            }
        }

        [HttpPost]
        public ActionResult SendEmailInfoBacth(int batchId)
        {
            var userId = User.Identity.GetUserId();
            var isSuccess = _documentHelper.SendEmailInfoBacth(userId, batchId);
            return Json(new { status = isSuccess });
        }
    }
}