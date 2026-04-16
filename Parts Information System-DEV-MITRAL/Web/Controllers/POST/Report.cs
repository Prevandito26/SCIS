using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using App.Data.Domain.EMCS;
using App.Data.Domain.POST;
using App.Service.POST;
using App.Web.App_Start;
using App.Web.Models.EMCS;
using DocumentFormat.OpenXml.EMMA;
using NPOI.SS.Formula.Functions;

namespace App.Web.Controllers.POST
{
    public partial class PostController
    {
        public ActionResult LeadTime()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            ViewBag.Menu = 3;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        public ActionResult ReportVendorPerformance()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            ViewBag.Menu = 3;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }
        public ActionResult ReportFeedbackVendorPerformance()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            ViewBag.Menu = 3;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        public ActionResult FeedbackPerformance(int id)
        {
            ApplicationTitle();
            ViewBag.Menu = 3;
            var userLogin = HttpContext.User.Identity.Name;
            var isTask = Service.POST.Report.IsTaskVendor(userLogin, id);
            var DetailPerformance = Service.POST.Report.GetDetailPerformance(id);
            ViewBag.DetailPerformance = DetailPerformance;
            if (DetailPerformance.FeedbackDate == null && isTask == 1)
            {
                return View();
            }
            else
            {
                return View("ReportFeedbackVendorPerformance");
            }
        }

        public ActionResult BopMonthlyReportIndex()
        {
            ViewBag.Menu = 3;
            return View();
        }

        public ActionResult BopMonthlyReportNewIndex()
        {
            ViewBag.Menu = 3;
            return View();
        }

        public ActionResult DownloadBOPData(SearchBOPMonthly model)
        {
            Guid guid = Guid.NewGuid();
            Session[guid.ToString()] = DownloadToExcelBop(model);

            return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
        }

        public FileResult DownloadResultReportExcelBOP(string guid)
        {
            return Session[guid] as FileResult;
        }

        private FileResult DownloadToExcelBop(SearchBOPMonthly model)
        {
            try
            {

                var output = Service.POST.Report.DownloadToExcelBOP(model);
                return File(output.ToArray(),
                 "application/vnd.ms-excel",
                 "ReportBOP.xlsx");
            }
            catch (Exception ex)
            {
                //Write the Workbook to a memory stream
                MemoryStream output = new MemoryStream();

                //Return the result to the end user
                return File(output.ToArray(),   //The binary data of the XLS file
                 "application/vnd.ms-excel",//MIME type of Excel files
                 "ReportBOP.xlsx");    //Suggested file name in the "Save as" dialog which will be displayed to the end user
            }
        }

        public JsonResult BopMonthlyReportChart(SearchBOPMonthly model)
        {
            try
            {
                var data = Service.POST.Report.GetListBopMonthlyReports(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult BopMonthlyReportTopChart(SearchBOPMonthly model)
        {
            try
            {
                var data = Service.POST.Report.GetListBopMonthlyCharts(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SaveFeedback(FeedbackFromVendorModel model)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var data = Service.POST.Report.SaveFeedbackFromVendor(model, userLogin);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetPoPaymentStatus(ParamSearchDeliveryProgress model)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var getCountStatusPO = Service.POST.Report.GetPoPaymentStatus(userLogin, model).ToList();
                var dataJson = Json(new { status = "SUCCESS", getCountStatusPO }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataPoProgressStatus(ParamSearchDeliveryProgress model)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var DataPoProgress = Service.POST.Report.GetDataPoProgressStatus(userLogin, model).ToList();
                var DataPoProgressByItem = Service.POST.Report.GetDataPoProgressStatusItem(DataPoProgress);
                var DataPoProgressByPo = Service.POST.Report.GetDataPoProgressStatusPo(DataPoProgress);
                var DataTotalAmountPoProgress = Service.POST.Report.GetDataTotalAmountPoProgress(DataPoProgress);
                var dataJson = Json(new { status = "SUCCESS", DataPoProgressByItem, DataPoProgressByPo, DataTotalAmountPoProgress }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetDataDeliveryStatus(ParamSearchDeliveryProgress model)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var DataDeliveryStatus = Service.POST.Report.GetDataDeliveryStatus(userLogin, model).ToList();
                var DataDeliveryStatusForTable = Service.POST.Report.GetDataDeliveryStatusForTable(DataDeliveryStatus);
                var dataJson = Json(new { status = "SUCCESS", DataDeliveryStatusForTable }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataOtifDellivery(ParamSearchDeliveryProgress model)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var DataOtifDelivery = Service.POST.Report.GetDataOtifDellivery(userLogin, model).ToList();
                var DataOtifDeliveryForTable = Service.POST.Report.GetDataOtifDelliveryForTable(DataOtifDelivery);
                var Month = DataOtifDelivery.Select(o => o.PoYearMonth).Distinct();
                var Good = DataOtifDelivery.Where(a => a.PerformanceVendor.Trim() == "GOOD").Select(o => o.CountPerformanceVendor).ToList();
                var Meet = DataOtifDelivery.Where(a => a.PerformanceVendor.Trim() == "MEET TARGET").Select(o => o.CountPerformanceVendor).ToList();
                var Poor = DataOtifDelivery.Where(a => a.PerformanceVendor.Trim() == "POOR").Select(o => o.CountPerformanceVendor).ToList();
                var dataJson = Json(new { status = "SUCCESS", DataOtifDelivery, DataOtifDeliveryForTable, Month, Good, Meet, Poor }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #region table List
        public JsonResult GetListReportSla(SearchReport model)
        {
            try
            {
                model.order = string.IsNullOrEmpty(model.order) ? "ASC" : model.order;
                model.sort = string.IsNullOrEmpty(model.sort) ? "PO_Number" : model.sort;
                model.limit = model.limit == 0 ? 10 : model.limit;

                var userLogin = HttpContext.User.Identity.Name;
                var rows = Service.POST.Report.GetListReportSla(userLogin, model).ToList();
                var total = Service.POST.Report.GetTotalRowSla(userLogin, model);
                var dataJson = Json(new { status = "SUCCESS", total, rows }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetListVendorPerformance(ParamSearchVendorPerformance model)
        {
            try
            {
                model.order = string.IsNullOrEmpty(model.order) ? "ASC" : model.order;
                model.sort = string.IsNullOrEmpty(model.sort) ? "PO_Number" : model.sort;
                model.limit = model.limit == 0 ? 10 : model.limit;

                var userLogin = HttpContext.User.Identity.Name;
                var rows = Service.POST.Report.GetListReportVendorPerformance(userLogin, model).ToList();
                var total = rows.Count();
                //var total = Service.POST.Report.GetTotalRowVendorPerformance(userLogin, model);
                var dataJson = Json(new { status = "SUCCESS", total, rows }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetListFeedbackVendorPerformance(ParamSearchFeedbackPerformance model)
        {
            try
            {
                model.order = string.IsNullOrEmpty(model.order) ? "ASC" : model.order;
                model.limit = model.limit == 0 ? 10 : model.limit;
                var userLogin = HttpContext.User.Identity.Name;
                var rows = Service.POST.Report.GetListFeedbackVendorPerformance(userLogin, model).ToList();
                var total = rows.Count();
                var dataJson = Json(new { status = "SUCCESS", total, rows }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetCountingFeedbackVendorPerformance(ParamSearchFeedbackPerformance model)
        {
            try
            {
                model.order = string.IsNullOrEmpty(model.order) ? "ASC" : model.order;
                model.limit = model.limit == 0 ? 10 : model.limit;
                var userLogin = HttpContext.User.Identity.Name;
                var result = Service.POST.Report.GetCountingFeedbackVendorPerformance(userLogin, model);
                var dataJson = Json(new { status = "SUCCESS", result }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetFeedbackFromVendorByVendorId(string VendorId)
        {
            try
            {
                var data = Service.POST.Report.GetFeedbackFromVendorByVendorId(VendorId);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult SentPerformance(ReportVendorPerformanceModel data, string periodFrom, string periodTo, string category)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var dataId = Service.POST.Report.SentPerformance(userLogin, data, periodFrom, periodTo, category);
                return Json(new { status = "SUCCESS", result = dataId }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "ERROR", message = ex.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SentSelectedVendor(List<ReportVendorPerformanceModel> listData, string periodFrom, string periodTo, string category)
        {
            try
            {
                foreach (var data in listData)
                {
                    var userLogin = HttpContext.User.Identity.Name;
                    var dataId = Service.POST.Report.SentPerformance(userLogin, data, periodFrom, periodTo, category);
                }
                return Json(new { status = "SUCCESS", message = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "ERROR", message = ex.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public void ExportWordToPDF(int id)
        {
            try
            {
                var detailReport = Report.GetDetailPerformance(id);
                var _periodFrom = DateTime.ParseExact(detailReport.PeriodFrom, "yyyy-MM-dd", null);
                var period = _periodFrom.ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
                var percentageGood = detailReport.PercentageGood.TrimEnd('%');
                string fileExcel = "";
                if (decimal.Parse(percentageGood) >= 80)
                {
                    fileExcel = Server.MapPath("~\\Temp\\ExportPDFVendorPerformanceGood.xls").ToString();
                }
                else
                {
                    fileExcel = Server.MapPath("~\\Temp\\ExportPDFVendorPerformancePoor.xls").ToString();
                }

                //get report details
                var userLogin = HttpContext.User.Identity.Name;
                var reportDetails = Service.POST.Report.GetListReportSla(userLogin, new SearchReport
                {
                    supplier = detailReport.VendorId,
                    startDeliveryDate = DateTime.Parse(detailReport.PeriodFrom).ToString(Global.dateformatParam),
                    endDeliveryDate = DateTime.Parse(detailReport.PeriodTo).ToString(Global.dateformatParam),
                    area = "",
                    limit = 999,
                }).ToList();

                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + '-' + "PerformanceReport" + period.Replace(" ", "");
                string filePath = Server.MapPath("~\\Upload\\POST\\" + fileName);
                string resultFilePDF = string.Empty;

                resultFilePDF = Service.POST.ExportToPDF.GenerateReportPerformancePDF(detailReport, fileExcel, fileName, filePath, reportDetails);


                DownloadPdf(resultFilePDF);

                //return Json(new { fileName = resultFilePDF, errorMessage = "" });
            }
            catch (Exception ex)
            {
                //return JsonMessage(ex.Message.ToString(), 1, "Failed");
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult TempExportWordToPDF(ParamSentPerformanceModel data, string periodFrom, string periodTo, string category)
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;
                var reportDetails = Service.POST.Report.GetListReportSla(userLogin, new SearchReport
                {
                    supplier = data.VendorId,
                    startDeliveryDate = periodFrom,
                    endDeliveryDate = periodTo,
                    area = "Central Services",
                    limit = 999,
                }).ToList();

                string fileExcel = "";
                var vendorPerformance = ((decimal)data.TotalGood / data.TotalPerformance) * 100;
                if (vendorPerformance >= 80)
                {
                    fileExcel = Server.MapPath("~\\Temp\\TempExportPDFVendorPerformanceGood.xls").ToString();
                }
                else
                {
                    fileExcel = Server.MapPath("~\\Temp\\TempExportPDFVendorPerformancePoor.xls").ToString();
                }

                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + '-' + "ExportPDFVendorPerformance";
                string filePath = Server.MapPath("~\\Upload\\POST\\" + fileName);
                string resultFilePDF = string.Empty;

                resultFilePDF = Service.POST.ExportToPDF.ConvertExcelToPDF(userLogin, data, fileExcel, filePath, fileName, periodFrom, periodTo, reportDetails);
                return Json(new { fileName = resultFilePDF, errorMessage = "" });
            }
            catch (Exception ex)
            {
                return JsonMessage(ex.Message.ToString(), 1, "Failed");
            }
        }

        //[DeleteFileAttributePost]
        [HttpGet]
        public void DownloadPdf(string file)
        {
            try
            {
                string checkFilePath = file.Substring(0, file.Length - 4);
                string fullPath = Path.Combine(Server.MapPath("~/Upload/POST/"), file);
                string[] validFileTypes = { ".doc", ".xls", ".pdf", ".zip" };
                FileInfo fileInfo = new FileInfo(file);
                string fileExt = fileInfo.Extension;
                bool isValidFile = false;
                foreach (var ext in validFileTypes)
                {
                    if (fileExt == ext)
                    {
                        isValidFile = true;
                        break;
                    }
                }
                //Content Type and Header.
                Response.ContentType = "application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + file);

                //Writing the File to Response Stream.
                Response.WriteFile(fullPath);

                //Flushing the Response.
                Response.Flush();

                //Deleting the File and ending the Response.
                System.IO.File.Delete(fullPath);
                Response.End();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }



        //public class DeleteFileAttributePost : ActionFilterAttribute
        //{
        //    public override void OnResultExecuted(ResultExecutedContext filterContext)
        //    {
        //        try
        //        {
        //            filterContext.HttpContext.Response.Flush();
        //            //convert the current filter context to file and get the file path
        //            string filePath = (filterContext.Result as FilePathResult).FileName;

        //            //delete the file after download
        //            System.IO.File.Delete(filePath);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception(ex.Message);
        //        }
        //    }
        //}

        public ActionResult ViewTempReportDoc(string vendorName, int totalPerformance, int totalGood, int totalMeet, int totalPoor, string periodFrom, string periodTo)
        {
            var percentageGood = (totalGood + totalMeet) == 0 ? 0 : Decimal.Round((((decimal)totalGood + (decimal)totalMeet) / totalPerformance) * 100, 2);
            var percentagePoor = totalPoor == 0 ? 0 : Decimal.Round(((decimal)totalPoor / totalPerformance) * 100, 2);
            DateTime _periodFrom = DateTime.ParseExact(periodFrom, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime currentDate = DateTime.Now;
            var period = _periodFrom.ToString("MMMM yyyy", new System.Globalization.CultureInfo("en-US"));
            ViewBag.vendorName = vendorName ?? "-";
            ViewBag.totalPerformance = totalPerformance;
            ViewBag.totalGood = totalGood;
            ViewBag.totalMeet = totalMeet;
            ViewBag.totalPoor = totalPoor;
            ViewBag.percentageGood = percentageGood.ToString();
            ViewBag.percentagePoor = percentagePoor.ToString();
            ViewBag.periode = period ?? "-";
            ViewBag.submitDate = currentDate.ToString("dd-MMMM-yyyy") ?? "-";
            if (percentageGood >= 80)
            {
                return View("~/Views/Post/ViewTempReportDocGood.cshtml");
            }
            else
            {
                return View("~/Views/Post/ViewTempReportDocPoor.cshtml");
            }
        }


        public ActionResult ViewReportDoc(int id)
        {
            var data = Service.POST.Report.GetDetailPerformance(id);
            DateTime _periodFrom = DateTime.Parse(data.PeriodFrom);
            DateTime _submitDate = DateTime.Parse(data.SubmitDate);
            var period = _periodFrom.ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));
            var submitDate = _submitDate.ToString("dd-MMMM-yyyy");
            var percentageGood = (data.TotalGood + data.TotalMeet) == 0 ? 0 : Decimal.Round((((decimal)data.TotalGood + (decimal)data.TotalMeet) / data.TotalItemPo) * 100, 2);
            ViewBag.data = data;
            ViewBag.periode = period ?? "-";
            ViewBag.submitDate = submitDate ?? "-";
            if (percentageGood >= 80)
            {
                return View("~/Views/Post/ViewReportDocGood.cshtml");
            }
            else
            {
                return View("~/Views/Post/ViewReportDocPoor.cshtml");
            }
        }

        [HttpGet]
        public FileResult DownloadPaymentProgressReport(
             string invoiceDateFrom,
             string invoiceDateTo,
             string vendorInvoiceNumber,
             string poNumber,
             string clearingNumber,
             string paymentScheduleFrom,
             string paymentScheduleTo,
             string invoiceStatus
             )
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;

                var ms = Service.POST.Report.GeneratePaymentProgressReportExcel(
                    userLogin ?? "",
                    invoiceDateFrom ?? "",
                    invoiceDateTo ?? "",
                    vendorInvoiceNumber ?? "",
                    poNumber ?? "",
                    clearingNumber ?? "",
                    paymentScheduleFrom ?? "",
                    paymentScheduleTo ?? "",
                    invoiceStatus ?? ""
                );

                return File(
                    ms.ToArray(),
                    "application/vnd.ms-excel",
                    "PaymentProgressReport.xlsx"
                );
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<FileResult> DownloadPaymentProgressReportAsync(
            string invoiceDateFrom,
            string invoiceDateTo,
            string vendorInvoiceNumber,
            string poNumber,
            string clearingNumber,
            string paymentScheduleFrom,
            string paymentScheduleTo,
            string invoiceStatus
        )
        {
            try
            {
                var userLogin = HttpContext.User.Identity.Name;

                var ms = await Service.POST.Report.GeneratePaymentProgressReportExcelAsync(
                    userLogin ?? "",
                    invoiceDateFrom ?? "",
                    invoiceDateTo ?? "",
                    vendorInvoiceNumber ?? "",
                    poNumber ?? "",
                    clearingNumber ?? "",
                    paymentScheduleFrom ?? "",
                    paymentScheduleTo ?? "",
                    invoiceStatus ?? ""
                );

                return File(
                    ms.ToArray(),
                    "application/vnd.ms-excel",
                    "PaymentProgressReport.xlsx"
                );
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

    }
}