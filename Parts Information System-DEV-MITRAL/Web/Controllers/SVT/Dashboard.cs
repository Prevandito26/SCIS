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
        public ActionResult Dashboard()
        {
            if (TempData["Message"] != null)
            {
                ViewBag.Message = TempData["Message"];
            }
            ViewBag.Title = "Dashboard";
            List<Data.DTO.SVT.OptionDTO> Regions = Service.SVT.BranchService.GetAreaOptions();
            IEnumerable<SelectListItem> Area = from value in Regions
                                               group value by value.Value into g
                                               select new SelectListItem
                                                {
                                                    Text = g.Max(p=>p.Text),
                                                    Value = g.Max(p => p.Value),
                                                   //Group = new SelectListGroup { Name = value.Type },
                                                   Selected = false,
                                                };
            List<SelectListItem> Region = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "-- All --", Selected = true, },
            };
            List<SelectListItem> Branch = new List<SelectListItem>()
            {
                new SelectListItem() { Text =  "-- All --", Selected = true,},
            };
            List<SelectListItem> Category = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Trade", Selected = true, Value = "trade"},
                new SelectListItem() { Text = "Non-Trade", Selected = false, Value = "nonTrade"},
            };
            List<SelectListItem> Years = Enumerable.Range(2018, DateTime.Now.Year + 1 - 2018)
                                        .OrderByDescending(year => year)
                                        .Select(year => new SelectListItem
                                        {
                                            Text = year.ToString(),
                                            Value = year.ToString(),
                                            Selected = year == DateTime.Now.Year
                                        })
                                      .ToList();

            string textOutstanding = "SVL Outstanding";
            string textOnprogress = "SVL On-Progress";
            string descOutstanding = "SVL pending input from Pureps/SRM";
            string descOnprogress = "SVL status currently in draft, submitted, or approved state";
            Boolean isSuperior = false;

            if (HasAccess(new string[] { "SVTSRMLead", "SVTPurepsSuperior", "SVTSCCPHead", "SVTBranchManager" }))
            {
                textOutstanding = "SVL Outstanding & On Progress";
                descOutstanding = "SVL Pending input and on progress";

                textOnprogress = "SVL Approval";
                descOnprogress = "SVL in approval process";
                
                isSuperior = true;
            }

            var svlCompleted = Service.SVT.AssessmentService.CountSVLCompleted(GetUserBranchCode()).ToString();
            var svlOnProgress = Service.SVT.AssessmentService.CountSVLOnProgress(GetUserBranchCode(), isSuperior).ToString();
            var svlOutstanding = Service.SVT.AssessmentService.CountSVLOutstanding(GetUserBranchCode(), isSuperior).ToString();

            var vprCompleted = Service.SVT.AssessmentService.CountVPRCompleted(GetUserBranchCode()).ToString();
            var vprOnProgress = Service.SVT.AssessmentService.CountVPROnProgress(GetUserBranchCode()).ToString();
            var vprOutstanding = Service.SVT.AssessmentService.CountVPROutstanding(GetUserBranchCode()).ToString();

            var branchCompleted = Service.SVT.AssessmentService.CountBranchSVLCompleted(GetUserBranchCode()).ToString();
            var branchOnProgress = Service.SVT.AssessmentService.CountBranchSVLOnProgress(GetUserBranchCode()).ToString();
            var branchOutstanding = Service.SVT.AssessmentService.CountBranchSVLOutstanding(GetUserBranchCode()).ToString();
            
            var branchvprCompleted = Service.SVT.AssessmentService.CountBranchVPRCompleted(GetUserBranchCode()).ToString();
            var branchvprOnProgress = Service.SVT.AssessmentService.CountBranchVPROnProgress(GetUserBranchCode()).ToString();
            var branchvprOutstanding = Service.SVT.AssessmentService.CountBranchVPROutstanding(GetUserBranchCode()).ToString();

            List<ChartItemModel> SVLStatus = new List<ChartItemModel>()
            {
                new ChartItemModel() { Label = textOutstanding, Desc = descOutstanding, Url = "/SVT/StrategicVendors?ShowAll=false&Status=new", Value = svlOutstanding, Icon = "ti-alert-octagon", Color = "warning"},
                new ChartItemModel() { Label = textOnprogress, Desc = descOnprogress, Url = "/SVT/StrategicVendors?ShowAll=false&Status=onprogress", Value = svlOnProgress, Icon = "ti-refresh", Color = "primary"},
                new ChartItemModel() { Label = "SVL Completed", Desc = "SVL status marked as completed", Url = "/SVT/StrategicVendors?ShowAll=false&Status=completed", Value = svlCompleted, Icon = "ti-circle-check", Color = "success"},
            };

            List<ChartItemModel> VPRStatus = new List<ChartItemModel>()
            {
                new ChartItemModel() { Label = "VPR Outstanding", Desc = "VPR pending input from Pureps/SRM", Url = "/SVT/PerformanceVendors?ShowAll=false&Status=new", Value = vprOutstanding, Icon = "ti-alert-octagon", Color = "warning"},
                new ChartItemModel() { Label = "VPR On-Progress", Desc = "VPR status currently in draft state", Url = "/SVT/PerformanceVendors?ShowAll=false&Status=onprogress", Value = vprOnProgress, Icon = "ti-refresh", Color = "primary"},
                new ChartItemModel() { Label = "VPR Completed", Desc = "VPR status marked as completed", Url = "/SVT/PerformanceVendors?ShowAll=false&Status=completed", Value = vprCompleted, Icon = "ti-circle-check", Color = "success"},
            };

            List<ChartItemModel> BranchStatus = new List<ChartItemModel>()
            {
                new ChartItemModel() { Label = "SVL Branch Outstanding", Desc = "Total branches that have not started the SVL process", Url = "/SVT/StrategicVendors?ShowAll=true&Status=new", Value = branchOutstanding, Icon = "ti-alert-octagon", Color = "warning"},
                new ChartItemModel() { Label = "SVL Branch On-Progress", Desc = "Total branches currently working on the SVL process", Url = "/SVT/StrategicVendors?ShowAll=true&Status=onprogress", Value = branchOnProgress, Icon = "ti-refresh", Color = "primary"},
                new ChartItemModel() { Label = "SVL Branch Completed", Desc = "Total branches that have completed the SVL process", Url = "/SVT/StrategicVendors?ShowAll=true&Status=completed", Value = branchCompleted, Icon = "ti-circle-check", Color = "success"},
            };

            List<ChartItemModel> VPRBranchStatus = new List<ChartItemModel>()
            {
                new ChartItemModel() { Label = "VPR Branch Outstanding", Desc = "Total branches that have not started the SVL process", Url = "/SVT/PerformanceVendors?ShowAll=true&Status=new", Value = branchvprOutstanding, Icon = "ti-alert-octagon", Color = "warning"},
                new ChartItemModel() { Label = "VPR Branch On-Progress", Desc = "Total branches currently working on the SVL process", Url = "/SVT/PerformanceVendors?ShowAll=true&Status=onprogress", Value = branchvprOnProgress, Icon = "ti-refresh", Color = "primary"},
                new ChartItemModel() { Label = "VPR Branch Completed", Desc = "Total branches that have completed the SVL process", Url = "/SVT/PerformanceVendors?ShowAll=true&Status=completed", Value = branchvprCompleted, Icon = "ti-circle-check", Color = "success"},
            };

            ViewBag.Area = Area;
            ViewBag.Region = Region;
            ViewBag.Branch = Branch;
            ViewBag.Category = Category;
            ViewBag.Year = Years;
            ViewBag.SVLStatus = SVLStatus;
            ViewBag.VPRStatus = VPRStatus;
            ViewBag.BranchStatus = BranchStatus;
            ViewBag.VPRBranchStatus = VPRBranchStatus;
            return View();
        }
        #endregion

        [HttpGet]
        public JsonResult GetRegions(string areaCode)
        {
            List<Data.DTO.SVT.OptionDTO> Regions = Service.SVT.BranchService.GetRegionOptions(areaCode);
            IEnumerable<SelectListItem> regions = from value in Regions
                                               group value by value.Value into g
                                               select new SelectListItem
                                               {
                                                   Text = g.Max(p => p.Text),
                                                   Value = g.Max(p => p.Value),
                                                   Selected = false,
                                               };
            return Json(regions, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetBranchesByRegionCode(string regionCode)
        {
            List<Data.DTO.SVT.OptionDTO> Regions = Service.SVT.BranchService.GetBranchOptions(regionCode);

            var regions = Regions
                .GroupBy(x => x.Value)
                .Select(g => new SelectListItem
                {
                    Text = g.First().Text, 
                    Value = g.Key,       
                    Selected = false
                })
                .ToList();

            // if central service group
            if (regionCode == "Z1")
            {
                regions.Insert(0, new SelectListItem
                {
                    Text = "Nationwide",
                    Value = "4NW1",
                    Selected = false
                });
            }

            return Json(regions, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetVPRScore(string Branches)
        {
            //List<string> Branches = new List<string>();
            //Branches.Add(req?.filters.FirstOrDefault(f => f.name == "Branch").value);

            var res = Service.SVT.AssessmentService.GetVPRScore(Branches);
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public JsonResult BranchStatusAssessmentDatatable(DatatableRequestModel req)
        {
            var all = Service.SVT.AssessmentService.GetBranchStatusAssessment("strategic", null, null);
            var result = Service.SVT.AssessmentService.GetBranchStatusAssessment("strategic", req.start, req.length, req.search.value);

            RespondModel<BranchStatusAssessmentDTO> respond = new RespondModel<BranchStatusAssessmentDTO>();
            respond.draw = req.draw;
            respond.recordsTotal = all.Count;
            respond.recordsFiltered = all.Count;
            respond.data = result;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }

        public JsonResult BranchStatusAssessmentVPRDatatable(DatatableRequestModel req)
        {
            var all = Service.SVT.AssessmentService.GetBranchStatusAssessment("vpr", null, null);
            var result = Service.SVT.AssessmentService.GetBranchStatusAssessment("vpr", req.start, req.length, req.search.value);

            RespondModel<BranchStatusAssessmentDTO> respond = new RespondModel<BranchStatusAssessmentDTO>();
            respond.draw = req.draw;
            respond.recordsTotal = all.Count;
            respond.recordsFiltered = all.Count;
            respond.data = result;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SendReminder(int AssessmentId, string BusinessArea, string Branch, string Type)
        {
            try
            {
                var assessment = Service.SVT.StrategicVendorService.GetOneById(AssessmentId);
                var templateSVL = 14;
                var templateVPR = 20;

                if (assessment?.Status == "submitted") templateSVL = 17;
                if (assessment?.Status == "approved") templateSVL = 18;

                
                if(BusinessArea == null || Branch == null || Type == null) 
                    return Json(new JsonObject { Status = 1, Msg = "Error"}, JsonRequestBehavior.AllowGet);

                if (Type == "svl") 
                    Service.SVT.EmailTemplateService.SendNotification(
                        "Strategic Vendor Tools Notification",
                        BusinessArea,
                        templateSVL,
                        new { branch_name = Branch }
                    );
                else if(Type == "vpr") 
                    Service.SVT.EmailTemplateService.SendNotification(
                        "Strategic Vendor Tools Notification",
                        BusinessArea,
                        templateVPR,
                        new { branch_name = Branch }
                    );

                return Json(new JsonObject { Status = 0, Msg = "Reminder has been sent." }, JsonRequestBehavior.AllowGet);
            } catch(Exception e)
            {
                return Json(new JsonObject { Status = 1, Msg = "Error: " + e.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SendAllReminder(string Type)
        {
            try
            {
                if (Type == "svl")
                {
                    var incompleteList = Service.SVT.AssessmentService.GetBranchStatusAssessment("strategic", null, null, "false");

                    foreach (var incomplete in incompleteList)
                    {
                        Service.SVT.EmailTemplateService.SendNotification(
                            "Strategic Vendor Tools Notification",
                            incomplete.BusinessArea,
                            14,
                            new { branch_name = incomplete.Name }
                        );
                    }
                }
                else if (Type == "vpr")
                {
                    var incompleteList = Service.SVT.AssessmentService.GetBranchStatusAssessment("vpr", null, null, "false");

                    foreach (var incomplete in incompleteList)
                    {
                        Service.SVT.EmailTemplateService.SendNotification(
                            "Strategic Vendor Tools Notification",
                            incomplete.BusinessArea,
                            20,
                            new { branch_name = incomplete.Name }
                        );
                    }
                }

                return Json(new JsonObject { Status = 0, Msg = "Reminder has been sent." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new JsonObject { Status = 1, Msg = "Error: " + e.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}