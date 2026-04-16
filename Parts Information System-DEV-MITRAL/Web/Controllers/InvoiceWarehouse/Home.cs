using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController
    {
        //private readonly IDocumentHelper _documentHelper;

        //public InvoiceWarehouseController(IDocumentHelper documentHelper)
        //{
        //    _documentHelper = documentHelper;
        //}

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Home()
        {
            return View(new DashboardDocumentViewModel());
        }

        [HttpPost]
        public ActionResult GetCountData(InvoiceWarehouseFilterRequest param)
        {
            param.UserRole = User.Identity.GetUserRoles();
            param.IsCounter = true;
            var userId = User.Identity.GetUserId();
            param.UserID = userId;
            var model = new DashboardDocumentViewModel();

            if (param.UserRole.Contains(UserRoles.IW_Vendor.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentList(param);
                var mapper = Mapper.Map<List<DocumentViewModel>>(dbResult);
                model.TotalDraft = GetStatusCount(EnumCustomHelper.DocStatus.Draft, mapper);
                model.TotalInprogressVendor = GetStatusCount(EnumCustomHelper.DocStatus.Inprogress, mapper);
                model.TotalCompleted = GetStatusCount(EnumCustomHelper.DocStatus.Completed, mapper);
                model.TotalRejected = GetStatusCount(EnumCustomHelper.DocStatus.Rejected, mapper);
                model.TotalActionNeeded = GetStatusCount(EnumCustomHelper.DocStatus.ActionNeeded, mapper);
            }

            if (param.UserRole.Contains(UserRoles.IW_Warehouse_PIC.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentListWarehousePIC(param);
                model.TotalNeedVerification = GetStatusCounter(1, dbResult, userId, UserRoles.IW_Warehouse_PIC.ToString());
                model.TotalWaitingForRevision = GetStatusCounter(2, dbResult, userId, UserRoles.IW_Warehouse_PIC.ToString());
                model.TotalRejected = GetStatusCounter(3, dbResult, userId, UserRoles.IW_Warehouse_PIC.ToString());
            }

            if (param.UserRole.Contains(UserRoles.IW_Yard_Leader.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentListYardLeader(param);
                model.TotalNeedVerification = GetStatusCounter(1, dbResult, userId, UserRoles.IW_Yard_Leader.ToString());
                //model.TotalWaitingForRevision = GetStatusCounter(2, dbResult, userId, UserRoles.IW_Yard_Leader.ToString());
                //model.TotalRejected = GetStatusCounter(3, dbResult, userId, UserRoles.IW_Yard_Leader.ToString());
            }

            if (param.UserRole.Contains(UserRoles.IW_Warehouse_Manager.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentListWarehouseManager(param);
                model.TotalNeedVerification = GetStatusCounter(1, dbResult, userId, UserRoles.IW_Warehouse_Manager.ToString());
                //model.TotalWaitingForRevision = GetStatusCounter(2, dbResult, userId, UserRoles.IW_Warehouse_Manager.ToString());
                //model.TotalRejected = GetStatusCounter(3, dbResult, userId, UserRoles.IW_Warehouse_Manager.ToString());
            }

            if (param.UserRole.Contains(UserRoles.IW_Division_Head.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentListDivisionHead(param);
                model.TotalNeedVerification = GetStatusCounter(1, dbResult, userId, UserRoles.IW_Division_Head.ToString());
                //model.TotalWaitingForRevision = GetStatusCounter(2, dbResult, userId, UserRoles.IW_Division_Head.ToString());
                //model.TotalRejected = GetStatusCounter(3, dbResult, userId, UserRoles.IW_Division_Head.ToString());
            }

            if (param.UserRole.Contains(UserRoles.IW_Chief_BOD.ToString()))
            {
                var dbResult = _documentHelper.GetDocumentListChiefBod(param);
                model.TotalNeedVerification = GetStatusCounter(1, dbResult, userId, UserRoles.IW_Chief_BOD.ToString());
                //model.TotalWaitingForRevision = GetStatusCounter(2, dbResult, userId, UserRoles.IW_Chief_BOD.ToString());
                //model.TotalRejected = GetStatusCounter(3, dbResult, userId, UserRoles.IW_Chief_BOD.ToString());
            }

            if (param.UserRole.Contains(UserRoles.IW_Finance.ToString()))
            {
                var dbResult = _batchHelper.GetAllInvoices();
                model.TotalInvoice = dbResult.Count();
            }

            return Json(model);
        }

        private int GetStatusCount(EnumCustomHelper.DocStatus status, List<DocumentViewModel> documentViewModel)
        {
            var count = documentViewModel.AsQueryable().Where(x => x.Status == Convert.ToInt32(status)).Count();
            return count;
        }

        [HttpPost]
        public ActionResult GetDatatable(InvoiceWarehouseFilterRequest param)
        {
            param.UserRole = User.Identity.GetUserRoles();
            param.UserID = User.Identity.GetUserId();
            var dbResult = new List<DocumentDTO>();
            if (param.UserRole.Contains(UserRoles.IW_Vendor.ToString()))
                dbResult = _documentHelper.GetDocumentList(param);
            else if (param.UserRole.Contains(UserRoles.IW_Warehouse_PIC.ToString()))
            {
                dbResult = _documentHelper.GetDocumentListWarehousePIC(param);
                dbResult?.ForEach(x =>
                {
                    x.StatusDescriptionWarehousePIC = GetStatusWarehousePicDescription(x, param?.UserID, param?.UserRole);
                });
            }
            else if (param.UserRole.Contains(UserRoles.IW_Yard_Leader.ToString()))
            {
                dbResult = _documentHelper.GetDocumentListYardLeader(param);
                dbResult?.ForEach(x =>
                {
                    x.StatusDescriptionWarehousePIC = GetStatusWarehousePicDescription(x, param?.UserID, param?.UserRole);
                });
            }
            else if (param.UserRole.Contains(UserRoles.IW_Warehouse_Manager.ToString()))
            {
                dbResult = _documentHelper.GetDocumentListWarehouseManager(param);
                dbResult?.ForEach(x =>
                {
                    x.StatusDescriptionWarehousePIC = GetStatusWarehousePicDescription(x, param?.UserID, param?.UserRole);
                });
            }
            else if (param.UserRole.Contains(UserRoles.IW_Division_Head.ToString()))
            {
                dbResult = _documentHelper.GetDocumentListDivisionHead(param);
                dbResult?.ForEach(x =>
                {
                    x.StatusDescriptionWarehousePIC = GetStatusWarehousePicDescription(x, param?.UserID, param?.UserRole);
                });
            }
            else if (param.UserRole.Contains(UserRoles.IW_Chief_BOD.ToString()))
            {
                dbResult = _documentHelper.GetDocumentListChiefBod(param);
                dbResult?.ForEach(x =>
                {
                    x.StatusDescriptionWarehousePIC = GetStatusWarehousePicDescription(x, param?.UserID, param?.UserRole);
                });
            }
            var mapper = Mapper.Map<List<DocumentViewModel>>(dbResult);
            var list = JsonConvert.SerializeObject(new { data = mapper }, Formatting.None, new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });
            return Content(list, "application/json");
        }

        [HttpPost]
        public ActionResult InsertData(InsertRequest param)
        {
            try
            {
                param.UserId = User.Identity.GetUserId();
                param.UserRole = User.Identity.GetUserRoles();
                param.UserName = User.Identity.GetEmployeeName(); // for vendor this value is company name

                if(!string.IsNullOrEmpty(param?.InvoiceNumber))
                {
                    var alreadyExistByInvoiceNumber = _documentHelper.GetDocumentByInvoiceNumber(param?.InvoiceNumber?.Trim()).Where(x => x.DocumentID != param.DocumentID).Any();
                    if (alreadyExistByInvoiceNumber)
                        return Json(new { Status = -2, Message = "The Data already exists base on invoice number" });
                }

                if (!string.IsNullOrEmpty(param?.FakturPajakNumber))
                {
                    var alreadyExistByTaxFacture = _documentHelper.GetDocumentByTaxFacture(param?.FakturPajakNumber?.Trim()).Where(x => x.DocumentID != param.DocumentID).Any();
                    if (alreadyExistByTaxFacture)
                        return Json(new { Status = -2, Message = "The Data already exists base on Faktur Pajak Number" });
                }

                var dbResult = _documentHelper.InsertOrUpdate(param);
                var mapper = Mapper.Map<DocumentViewModel>(dbResult);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult UploadFiles()
        {
            string path = "";
            if (Request.Files.Count > 0)
            {
                HttpFileCollectionBase files = Request.Files;
                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFileBase file = files[i];
                    if (file != null && file.ContentLength > 0)
                    {
                        var date = DateTime.Now;
                        var fileName = Path.GetFileName(file.FileName);
                        path = Path.Combine(Server.MapPath("~/Upload/IW"), fileName);
                        file.SaveAs(path);
                    }
                }
            }
            return Json("Files uploaded successfully.");
        }

        [HttpPost]
        public ActionResult UpdateIsActiveDocument(int documentId, bool status)
        {
            var statusData = _documentHelper.UpdateStatusDocument(documentId, status);
            return Json(new { status = statusData });
        }

        [HttpPost]
        public ActionResult DownloadExcelDocumentList(InvoiceWarehouseFilterRequest param)
        {
            param.UserID = User.Identity.GetUserId();
            var workbook = _documentHelper.GenerateExcelDocumentList(param);
            string excelFile = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                var fileBytes = stream.ToArray();
                var contentDisposition = new ContentDisposition
                {
                    FileName = "Document-List.xlsx",
                    Inline = false
                };

                Response.Headers.Add("Content-Disposition", contentDisposition.ToString());
                Response.Headers.Add("Content-Type", excelFile);
                stream.Close();
                return File(fileBytes, excelFile);
            }
        }

        [HttpPost]
        public ActionResult UpdateFilesRevisionNote(UpdateFileRevisionNote param)
        {
            try
            {
                param.UserId = User.Identity.GetUserId();
                param.UserRole = User.Identity.GetUserRoles();
                param.UserName = User.Identity.GetEmployeeName(); // for vendor this value is company name
                var dbResult = _documentHelper.UpdateFilesRevisionNote(param);
                var mapper = Mapper.Map<DocumentViewModel>(dbResult);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult SendHardCopy(List<SendHardCopyRequest> paramsRequest)
        {
            try
            {
                foreach (SendHardCopyRequest request in paramsRequest)
                {
                    request.UserId = User.Identity.GetUserId();
                    request.UserRole = User.Identity.GetUserRoles();
                    request.UserName = User.Identity.GetEmployeeName();
                    request.DeliveryDate = ParseDate(request.DeliveryDateString);
                }
                var dbResult = _documentHelper.SendHardCopy(paramsRequest);
                var mapper = Mapper.Map<DocumentViewModel>(dbResult);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetHistory(int documentId)
        {
            try
            {
                var datas = _documentHelper.GetHistoryDocumentByDocumentId(documentId);
                var mapper = Mapper.Map<List<DocumentStatusHistoryViewModel>>(datas);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetFileHistory(int documentId)
        {
            try
            {
                var datas = _documentHelper.GetHistoryFilesByDocumentId(documentId);
                var mapper = Mapper.Map<List<FilesStatusHistoryDTO>>(datas);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetLogHistory(int documentId)
        {
            try
            {
                var datas = _documentHelper.GetLogHistory(documentId);
                var mapper = Mapper.Map<List<DocumentStatusHistoryDTO>>(datas);
                var list = JsonConvert.SerializeObject(mapper, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
    }
}