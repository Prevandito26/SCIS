using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.DTO.SVT;
using App.Domain;
using App.Framework.Mvc;
using App.Service.SVT;
using App.Web.App_Start;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Windows.Interop;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {
        #region View
        public ActionResult StrategicVendors()
        {
            ViewBag.Title = "Strategic Vendor";
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }
            
            return View();
        }
        #endregion

        #region Datatables

        public class OrderParam
        {
            public string column { get; set; }
            public string dir { get; set; }
        }

        public JsonResult StrategicVendorsDatatable(DatatableRequestModel req)
            {
            RespondModel<Assessments> respond = new RespondModel<Assessments>();
            var isShowAll = false;
            Boolean IsSuperior = false;

            if (HasAccess(new string[] { "SVTPurepsSuperior", "SVTSRMLead", "SVTSCCPHead", "SVTBranchManager" }))
            {
                IsSuperior = true;
            }

            if (HasAccess(new string[] { "SVTSRM", "SVTSRMLead", "SVTSCCPHead" }))
            {
                if (req?.filters != null)
                {
                    var showAllFilter = req.filters.FirstOrDefault(f => f?.name == "ShowAll");
                    if (showAllFilter?.value != null)
                    {
                        bool.TryParse(showAllFilter.value.ToString(), out isShowAll);
                    }
                }
            }

            var status = req?.filters?.FirstOrDefault(f => f.name == "Status")?.value ?? string.Empty;
            var strategicVendors = Service.SVT.StrategicVendorService.GetList(false, GetUserBranchCode(), "", isShowAll, status, IsSuperior);
            var data = new List<Assessments>();

            if (req.orders != null)
            {
                var orderList = new List<OrderParam>();

                foreach (var order in req.orders)
                {
                    orderList.Add(new OrderParam
                    {
                        column = req.columns[order.column].data,
                        dir = order.dir
                    }
                    );
                }

                data = Service.SVT.StrategicVendorService.GetListFilter(req.start, req.length, false, GetUserBranchCode(), req.search.value, isShowAll, status, IsSuperior, orderList);
            } else
            {
                data = Service.SVT.StrategicVendorService.GetListFilter(req.start, req.length, false, GetUserBranchCode(), req.search.value, isShowAll, status, IsSuperior, null);
            }

            int i = 0;
            foreach (var item in data)
            {
                var btnEdit = "<button title='Edit' class='edit btn-outline' id='" + item.Id + "'><i class='ti ti-pencil me-1'></i> </button>";
                var btnEditView = "<button title='View' class='edit btn-outline' id='" + item.Id + "'><i class='ti ti-eye me-1'></i> </button>";
                var btnRemove = "<button title='Delete' class='remove btn-outline' id='" + item.Id + "'><i class='ti ti-trash me-1'></i> </button>";
                var btnView = "<button title='View' class='view btn-outline' id='" + item.Id + "'><i class='ti ti-eye me-1'></i> </button>";
                var btnViewOriginal = "<button title='Original' class='viewOriginal btn-outline' id='" + item.Id + "'><i class='ti ti-history me-1'></i> </button>";
                var btnApprove = "<button title='View & Approval' class='approve btn-outline' id='" + item.Id + "'><i class='ti ti-checklist me-1'></i> </button>";
                var btnAcknowledge = "<button title='View & Acknowledgement' class='acknowledge btn-outline' id='" + item.Id + "'><i class='ti ti-checkup-list me-1'></i> </button>";
                var exportExcel = "<button title='Export Excel' class='exportExcel btn-outline' id='" + item.Id + "'><i class='fa fa-file-excel-o'> </i> </button>";
                var buttons = "";

                if (HasAccess(new string[] { "Administrator", "SVTAdmin", "SVTPureps", "SVTSRM"}))
                {
                    // multi role (Pureps + Superior)
                    if (HasAccess(new string[] { "Administrator", "SVTAdmin", "SVTPurepsSuperior", "SVTSRMLead" }))
                    {
                        if (item.Status == "submitted")
                        {
                            buttons += btnApprove;
                        }

                        if (HasAccess(new string[] { "Administrator", "SVTAdmin"}))
                        {
                            buttons += btnAcknowledge;
                        }
                    }
                    if (new[] { "new", "draft", "revise" }.Contains(item.Status)) {
                        buttons += btnEdit + btnViewOriginal;
                    }
                    if(item.Status == "submitted") {
                        buttons += btnView + btnViewOriginal;
                    }
                    if(item.Status == "approved") {
                        buttons += btnView + btnViewOriginal;
                    }
                    if(item.Status == "completed") {
                        if(HasAccess(new string[] { "SVTSRM" })) buttons += btnEdit + btnViewOriginal;
                        else buttons += btnView + btnViewOriginal;
                    }

                    
                } 
                else if (HasAccess(new string[] { "Administrator", "SVTAdmin", "SVTPurepsSuperior", "SVTSRMLead" }))
                {
                    if (new[] { "new", "draft", "revise" }.Contains(item.Status))
                    {
                        buttons += btnView + btnViewOriginal;
                    }
                    if (item.Status == "submitted")
                    {
                        buttons += btnApprove + btnViewOriginal;
                    }
                    if (item.Status == "approved")
                    {
                        buttons += btnView + btnViewOriginal;
                    }

                    if (item.Status == "completed")
                    {
                        buttons += btnView + btnViewOriginal;
                    } else
                    {
                        buttons += btnRemove;
                    }
                }
                else if (HasAccess(new string[] { "Administrator", "SVTAdmin", "SVTBranchManager", "SVTSCCPHead" }))
                {
                    if (new[] { "new", "draft", "revise" }.Contains(item.Status))
                    {
                        buttons += btnView + btnViewOriginal;
                    }
                    if (item.Status == "submitted")
                    {
                        buttons += btnView + btnViewOriginal;
                    }
                    if (item.Status == "approved")
                    {
                        buttons += btnAcknowledge + btnViewOriginal;
                    }
                    if (item.Status == "completed")
                    {
                        buttons += btnView + btnViewOriginal;
                    }
                }

                data[i].buttons = $"<div class='d-flex justify-content-center gap-2'>{buttons} {exportExcel}</div>";

                if(HasAccess(new string[] { "SVTSRMLead", "SVTPurepsSuperior" }) && item.Status == "submitted") data[i].Status = "need approval";
                if(HasAccess(new string[] { "SVTSCCPHead", "SVTBranchManager" }) && item.Status == "approved") data[i].Status = "need acknowledgement";

                i++;
            }

            respond.draw = req.draw;
            respond.recordsTotal = strategicVendors.Count;
            respond.recordsFiltered = strategicVendors.Count;
            respond.data = data;
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        ////[AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "StrategicVendors")]
        //public JsonResult GetStrategicVendorsData()
        //{
        //    var strategicVendors = Service.SVT.StrategicVendorService.GetList(); //GetStrategicVendors();
        //    return Json(new { total = 3 ,data= strategicVendors }, JsonRequestBehavior.AllowGet);
        //}
        #endregion

        //#region Strategic Vendors Details View
        //public ActionResult StrategicVendorDetails(long Id)
        //{
        //    var model = Service.SVT.BranchService.GetOneById(Id);
        //    return View(model);
        //}
        //#endregion

        private List<Assessments> GetStrategicVendors(string Name)
        {
            return Service.SVT.StrategicVendorService.GetList(false, GetUserBranchCode(), Name);
        }

        #region Create
        //[AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "MasterJobCode")]
        [HttpGet]
        public ActionResult StrategicVendorsCreate()
        {
            ViewBag.crudMode = "I";

            var months = new List<string>(){ "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

            DateTime now = DateTime.Now;
            var lastMonth = DateTime.DaysInMonth(now.Year, 12);

            var model = new App.Web.Models.SVT.StrategicVendorFormModel();
            
            //List<BranchDTO> branchs = Service.SVT.BranchService.GetList("Branch");
            //IEnumerable<SelectListItem> branchList = from branch in branchs
            //                                    select new SelectListItem
            //                                    {
            //                                        Text = branch.Name,
            //                                        Value = branch.Name,
            //                                        Selected = false,
            //                                    };

            List<SelectListItem> branchList = new List<SelectListItem> {
                new SelectListItem { Value = "", Text = "-- SELECT BRANCH --" },
            };

            //List<SelectListItem> branchTypeList = new List<SelectListItem> {
            //    new SelectListItem { Value = "", Text = "-- SELECT BRANCH --" },
            //};

            var branches = Service.SVT.BranchService.GetListBranchAndSite(null, true);

            foreach (var branch in branches)
            {
                branchList.Add(new SelectListItem { Value = branch.BusinessArea, Text = branch.Name });
                //branchTypeList.Add(new SelectListItem { Value = branch.Category, Text = branch.Category });
            }

            List<SelectListItem> monthList = new List<SelectListItem>
            {
                new SelectListItem {
                    Text = "-- SELECT MONTH --",
                    Value = "",
                    Selected = true
                }
            };

            int idx = 1; // Start from 1 to match real month indexes (Jan = 1, Feb = 2, etc.)
            foreach (var month in months)
            {
                if (idx <= now.Month) // Ensuring we don't go beyond the current month
                {
                    monthList.Add(new SelectListItem
                    {
                        Text = month,
                        Value = idx.ToString()
                    });
                }
                idx++;
            }

            // Ensure lastMonth is properly assigned before usage
            string m = now.Month > 1 ? months[now.Month - 2].Substring(0, 3) : "Dec"; // Handle January case

            // Assign model properties
            model.Type = "Potential Strategic Vendor";
            model.Name = "autogenerated";
            model.Area = "";
            model.Period = $"01 Jan {now.Year} - {m} {now.Year}"; // Properly formatted string

            ViewBag.Branch = branchList;
            ViewBag.Month = monthList;
            return PartialView("StrategicVendorsModal", model);
        }
        #endregion

        #region Create 
        [HttpPost]
        public JsonResult AddPotentialVendor(StrategicVendorFormModel req)
        {
            var Branch = Service.SVT.BranchService.GetOneById(req.Branch);
            string whereBranch = "";

            if (req.Branch != "4NW1") whereBranch += " AND T.BusinessArea = '"+ req.Branch +"'";

            string q = "DECLARE @AssessmentId int;" +
                "DECLARE @Counter INT;" +
                "DECLARE @AssessmentName NVARCHAR(255);" +
                "SELECT @Counter = COUNT(*) FROM StrategicVendorTools.dbo.Assessments WHERE Type = 'potential';" +
                "SET @AssessmentName = 'PSV_" + Branch.Name + "_"+ DateTime.Now.Year +"_' + CAST(@Counter AS NVARCHAR(10));" +
                "INSERT INTO StrategicVendorTools.dbo.Assessments (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)" +
                "VALUES ('potential',@AssessmentName,'"+ Branch.Category + "','"+ req.Branch +"','" + req.StartPeriod.ToString("yyyy-MM-dd") + "','" + req.EndPeriod.ToString("yyyy-MM-dd") + "','new','"+ UserID +"','"+ UserID +"',GETDATE());" +
                "SET @AssessmentId = SCOPE_IDENTITY();" +
                "INSERT INTO StrategicVendorTools.dbo.AssessmentVendors (VendorId, AssessmentId, TransactionAmount, RCABU, RCABUDesc, RCABUScore, RCAOLI)SELECT UsageData.VendorId,@AssessmentId,TransactionAmount,Usage as RCABU, CASE WHEN Usage > 10 THEN 'Nationwide' WHEN Usage BETWEEN 2 AND 10 THEN 'Multi-Branches' ELSE 'Single Branch' END as RCABUDesc, CASE WHEN Usage > 10 THEN 3 WHEN Usage BETWEEN 2 AND 10 THEN 2 ELSE 1 END as RCABUScore,TotalTrx as RCAOLI " +
                "FROM (SELECT t.VendorId,COUNT(DISTINCT td.BusinessArea) AS Usage,YEAR(td.Date) AS Year FROM StrategicVendorTools.dbo.Transactions as T " +
                "JOIN StrategicVendorTools.dbo.TransactionDetail as TD ON T.VendorId = TD.VendorId WHERE YEAR(TD.Date) = " + req.StartPeriod.Year + whereBranch + " GROUP BY T.VendorId, YEAR(TD.Date)) as UsageData JOIN (SELECT VendorId, SUM(TotalTrx) AS TotalTrx, Year FROM StrategicVendorTools.dbo.Transactions WHERE Year = " + req.StartPeriod.Year + " AND Month <= " + req.EndPeriod.Month + " GROUP BY VendorId, Year) as FinanceData ON FinanceData.VendorId = UsageData.VendorId " +
                "JOIN (SELECT VendorId as VendorId,SUM(ABS(Amount)) as TransactionAmount FROM StrategicVendorTools.dbo.Transactions WHERE Year = " + req.StartPeriod.Year + " AND Month <= " + req.EndPeriod.Month + " GROUP BY VendorId, Year) as AV ON AV.VendorId = UsageData.VendorId WHERE Usage > 10";
            var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

            if (!res) return Json(new JsonObject{
                Status = 1,
                Msg = "Failed!"
            }, JsonRequestBehavior.AllowGet);

            return Json(new App.Framework.Mvc.JsonObject
            {
                Status = 0,
                Msg = "Potential Vendor Added Successfully!"
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Post Edit
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public JsonResult StrategicVendorsDelete(long Id)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTPurepsSuperior" })) return Json(new JsonObject { Status = 1, Msg = "You dont have permission to delete vendor!" }, JsonRequestBehavior.AllowGet);

            var model = Service.SVT.StrategicVendorService.RemoveStrategicVendor(Id);
            if (model)
            {
                return JsonCRUDMessage("D");
            }
            return Json(new { success = false });
        }
        #endregion
    }
}