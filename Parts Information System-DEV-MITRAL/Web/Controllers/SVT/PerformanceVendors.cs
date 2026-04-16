using App.Data.Domain;
using App.Data.DTO.SVT;
using App.Web.Models.SVT;
using DocumentFormat.OpenXml.EMMA;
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
        public ActionResult PerformanceVendors()
        {
            ViewBag.Title = "Vendor Performance Review";

            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }

            return View();
        }

        public ActionResult VendorPerformanceReviewDetails(Assessments model)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM", "SVTPureps" })) return RedirectToAction("VendorPerformanceReviewDetailsView", model);
            ViewBag.Title = "Vendor Performance Review Details";

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            //ViewBag.Type = model.Type;
            //ViewBag.Name = model.Name;
            //ViewBag.Area = model.Area;
            //ViewBag.Period = model.Period;
            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id);
            return View(model);
        }

        public ActionResult VendorPerformanceReviewDetailsView(Assessments model)
        {
            ViewBag.Title = "Vendor Performance Review Details";

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            //ViewBag.Type = model.Type;
            //ViewBag.Name = model.Name;
            //ViewBag.Area = model.Area;
            //ViewBag.Period = model.Period;
            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id);
            return View(model);
        }
        #endregion

        #region Datatables
        public JsonResult PerformanceVendorsDatatable(DatatableRequestModel req)
        {
            List<string> Branches = new List<string>();

            Branches.AddRange(GetUserBranchCode());
            var isShowAll = Convert.ToBoolean(req?.filters.FirstOrDefault(f => f.name == "ShowAll")?.value ?? "false");
            var status = req?.filters?.FirstOrDefault(f => f.name == "Status")?.value ?? string.Empty;


            RespondModel<Assessments> respond = new RespondModel<Assessments>();

            //if (HasAccess(new string[] { "Administrator", "SVTSRM", "SVTSRMLead", "SVTSCCPHead" })) Branches.Clear();

            var vpr = Service.SVT.StrategicVendorService.GetList(true, Branches, "", isShowAll, status);

            respond.draw = req.draw;
            respond.recordsTotal = vpr.Count;
            respond.recordsFiltered = vpr.Count;

            respond.data = Service.SVT.StrategicVendorService.GetListFilter(req.start, req.length, true, Branches, req.search?.value ?? "", isShowAll, status);

            int i = 0;
            foreach (var item in respond.data)
            {
                var btnEdit = "<button title='Edit' class='edit btn-outline' id='" + item.Id + "'><i class='ti ti-pencil me-1'></i> </button>";
                var btnView = "<button title='View' class='view btn-outline' id='" + item.Id + "'><i class='ti ti-eye me-1'></i> </button>";
                var exportExcel = "<button title='Export Excel' class='exportExcel btn-outline' id='" + item.Id + "'><i class='fa fa-file-excel-o'> </i> </button>";
                var buttons = "";

                if (HasAccess(new string[] { "Administrator", "SVTPureps", "SVTSRM" }))
                {
                    if(new[] { "new", "draft", "revise" }.Contains(item.Status))
                    {
                        buttons += btnEdit;
                    } else
                    {
                        buttons += btnView;
                    }
                } else
                {
                    buttons += btnView;
                }

                respond.data[i].buttons = $"<div class='d-flex justify-content-center gap-2'>{buttons} {exportExcel}</div>";
                i++;
            }

            return Json(respond, JsonRequestBehavior.AllowGet);
        }

        #endregion

        private List<Assessments> GetPerformanceVendors(string Name)
        {
            return Service.SVT.StrategicVendorService.GetList(true, GetUserBranchCode(), Name);
        }
    }
}