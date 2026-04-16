using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;
using LinqKit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using WebGrease.Activities;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController
    {
        public ActionResult DashboardWarehousePIC()
        {
            return View("WarehousePic/DashboardWarehousePIC");
        }

        public ActionResult InvoiceRequest()
        {
            var userList = _documentHelper.GetListUserByRoleName(UserRoles.IW_Yard_Leader.ToString());
            //var iONumbers = _documentHelper.GetListIONumbers(100);
            //var glAccounts = _documentHelper.GetListGlAccounts(100);
            //var costCenters = _documentHelper.GetListCostCenters(100);
            var viewModel = new InvoiceRequestViewModel()
            {
                UsersYardLeader = userList,
                //IONumbers = iONumbers,
                //GlAccounts = glAccounts,
                //CostCenters = costCenters,
            };
            return View(viewModel);
        }

        [HttpGet]
        public ActionResult GetListIoNumbers(string searchTerm)
        {
            var dbResult = _documentHelper.GetListIONumbers(100, searchTerm);
            var list = JsonConvert.SerializeObject(dbResult,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        [HttpGet]
        public ActionResult GetListCostCenters(string searchTerm)
        {
            var dbResult = _documentHelper.GetListCostCenters(100, searchTerm);
            var list = JsonConvert.SerializeObject(dbResult,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        [HttpGet]
        public ActionResult GetListGlAccounts(string searchTerm) 
        {
            var dbResult = _documentHelper.GetListGlAccounts(100, searchTerm);
            var list = JsonConvert.SerializeObject(dbResult,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        [HttpPost]
        public ActionResult GetInvoiceRequestList(InvoiceWarehouseFilterRequest param)
        {
            var userRoles = User.Identity.GetUserRoles();
            var dbResult = new List<DocumentDTO>();
            param.UserID = User.Identity.GetUserId();

            if (userRoles.Contains(UserRoles.IW_Warehouse_PIC.ToString()))
            {
                param.UserRole = UserRoles.IW_Warehouse_PIC.ToString();
                dbResult = _documentHelper.GetDocumentListWarehousePIC(param);
            }

            if (userRoles.Contains(UserRoles.IW_Yard_Leader.ToString()))
            {
                param.UserRole = UserRoles.IW_Yard_Leader.ToString();
                dbResult = _documentHelper.GetDocumentListYardLeader(param);
            }

            if (userRoles.Contains(UserRoles.IW_Warehouse_Manager.ToString()))
            {
                param.UserRole = UserRoles.IW_Warehouse_Manager.ToString();
                dbResult = _documentHelper.GetDocumentListWarehouseManager(param);
            }

            if (userRoles.Contains(UserRoles.IW_Division_Head.ToString()))
            {
                param.UserRole = UserRoles.IW_Division_Head.ToString();
                dbResult = _documentHelper.GetDocumentListDivisionHead(param);
            }
            if (userRoles.Contains(UserRoles.IW_Chief_BOD.ToString()))
            {
                param.UserRole = UserRoles.IW_Chief_BOD.ToString();
                dbResult = _documentHelper.GetDocumentListChiefBod(param);
            }
            var mapper = Mapper.Map<List<DocumentViewModel>>(dbResult);
            var list = JsonConvert.SerializeObject(mapper,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        private string SetWarehousePICStatusDesc(int documentStatus, int fileStatus)
        {
            if (documentStatus == Convert.ToInt32(DocStatus.Rejected) && fileStatus == Convert.ToInt32(FileStatus.Rejected))
            {
                return "Rejected";
            }
            if (documentStatus == Convert.ToInt32(DocStatus.Draft) && fileStatus == Convert.ToInt32(FileStatus.Draft))
            {
                return "Draft";
            }
            if (documentStatus == Convert.ToInt32(DocStatus.Inprogress) && fileStatus == Convert.ToInt32(FileStatus.Submitted))
            {
                return "Submitted";
            }
            if (documentStatus == Convert.ToInt32(DocStatus.Inprogress) && fileStatus == Convert.ToInt32(FileStatus.Resubmitted))
            {
                return "Resubmitted";
            }
            if (documentStatus == Convert.ToInt32(DocStatus.Inprogress) && fileStatus == Convert.ToInt32(FileStatus.WaitingForVerificationVendor))
            {
                return "Need Verification";
            }
            if (documentStatus == Convert.ToInt32(DocStatus.ActionNeeded) && fileStatus == Convert.ToInt32(FileStatus.ActionNeededRevisionRequired))
            {
                return "Waiting For Revision";
            }
            return "";
        }

        [HttpPost]
        public ActionResult GetDocumentById(InsertRequest param)
        {
            DocumentViewModel dataModel = new DocumentViewModel();
            var dbResult = _documentHelper.GetDocumentById(param.DocumentID);
            if(dbResult != null)
            {
                var mapper = Mapper.Map<DocumentViewModel>(dbResult);
                var filesmapper = Mapper.Map<List<FilesViewModel>>(dbResult.Files);
                mapper.Files = filesmapper;
                dataModel = mapper;
            }
            //return Json(mapper, JsonRequestBehavior.AllowGet);

            var list = JsonConvert.SerializeObject(dataModel,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        private int GetStatusCounter(int tabStatusNumber, List<DocumentDTO> documentViewModel, string userId, string userRole)
        {
            var count = 0;
            Expression<Func<DocumentDTO, bool>> whereCondition = s => s.IsActive == true;
            if (tabStatusNumber == 1) // Need Verification
            {
                int filestatus = 0;
                if (userRole == UserRoles.IW_Warehouse_PIC.ToString())
                {
                    filestatus = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
                    count = documentViewModel.Where(s => s.Files.Any(y => y.FilesStatus == filestatus) && (s.IsActive ?? false) && s.Status != Convert.ToInt32(DocStatus.Rejected)).Count();
                }
                else if (userRole == UserRoles.IW_Yard_Leader.ToString())
                {
                    filestatus = Convert.ToInt32(FileStatus.NeedApprovalYardLeader);
                    var fileAssignees = _documentHelper.GetFileAssignees(userId).Select(x => x.FilesId).ToList();
                    count = documentViewModel.Where(s => s.Files.Any(y => y.FilesStatus == filestatus && (s.IsActive ?? false) && fileAssignees.Contains(y.FilesId)) && s.Status !=  Convert.ToInt32(DocStatus.Rejected)).Count();
                } 
                else if (userRole == UserRoles.IW_Warehouse_Manager.ToString())
                {
                    filestatus = Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager);
                    count = documentViewModel.Where(s => s.Files.Any() && s.Files.All(y => y.FilesStatus == filestatus && (s.IsActive ?? false)) && s.Status != Convert.ToInt32(DocStatus.Rejected)).Count();
                }   
                else if (userRole == UserRoles.IW_Division_Head.ToString())
                {
                    filestatus = Convert.ToInt32(FileStatus.NeedApprovalDivHead);
                    count = documentViewModel.Where(s => s.Files.Any() && s.Files.All(y => y.FilesStatus == filestatus && (s.IsActive ?? false) && y.AssignedToEmployeeId?.ToLower() == userId.ToLower()) && s.Status != Convert.ToInt32(DocStatus.Rejected)).Count();
                }
                else if (userRole == UserRoles.IW_Chief_BOD.ToString())
                {
                    filestatus = Convert.ToInt32(FileStatus.NeedApprovalChief);
                    count = documentViewModel.Where(s => s.Files.Any() && s.Files.All(y => y.FilesStatus == filestatus && (s.IsActive ?? false) && y.AssignedToEmployeeId.ToLower() == userId.ToLower()) && s.Status != -1).Count();
                }
            }
            if (tabStatusNumber == 2) // Waiting For Revision
            {
                count = documentViewModel.Where(s => s.Files.Any(y => y.RevisedByEmployeeId == userId) && s.Status != Convert.ToInt32(DocStatus.Rejected)).Count();
            }
            if (tabStatusNumber == 3) // Reject
            {
                count = documentViewModel.Where(s => s.Files.Any(y => y.RejectedByEmployeeId == userId) && s.Status == Convert.ToInt32(DocStatus.Rejected)).Count();
            }
            return count;
        }

        private string GetStatusWarehousePicDescription(DocumentDTO documentViewModel, string userId, string userRole)
        {
            List<string> descriptionList = new List<string>();
            if (documentViewModel != null)
            {
                //checked every status
                //if not PIC we will use yard leader
                int? fileStatus = null;
                string description = string.Empty;
                bool isReady = false;
                if (userRole.Contains(UserRoles.IW_Warehouse_PIC.ToString())) {
                    fileStatus = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
                    description = GetEnumDescription((InvoiceWarehouseStatus.NeedVerification));
                    isReady = (documentViewModel?.Files?.Any(y => y.FilesStatus == fileStatus) ?? false) && documentViewModel?.Status != -1;
                }
                else if (userRole.Contains(UserRoles.IW_Yard_Leader.ToString()))
                {
                    fileStatus = Convert.ToInt32(FileStatus.NeedApprovalYardLeader);
                    description = GetEnumDescription((YardLeaderDocStatus.NeedApproval));
                    isReady = (documentViewModel?.Files?.Any(y => y.FilesStatus == fileStatus) ?? false) && documentViewModel?.Status != -1;
                }
                else if (userRole.Contains(UserRoles.IW_Warehouse_Manager.ToString()))
                {
                    fileStatus = Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager);
                    description = GetEnumDescription((YardLeaderDocStatus.NeedApproval));
                    isReady = (documentViewModel?.Files?.Any() ?? false) && (documentViewModel?.Files?.All(y => y.FilesStatus == fileStatus) ?? false) && documentViewModel?.Status != -1;
                }
                else if (userRole.Contains(UserRoles.IW_Division_Head.ToString()))
                {
                    fileStatus = Convert.ToInt32(FileStatus.NeedApprovalDivHead);
                    description = GetEnumDescription((YardLeaderDocStatus.NeedApproval));
                    isReady = (documentViewModel?.Files?.Any() ?? false) && (documentViewModel?.Files?.All(y => y.FilesStatus == fileStatus) ?? false) && documentViewModel?.Status != -1;
                }
                else if (userRole.Contains(UserRoles.IW_Chief_BOD.ToString()))
                {
                    fileStatus = Convert.ToInt32(FileStatus.NeedApprovalChief);
                    description = GetEnumDescription((YardLeaderDocStatus.NeedApproval));
                    isReady = (documentViewModel?.Files?.Any() ?? false) && (documentViewModel?.Files?.All(y => y.FilesStatus == fileStatus) ?? false) && documentViewModel?.Status != -1;
                }

                if (isReady)
                    descriptionList.Add(description);

                isReady = (documentViewModel?.Files?.Any(y => y.RevisedByEmployeeId == userId) ?? false) && documentViewModel?.Status != -1;
                if (isReady)
                    descriptionList.Add(GetEnumDescription(InvoiceWarehouseStatus.WaitingForRevision));

                isReady = (documentViewModel?.Files?.Any(y => y.RejectedByEmployeeId == userId) ?? false) && documentViewModel?.Status == -1;
                if (isReady)
                    descriptionList.Add(GetEnumDescription(InvoiceWarehouseStatus.Rejected));
            }
            return string.Join(",",descriptionList);
        }

        [HttpPost]
        public ActionResult UpdateFileStatusPartial(UpdateFileStatusPartialRequest param)
        {
            try
            {
                param.UserId = User.Identity.GetUserId();
                param.UserRole = User.Identity.GetUserRoles();
                param.UserName = User.Identity.GetEmployeeName(); // for vendor this value is company name
                var dbResult = _documentHelper.UpdateFileStatusPartial(param);
                return Json(new { status = dbResult });
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult UpdateFileStatusAll(UpdateFileStatusAllRequest param)
        {
            try
            {
                param.UserId = User.Identity.GetUserId();
                param.UserRole = User.Identity.GetUserRoles();
                param.UserName = User.Identity.GetEmployeeName(); // for vendor this value is company name
                var dbResult = _documentHelper.UpdateFileStatus(param);
                return Json(new { status = dbResult });
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult ApproveStatusAll(UpdateFileStatusAllRequest param)
        {
            try
            {
                param.UserId = User.Identity.GetUserId();
                param.UserRole = User.Identity.GetUserRoles();
                param.UserName = User.Identity.GetEmployeeName(); // for vendor this value is company name
                var dbResult = _documentHelper.ApproveStatusAll(param);
                return Json(new { status = dbResult });
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult DownloadMultipleFileAsZip(int documentId)
        {
            var fileBytes = _documentHelper.DownloadMultipleFileAsZip(documentId);
            string type = "application/zip";
            return File(fileBytes, type);
        }
    }
}