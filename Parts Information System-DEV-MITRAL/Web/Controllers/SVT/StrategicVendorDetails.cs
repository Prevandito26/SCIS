using App.Data.Domain;
using App.Web.Models.SVT;
using DocumentFormat.OpenXml.Office2010.Excel;
using Ninject.Infrastructure.Language;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using App.Framework.Mvc;
using System.Dynamic;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.EMMA;
using App.Data.Domain.EMCS;
using Org.BouncyCastle.Ocsp;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {
        public ActionResult StrategicVendorDetails(Assessments model, Boolean viewOriginal = false)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM", "SVTPureps" })) return RedirectToAction("StrategicVendorDetailsView", model);
            ViewBag.Title = "Strategic Vendor Details";
            ViewBag.IsOriginal = viewOriginal;

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            if (!String.IsNullOrEmpty(model.OpenedBy) && model.OpenedBy != UserID)
            {
                // check if LastOpenedDate <= 1m
                TimeSpan? difference = DateTime.Now - model.LastOpenedDate;
                if (difference <= TimeSpan.FromMinutes(1)) {
                    TempData["Message"] = "Someone is working on " + model.Name + "!";
                    return RedirectToAction("StrategicVendors");
                }
            }


            if(model.Status == "submitted")
            {
                if(model.UpdatedBy != UserID)
                {
                    TempData["Message"] = model.Name + " has been worked by "+ model.UpdatedBy +"!";
                    return RedirectToAction("StrategicVendors");
                }
            }


            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            if(viewOriginal) model.Vendors = Service.SVT.StrategicVendorService.GetListVendorOriginal(model.Id);
            else model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id);
            return View(model);
        }

        public ActionResult StrategicVendorDetailsView(Assessments model)
        {
            ViewBag.Title = "Strategic Vendor Details";

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id);//GetVendor();
            return View(model);
        }

        public ActionResult StrategicVendorDetailsAppr(Assessments model)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRMLead", "SVTPurepsSuperior" })) return RedirectToAction("StrategicVendorDetailsView", model);

            ViewBag.Title = "Strategic Vendor Details";

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            int level = 0;

            if (HasAccess(new string[] { "SVTPurepsSuperior", "SVTSRMLead" }))
            {
                level = 1;
            }

            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id, level);
            return View(model);
        }

        #region Create
        [HttpGet]
        public ActionResult StrategicVendorDetailsApprConfirm(long Id)
        {
            ViewBag.crudMode = "I";
            ViewBag.Title = "Approve";
            var model = Service.SVT.StrategicVendorService.GetOneById(Id);

            return PartialView("StrategicVendorDetailsApprModal", model);
        }
        #endregion

        #region Post StrategicVendorDetailsApprConfirm 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StrategicVendorDetailsApprConfirm(Assessments assessments)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRMLead", "SVTPurepsSuperior" })) return RedirectToAction("StrategicVendorDetailsView", assessments);

            if (assessments.ApproveNotes != "")
            {
                Service.SVT.EmailTemplateService.SendNotification(
                    "Strategic Vendor Tools Notification",
                    assessments.BusinessArea,
                    12,
                    new { assessment_name = assessments.Name, justification = assessments.ApproveNotes }
                );
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = 'approved'," +
                    "UpdatedBy = '" + UserID + "'," +
                    "UpdatedDate = GETDATE()," +
                    "ApprovedBy = '" + UserID + "'," +
                    "ApproveNotes = '" + assessments.ApproveNotes + "', " +
                    "ApprovedDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return JsonCRUDMessage("U");
                //return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Approved!" }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });
        }
        #endregion

        #region StrategicVendorDetailsReviseConfirm
        [HttpGet]
        public ActionResult StrategicVendorDetailsReviseConfirm(long Id)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRMLead", "SVTPurepsSuperior" })) return RedirectToAction("NoAccess");

            ViewBag.crudMode = "I";
            ViewBag.Title = "Revise";
            var model = Service.SVT.StrategicVendorService.GetOneById(Id);

            return PartialView("StrategicVendorDetailsApprModal", model);
        }
        #endregion

        #region Post StrategicVendorDetailsReviseConfirm 
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult StrategicVendorDetailsReviseConfirm(Assessments assessments)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRMLead", "SVTPurepsSuperior" })) return RedirectToAction("NoAccess");

            if (assessments.ReviseNotes != "")
            {
                assessments = Service.SVT.StrategicVendorService.GetOneById(assessments.Id);
                Service.SVT.EmailTemplateService.SendNotification(
                    "Strategic Vendor Tools Notification",
                    assessments.BusinessArea,
                    15,
                    new { assessment_name = assessments.Name, justification = assessments.ReviseNotes }
                );
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = 'revise', ReviseNotes = '" + assessments.ReviseNotes + "' WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return JsonCRUDMessage("U");
                //return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Update status to Revise success!" }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult StrategicVendorDetailsAckConfirm(long Id)
        {

            ViewBag.crudMode = "I";
            var model = Service.SVT.StrategicVendorService.GetOneById(Id);
            if(model.Status == "acknowledged")
            {
                if (!HasAccess(new string[] { "Administrator", "SVTSRM" })) return RedirectToAction("StrategicVendorDetailsView", model);
            } else
            {
                if (!HasAccess(new string[] { "Administrator", "SVTSCCPHead", "SVTBranchManager" })) return RedirectToAction("StrategicVendorDetailsView", model);
            }

            return PartialView("StrategicVendorDetailsAckModal", model);
        }
        #endregion

        #region Post StrategicVendorDetailsAckConfirm 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StrategicVendorDetailsAckConfirm(Assessments assessments)
        {
            assessments = Service.SVT.StrategicVendorService.GetOneById(assessments.Id);
            if (!HasAccess(new string[] { "Administrator", "SVTSCCPHead", "SVTBranchManager" })) return RedirectToAction("NoAccess");

            if (assessments.AckNotes != "") {
                Service.SVT.EmailTemplateService.SendNotification(
                     "Strategic Vendor Tools Notification",
                     assessments.BusinessArea,
                     13,
                     new { assessment_name = assessments.Name }
                 );

                string status = "completed";

                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = '"+ status +"'," +
                    "AckNotes = '" + assessments.AckNotes + "', " +
                    "UpdatedBy = '" + UserID + "'," +
                    "UpdatedDate = GETDATE()," +
                    "AcknowledgeBy = '" + UserID + "'," +
                    "AcknowledgeDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

                int totalAV = 20;

                if (assessments.Category == "Nationwide") totalAV = 20;
                else if (assessments.Category == "A" || assessments.Type == "B") totalAV = 10;
                else totalAV = 5;

                var generateVPR = "DECLARE @AssessmentId int;\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[Assessments] (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)\r\nVALUES (\r\n'vpr',\r\n'" + assessments.Name + "',\r\n'" + assessments.Category + "',\r\n'" + assessments.BusinessArea + "',\r\n'" + assessments.StartPeriodDate + "',\r\n'" + assessments.EndPeriodDate + "',\r\n'new',\r\n'" + assessments.UpdatedBy + "',\r\n'system',\r\nGETDATE()\r\n);\r\n\r\nSET @AssessmentId = SCOPE_IDENTITY();\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors]\r\nSELECT TOP "+ totalAV +"\r\nVendorId,\r\n@AssessmentId,\r\nTransactionAmount,\r\nTransactionCategory,\r\nIndustryCode,\r\nVPRScore,\r\nVPREvaluateDate,\r\nVPRFile,\r\nVPRResult,\r\nTotPerformScore,\r\nTotPerformResult,\r\nRCASafety,\r\nRCAScore,\r\nRCAOLI,\r\nRCAOLIDesc,\r\nRCAOLIScore,\r\nRCASL,\r\nRCASLScore,\r\nRCAIC,\r\nRCAICScore,\r\nRCABU,\r\nRCABUDesc,\r\nRCABUScore,\r\nTotalScore,\r\nRiskAssessment,\r\n'system',\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\n1,\r\nnull FROM [StrategicVendorTools].[dbo].[AssessmentVendors ]\r\nWHERE AssessmentId = " + assessments.Id + " AND TotalScore >= 10 ORDER BY TransactionAmount DESC";
                Service.SVT.StrategicVendorService.ExecuteQuery(generateVPR);

                return JsonCRUDMessage("U");
                //return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Acknowledged!" }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false });
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult PotentialVendorTransfer(int AssessmentId, int AssessmentVendorId)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM", "SVTPureps" })) return RedirectToAction("NoAccess");

            ViewBag.Title = "Transfer";
            var Assessment = Service.SVT.StrategicVendorService.GetOneById(AssessmentId);
            var SVL = Service.SVT.StrategicVendorService.GetListVendorByBusinessArea(Assessment.BusinessArea, "strategic", (DateTime.Now.Year-1));

            var selectVendors = new List<SelectListItem> { new SelectListItem { Value = "", Text = "-- SELECT VENDOR --" } };
            foreach (var item in SVL)
            {
                selectVendors.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name });
            }

            ViewBag.Vendors = selectVendors;


            return PartialView(
                "PotentialVendorsTransferModal", 
                new PotentialVendorTransfer { 
                        AssessmentVendorsIdNew = AssessmentVendorId,
                        BusinessArea = Assessment.BusinessArea
                    }
                );
        }
        #endregion

        #region Post PotentialVendorTransfer 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PotentialVendorTransfer(PotentialVendorTransfer data)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM", "SVTPureps" })) return RedirectToAction("NoAccess");

            var vendor = Service.SVT.StrategicVendorService.GetVendor(data.AssessmentVendorsIdNew);
            var vendorOld = Service.SVT.StrategicVendorService.GetVendor(data.AssessmentVendorsId);

            Service.SVT.EmailTemplateService.SendNotification(
                "Strategic Vendor Tools Notification", 
                data.BusinessArea, 
                11,
                new { justification = data.Justification, vendor_name = vendor.Name }
                );

            var q = "UPDATE StrategicVendorTools.dbo.Assessments SET Status = 'submitted', UpdatedBy = '"+ UserID +"', UpdatedDate = null, ApprovedBy = null, ApprovedDate = null, ApproveNotes = null, AcknowledgeBy = null, AcknowledgeDate = null, AckNotes = null, RejectDate = null, RejectBy = null, SubmitDate = GETDATE(), SubmitBy = '"+ UserID +"', CompletedDate = null WHERE Id = " + vendorOld.AssessmentId + ";" +
                "Update StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 0 WHERE Id = " + data.AssessmentVendorsIdNew +";" +
                "Update StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 0 WHERE Id = "+ data.AssessmentVendorsId +";" +
                "INSERT INTO StrategicVendorTools.dbo.AssessmentVendors ([VendorId], [AssessmentId], [TransactionAmount], [TransactionCategory], [IndustryCode], [VPRScore], [VPREvaluateDate], [VPRFile], [VPRResult], [TotPerformScore], [TotPerformResult], [RCASafety], [RCAScore], [RCAOLI], [RCAOLIDesc], [RCAOLIScore], [RCASL], [RCASLScore], [RCAIC], [RCAICScore], [RCABU], [RCABUDesc], [RCABUScore], [TotalScore], [RiskAssessment], [CreatedBy], [CreatedDate], [UpdatedBy], [UpdatedDate], [ReplaceNote], [VendorIdBefore], [ReplaceDate], [ReplaceBy], [IsActive], [PSVIdBefore])" +
                " VALUES('"+ vendor.VendorId +"', "+ vendorOld.AssessmentId +", "+ vendor.TransactionAmount +", '"+ vendor.TransactionCategory +"', "+ vendor.IndustryCode +", '"+ vendor.VPRScore +"', '"+ vendor.VPREvaluateDate +"', '"+ vendor.VPRFile +"', '"+ vendor.VPRResult +"', '"+ vendor.TotPerformScore +"', '"+ vendor.TotPerformResult +"', '"+ vendor.RCASafety +"', "+ vendor.RCAScore +", "+ vendor.RCAOLI +", '"+ vendor.RCAOLIDesc +"', "+ vendor.RCAOLIScore +", '"+ vendor.RCASL +"', "+ vendor.RCASLScore +", "+ vendor.RCAIC +", "+ vendor.RCAICScore +", '"+ vendor.RCABU +"', '"+ vendor.RCABUDesc +"', "+ vendor.RCABUScore +", "+ vendor.TotalScore +", '"+ vendor.RiskAssessment +"', '"+ vendor.CreatedBy +"', '"+ vendor.CreatedDate +"', '"+ UserID +"', GETDATE(), '"+ data.Justification +"', "+ data.AssessmentVendorsId +", GETDATE(), '"+ UserID +"', 1, "+ vendor.Id +");";


            var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

            if (!res) return RedirectToAction("StrategicVendors");
            //if (!res) return Json(new JsonObject { Status = 1, Msg = q }, JsonRequestBehavior.AllowGet);

            var model = Service.SVT.StrategicVendorService.GetOneById(vendor.AssessmentId);
            return RedirectToAction("StrategicVendorDetailsView", model);

            return Json(new JsonObject 
            { Status = 0, Msg = data.AssessmentVendorsId.ToString() }
            , JsonRequestBehavior.AllowGet);
        }
        #endregion

        [HttpPost]
        public JsonResult ReverseTransfer(long Id, long VendorIdBefore, long PSVIdBefore)
        {
            var res = Service.SVT.StrategicVendorService.ReverseTransfer(Id, VendorIdBefore, PSVIdBefore);

            if(!res) Json(new JsonObject { Status = 1, Msg = "Failed to reverse vendor!" }, JsonRequestBehavior.AllowGet);

            return Json(new JsonObject { Status = 0, Msg = "Vendor has been reversed!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAssessmentVendor(long Id)
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM", "SVTPureps" })) return Json(new JsonObject { Status = 1, Msg = "You dont have permission to delete vendor!" }, JsonRequestBehavior.AllowGet);

            var res = Service.SVT.StrategicVendorService.DeleteVendor(Id);

            if (!res) return Json(new JsonObject { Status = 1, Msg = "Failed to delete vendor!" }, JsonRequestBehavior.AllowGet);

            return Json(new JsonObject { Status = 0, Msg = "Vendor has been deleted!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RestoreAssessmentVendor(long Id)
        {
            var res = Service.SVT.StrategicVendorService.RestoreVendor(Id);

            if (!res) Json(new JsonObject { Status = 1, Msg = "Failed to restore vendor!" }, JsonRequestBehavior.AllowGet);

            return Json(new JsonObject { Status = 0, Msg = "Vendor has been restored!" }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult StrategicVendorDetailsAck(Assessments model)
        {
            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);

            if (model.Status == "acknowledged")
            {
                if (!HasAccess(new string[] { "Administrator", "SVTSRM" })) return RedirectToAction("StrategicVendorDetailsView", model);
            }
            else
            {
                if (!HasAccess(new string[] { "Administrator", "SVTSCCPHead", "SVTBranchManager" })) return RedirectToAction("StrategicVendorDetailsView", model);
            }

            ViewBag.Title = "Strategic Vendor Details";

            model = Service.SVT.StrategicVendorService.GetOneById(model.Id);
            int level = 0;
            int limit = 100;

            if (HasAccess(new string[] { "SVTPurepsSuperior", "SVTSRMLead"}))
            {
                level = 1;
            }

            if (HasAccess(new string[] { "SVTSCCPHead", "SVTBranchManager" }))
            {
                level = 2;
            }

            if (model.Category == "Nationwide") limit = 20;
            else if (model.Category == "A" || model.Category == "B") limit = 10;
            else limit = 20;

            ViewBag.RiskCategories = GetRiskCategories();
            ViewBag.Category = model.Category;
            ViewBag.RiskAssessmentDefinition = GetRiskAssessmentDefinition();
            model.Vendors = Service.SVT.StrategicVendorService.GetListVendor(model.Id, level, limit);//GetVendor();
            return View(model);
        }

        [HttpPost]
        public JsonResult OpenAssessmentSignal(long Id)
        {
            var res = Service.SVT.AssessmentService.changeStatusOpen(Id, UserID);

            if(res) return Json(new JsonObject { Status = 0, Msg = "OK" }, JsonRequestBehavior.AllowGet);
            return Json(new JsonObject { Status = 1, Msg = "ERROR" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAssessmentById(int Id)
        {
            var res = Service.SVT.StrategicVendorService.GetAssessmentDetailsById(Id);

            return Json(res, JsonRequestBehavior.AllowGet);
        }

        void calculateAll() {
            var assessmentsList = Service.SVT.StrategicVendorService.GetList(false, GetUserBranchCode(), "", true, null, true);
            foreach (var assessments in assessmentsList)
            {
                assessments.Vendors = Service.SVT.StrategicVendorService.GetListVendor(assessments.Id);
                var financeData = Service.SVT.StrategicVendorService.CalculateFinanceData(assessments.Id, assessments.StartPeriodDate.Year, assessments.BusinessArea);
                var riskCategories = Service.SVT.StrategicVendorService.GetRiskCategories();
                var updatedData = new List<Assessments>();

                //var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = 'draft', UpdatedDate = GETDATE(), UpdatedBy = '"+ UserID +"' WHERE Id = " + assessments.Id + ";\n";
                var q = "";

                foreach (var vendor in assessments.Vendors)
                {

                    var TotPerformResult = "null";
                    var VPRResult = "null";
                    var RCASL = "null";
                    var RCASLScore = 1;
                    var RCAOLI = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.TotalTrx ?? 0;
                    var RCAOLIDesc = "null";
                    var RCAOLIScore = 0;
                    var RCABU = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.Usage ?? 0;
                    var RCABUDesc = "null";
                    var RCABUScore = 0;
                    var RCAScore = 0;

                    int HighOLI = 500;
                    int MedOLI = 100;

                    //RCAOLIDesc, RCAOLIScore
                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 500; // harusnya >= 500
                        MedOLI = 100; // harusnya >= 100
                    }
                    else if (assessments.Category == "A")
                    {
                        HighOLI = 150;
                        MedOLI = 70;
                    }
                    else if (assessments.Category == "B")
                    {
                        HighOLI = 100;
                        MedOLI = 50;
                    }
                    else
                    {
                        HighOLI = 85;
                        MedOLI = 25;
                    }

                    if (RCAOLI >= HighOLI)
                    {
                        RCAOLIDesc = "High # of Item/Service";
                        RCAOLIScore = 3;
                    }
                    else if (RCAOLI >= MedOLI)
                    {
                        RCAOLIDesc = "Medium # of Item/Service";
                        RCAOLIScore = 2;
                    }
                    else
                    {
                        RCAOLIDesc = "Low # of Item/Service";
                        RCAOLIScore = 1;
                    }

                    //RCABUDesc, RCABUScore
                    if (RCABU > 10)
                    {
                        RCABUDesc = "Nationwide";
                        RCABUScore = 3;
                    }
                    else if (RCABU > 1)
                    {
                        RCABUDesc = "Multi-Branches";
                        RCABUScore = 2;
                    }
                    else
                    {
                        RCABUDesc = "Single Branch";
                        RCABUScore = 1;
                    }

                    //TotPerformResult
                    if (vendor.VPRScore >= 3.26) TotPerformResult = "Very Satisfied";
                    else if (vendor.VPRScore >= 2.51) TotPerformResult = "Satisfied";
                    else if (vendor.VPRScore >= 1.76) TotPerformResult = "Unsatisfied";
                    else TotPerformResult = "Unacceptable";

                    //VPRResult
                    if (vendor.VPRScore >= 3.26) VPRResult = "A";
                    else if (vendor.VPRScore >= 2.51) VPRResult = "B";
                    else if (vendor.VPRScore >= 1.76) VPRResult = "C";
                    else VPRResult = "D";

                    // RCASL, RCASLScore
                    int HighRCASL = 100000;
                    int MedRCASL = 50000;

                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 100000;
                        MedOLI = 50000;
                    }
                    else if (assessments.Category == "A")
                    {
                        HighOLI = 70000;
                        MedOLI = 25000;
                    }
                    else if (assessments.Category == "B")
                    {
                        HighOLI = 25000;
                        MedOLI = 10000;
                    }
                    else
                    {
                        HighOLI = 10000;
                        MedOLI = 5000;
                    }

                    if (vendor.TransactionAmount >= HighRCASL)
                    {
                        RCASL = "High Value Item/Service";
                        RCASLScore = 3;
                    }
                    else if (vendor.TransactionAmount >= MedRCASL)
                    {
                        RCASL = "Medium Value Item/Service";
                        RCASLScore = 2;
                    }
                    else RCASL = "Low Value Item/Service";

                    // RCAScore
                    var RCASafety = (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A");
                    if (RCASafety == "Critical" || RCASafety == "High") RCAScore = 3;
                    else if (RCASafety == "Medium") RCAScore = 2;
                    else if (RCASafety == "Low") RCAScore = 1;

                    var TotalScore = (vendor.VPRScore ?? 0) + (vendor.VPRScore ?? 0) + RCAScore + (RCAOLIScore) + (RCABUScore) + (RCASLScore) + (vendor.RCAIC ?? 0);
                    var RiskAssessment = "N/A";

                    if (TotalScore >= 15) RiskAssessment = "High Risk";
                    else if (TotalScore >= 10) RiskAssessment = "Medium Risk";
                    else RiskAssessment = "Low Risk";

                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] " +
                     //"SET RCAOLI = " + RCAOLI + ", " +
                     //"SET RCAOLIDesc = '" + RCAOLIDesc + "', " +
                     //"SET RCAOLIScore = " + RCAOLIScore + ", " +
                     //"RCABU = " + RCABU + ", " +
                     "SET TransactionCategory = '" + (vendor.TransactionCategory ?? "null") + "', " +
                     "IndustryCode = " + (vendor.IndustryCode ?? 0) + ", " +
                     "RCASafety = '" + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A") + "', " +
                     "RCAScore = " + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Score ?? 0) + ", " +
                     "RCASL = '" + (RCASL ?? "null") + "', " +
                     "RCASLScore = " + (RCASLScore) + ", " +
                     "RCAIC = " + (vendor.RCAIC ?? 0) + ", " +
                     "RCAICScore = " + (vendor.RCAIC ?? 0) + ", " +
                     //"RCABUDesc = '" + (RCABUDesc ?? "null") + "', " +
                     //"RCABUScore = " + RCABUScore + ", " +
                     "TotalScore = " + TotalScore + ", " +
                     "RiskAssessment = '" + RiskAssessment + "', " +
                     "UpdatedBy = '" + UserID + "', " +
                     "UpdatedDate = GETDATE()" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                //Service.SVT.StrategicVendorService.UpdateAssessmentVendors(updatedVendor);
                if(q.Length > 0) Service.SVT.StrategicVendorService.ExecuteQuery(q);
            }
        }

        #region Submit

        [HttpPost]
        public async Task<JsonResult> StrategicVendorDetailsSave(Assessments assessments)
        {
            string action = Request.QueryString["action"];
            if (action == "calculate")
            {
                //calculateAll();
                //return Json(new App.Framework.Mvc.JsonObject
                //{
                //    Status = 0,
                //    Msg = "Calculation Success!",
                //}, JsonRequestBehavior.AllowGet);

                var financeData = Service.SVT.StrategicVendorService.CalculateFinanceData(assessments.Id, assessments.StartPeriodDate.Year, assessments.BusinessArea);
                var riskCategories = Service.SVT.StrategicVendorService.GetRiskCategories();
                var updatedData = new List<Assessments>();

                //var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = 'draft', UpdatedDate = GETDATE(), UpdatedBy = '"+ UserID +"' WHERE Id = " + assessments.Id + ";\n";
                var q = "";

                foreach (var vendor in assessments.Vendors)
                {
                    var TotPerformResult = "null";
                    var VPRResult = "null";
                    var RCASL = "null";
                    var RCASLScore = 1;
                    var RCAOLI = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.TotalTrx ?? 0;
                    var RCAOLIDesc = "null";
                    var RCAOLIScore = 0;
                    var RCABU = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.Usage ?? 0;
                    var RCABUDesc = "null";
                    var RCABUScore = 0;
                    var RCAScore = 0;

                    int HighOLI = 500;
                    int MedOLI = 100;

                    //RCAOLIDesc, RCAOLIScore
                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 500;
                        MedOLI = 100;
                    } else if(assessments.Category == "A")
                    {
                        HighOLI = 150;
                        MedOLI = 70;
                    } else if(assessments.Category == "B")
                    {
                        HighOLI = 100;
                        MedOLI = 50;
                    } else
                    {
                        HighOLI = 85;
                        MedOLI = 25;
                    }

                    if (RCAOLI >= HighOLI)
                    {
                        RCAOLIDesc = "High # of Item/Service";
                        RCAOLIScore = 3;
                    }
                    else if (RCAOLI >= MedOLI)
                    {
                        RCAOLIDesc = "Medium # of Item/Service";
                        RCAOLIScore = 2;
                    }
                    else
                    {
                        RCAOLIDesc = "Low # of Item/Service";
                        RCAOLIScore = 1;
                    }

                    //RCABUDesc, RCABUScore
                    if (RCABU > 10)
                    {
                        RCABUDesc = "Nationwide";
                        RCABUScore = 3;
                    } else if(RCABU > 1)
                    {
                        RCABUDesc = "Multi-Branches";
                        RCABUScore = 2;
                    } else
                    {
                        RCABUDesc = "Single Branch";
                        RCABUScore = 1;
                    }

                    //TotPerformResult
                    if (vendor.VPRScore >= 3.26) TotPerformResult = "Very Satisfied";
                    else if (vendor.VPRScore >= 2.51) TotPerformResult = "Satisfied";
                    else if (vendor.VPRScore >= 1.76) TotPerformResult = "Unsatisfied";
                    else TotPerformResult = "Unacceptable";

                    //VPRResult
                    if (vendor.VPRScore >= 3.26) VPRResult = "A";
                    else if (vendor.VPRScore >= 2.51) VPRResult = "B";
                    else if (vendor.VPRScore >= 1.76) VPRResult = "C";
                    else VPRResult = "D";

                    // RCASL, RCASLScore
                    int HighRCASL = 100000;
                    int MedRCASL = 50000;

                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 100000;
                        MedOLI = 50000;
                    }
                    else if (assessments.Category == "A")
                    {
                        HighOLI = 70000;
                        MedOLI = 25000;
                    }
                    else if (assessments.Category == "B")
                    {
                        HighOLI = 25000;
                        MedOLI = 10000;
                    }
                    else
                    {
                        HighOLI = 10000;
                        MedOLI = 5000;
                    }

                    if (vendor.TransactionAmount >= HighRCASL)
                    {
                        RCASL = "High Value Item/Service";
                        RCASLScore = 3;
                    }
                    else if (vendor.TransactionAmount >= MedRCASL)
                    {
                        RCASL = "Medium Value Item/Service";
                        RCASLScore = 2;
                    }
                    else RCASL = "Low Value Item/Service";

                    // RCAScore
                    var RCASafety = (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A");
                    if (RCASafety == "Critical" || RCASafety == "High") RCAScore = 3;
                    else if (RCASafety == "Medium") RCAScore = 2;
                    else if (RCASafety == "Low") RCAScore = 1;

                    var TotalScore = (vendor.VPRScore ?? 0) + (vendor.VPRScore ?? 0) + RCAScore + (RCAOLIScore) + (RCABUScore) + (RCASLScore) + (vendor.RCAIC ?? 0);
                    var RiskAssessment = "N/A";

                    if (TotalScore >= 15) RiskAssessment = "High Risk";
                    else if (TotalScore >= 10) RiskAssessment = "Medium Risk";
                    else RiskAssessment = "Low Risk";

                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] " +
                     //"SET RCAOLI = " + RCAOLI + ", " +
                     //"SET RCAOLIDesc = '" + RCAOLIDesc + "', " +
                     //"SET RCAOLIScore = " + RCAOLIScore + ", " +
                     //"RCABU = " + RCABU + ", " +
                     "SET TransactionCategory = '" + (vendor.TransactionCategory ?? "null") + "', " +
                     "IndustryCode = " + (vendor.IndustryCode ?? 0) + ", " +
                     "RCASafety = '" + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A") + "', " +
                     "RCAScore = " + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Score ?? 0) + ", " +
                     "RCASL = '" + (RCASL ?? "null") + "', " +
                     "RCASLScore = " + (RCASLScore) + ", " +
                     "RCAIC = " + (vendor.RCAIC ?? 0) + ", " +
                     "RCAICScore = " + (vendor.RCAIC ?? 0) + ", " +
                     //"RCABUDesc = '" + (RCABUDesc ?? "null") + "', " +
                     //"RCABUScore = " + RCABUScore + ", " +
                     "TotalScore = " + TotalScore+ ", " +
                     "RiskAssessment = '" + RiskAssessment + "', " +
                     "UpdatedBy = '"+ UserID +"', " +
                     "UpdatedDate = GETDATE()" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                //Service.SVT.StrategicVendorService.UpdateAssessmentVendors(updatedVendor);
                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return Json(new App.Framework.Mvc.JsonObject { 
                    Status = 0, 
                    Msg = "Calculation Success!",
                }, JsonRequestBehavior.AllowGet);
            }
            if (action == "save_as_draft")
            {
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = 'draft', UpdatedDate = GETDATE(), UpdatedBy = '"+ UserID +"' WHERE Id = " + assessments.Id + ";\n";
                var financeData = Service.SVT.StrategicVendorService.CalculateFinanceData(assessments.Id, assessments.StartPeriodDate.Year, assessments.BusinessArea);
                var riskCategories = Service.SVT.StrategicVendorService.GetRiskCategories();
                var updatedData = new List<Assessments>();

                //foreach (var vendor in assessments.Vendors)
                //{
                //    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] " +
                //     "SET RCAOLI = " + vendor.RCAOLI + ", " +
                //     "RCAOLIDesc = '" + vendor.RCAOLIDesc + "', " +
                //     "RCAOLIScore = " + vendor.RCAOLIScore + ", " +
                //     "RCABU = " + vendor.RCABU + ", " +
                //     "TransactionCategory = '" + vendor.TransactionCategory + "', " +
                //     "IndustryCode = " + (vendor.IndustryCode ?? 0) + ", " +
                //     //"VPRScore = " + vendor.VPRScore + ", " +
                //     //"VPRFile = '" + vendor.VPRFile + "', " +
                //     //"VPREvaluateDate = GETDATE(), " +
                //     //"VPRResult = '" + vendor.VPRResult + "', " +
                //     //"TotPerformScore = " + vendor.TotPerformScore + ", " +
                //     //"TotPerformResult = '" + vendor.TotPerformResult + "', " +
                //     "RCASafety = '" + vendor.RCASafety + "', " +
                //     "RCAScore = " + vendor.RCAScore + ", " +
                //     "RCASL = '" + vendor.RCASL+ "', " +
                //     "RCASLScore = " + vendor.RCASLScore + ", " +
                //     "RCAIC = " + (vendor.RCAIC ?? 0) + ", " +
                //     "RCAICScore = " + (vendor.RCAICScore ?? 0) + ", " +
                //     "RCABUDesc = '" + vendor.RCABUDesc + "', " +
                //     "RCABUScore = " + vendor.RCABUScore + ", " +
                //     "TotalScore = " + vendor.TotalScore + ", " +
                //     "RiskAssessment = '" + vendor.RiskAssessment + "', " +
                //     "UpdatedBy = '"+ UserID +"', " +
                //     "UpdatedDate = GETDATE()" +
                //     " WHERE Id = " + vendor.Id + ";\n";
                //}

                foreach (var vendor in assessments.Vendors)
                {
                    var TotPerformResult = "null";
                    var VPRResult = "null";
                    var RCASL = "null";
                    var RCASLScore = 1;
                    var RCAOLI = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.TotalTrx ?? 0;
                    var RCAOLIDesc = "null";
                    var RCAOLIScore = 0;
                    var RCABU = financeData?.Where(w => w.VendorId == vendor.VendorId)?.FirstOrDefault()?.Usage ?? 0;
                    var RCABUDesc = "null";
                    var RCABUScore = 0;
                    var RCAScore = 0;

                    int HighOLI = 500;
                    int MedOLI = 100;

                    //RCAOLIDesc, RCAOLIScore
                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 500;
                        MedOLI = 100;
                    }
                    else if (assessments.Category == "A")
                    {
                        HighOLI = 150;
                        MedOLI = 70;
                    }
                    else if (assessments.Category == "B")
                    {
                        HighOLI = 100;
                        MedOLI = 50;
                    }
                    else
                    {
                        HighOLI = 85;
                        MedOLI = 25;
                    }

                    if (RCAOLI >= HighOLI)
                    {
                        RCAOLIDesc = "High # of Item/Service";
                        RCAOLIScore = 3;
                    }
                    else if (RCAOLI >= MedOLI)
                    {
                        RCAOLIDesc = "Medium # of Item/Service";
                        RCAOLIScore = 2;
                    }
                    else
                    {
                        RCAOLIDesc = "Low # of Item/Service";
                        RCAOLIScore = 1;
                    }

                    //RCABUDesc, RCABUScore
                    if (RCABU > 10)
                    {
                        RCABUDesc = "Nationwide";
                        RCABUScore = 3;
                    }
                    else if (RCABU > 1)
                    {
                        RCABUDesc = "Multi-Branches";
                        RCABUScore = 2;
                    }
                    else
                    {
                        RCABUDesc = "Single Branch";
                        RCABUScore = 1;
                    }

                    //TotPerformResult
                    if (vendor.VPRScore >= 3.26) TotPerformResult = "Very Satisfied";
                    else if (vendor.VPRScore >= 2.51) TotPerformResult = "Satisfied";
                    else if (vendor.VPRScore >= 1.76) TotPerformResult = "Unsatisfied";
                    else TotPerformResult = "Unacceptable";

                    //VPRResult
                    if (vendor.VPRScore >= 3.26) VPRResult = "A";
                    else if (vendor.VPRScore >= 2.51) VPRResult = "B";
                    else if (vendor.VPRScore >= 1.76) VPRResult = "C";
                    else VPRResult = "D";

                    // RCASL, RCASLScore
                    int HighRCASL = 100000;
                    int MedRCASL = 50000;

                    if (assessments.Category == "Nationwide")
                    {
                        HighOLI = 100000;
                        MedOLI = 50000;
                    }
                    else if (assessments.Category == "A")
                    {
                        HighOLI = 70000;
                        MedOLI = 25000;
                    }
                    else if (assessments.Category == "B")
                    {
                        HighOLI = 25000;
                        MedOLI = 10000;
                    }
                    else
                    {
                        HighOLI = 10000;
                        MedOLI = 5000;
                    }

                    if (vendor.TransactionAmount >= HighRCASL)
                    {
                        RCASL = "High Value Item/Service";
                        RCASLScore = 3;
                    }
                    else if (vendor.TransactionAmount >= MedRCASL)
                    {
                        RCASL = "Medium Value Item/Service";
                        RCASLScore = 2;
                    }
                    else RCASL = "Low Value Item/Service";

                    // RCAScore
                    var RCASafety = (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A");
                    if (RCASafety == "Critical" || RCASafety == "High") RCAScore = 3;
                    else if (RCASafety == "Medium") RCAScore = 2;
                    else if (RCASafety == "Low") RCAScore = 1;

                    var TotalScore = (vendor.VPRScore ?? 0) + (vendor.VPRScore ?? 0) + RCAScore + (RCAOLIScore) + (RCABUScore) + (RCASLScore) + (vendor.RCAIC ?? 0);
                    var RiskAssessment = "N/A";

                    if (TotalScore >= 15) RiskAssessment = "High Risk";
                    else if (TotalScore >= 10) RiskAssessment = "Medium Risk";
                    else RiskAssessment = "Low Risk";

                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] " +
                     //"SET RCAOLI = " + RCAOLI + ", " +
                     //"SET RCAOLIDesc = '" + RCAOLIDesc + "', " +
                     //"SET RCAOLIScore = " + RCAOLIScore + ", " +
                     //"RCABU = " + RCABU + ", " +
                     "SET TransactionCategory = '" + (vendor.TransactionCategory ?? "null") + "', " +
                     "IndustryCode = " + (vendor.IndustryCode ?? 0) + ", " +
                     "RCASafety = '" + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Rank ?? "N/A") + "', " +
                     "RCAScore = " + (riskCategories?.Where(w => w.Id == vendor.IndustryCode)?.FirstOrDefault()?.Score ?? 0) + ", " +
                     "RCASL = '" + (RCASL ?? "null") + "', " +
                     "RCASLScore = " + (RCASLScore) + ", " +
                     "RCAIC = " + (vendor.RCAIC ?? 0) + ", " +
                     "RCAICScore = " + (vendor.RCAIC ?? 0) + ", " +
                     //"RCABUDesc = '" + (RCABUDesc ?? "null") + "', " +
                     //"RCABUScore = " + RCABUScore + ", " +
                     "TotalScore = " + TotalScore + ", " +
                     "RiskAssessment = '" + RiskAssessment + "', " +
                     "UpdatedBy = '" + UserID + "', " +
                     "UpdatedDate = GETDATE()" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Save as Draft Success!" }, JsonRequestBehavior.AllowGet);
            }
            if (action == "submit")
            {
                var status = "submitted";

                // revisi branch SVL by SRM
                if(assessments.Status == "completed")
                {
                    var vpr = Service.SVT.StrategicVendorService.GetOneByName(assessments.Name, true);
                    var vprlist = Service.SVT.StrategicVendorService.GetListVendor(vpr.Id);

                    //foreach (var item in assessments.Vendors)
                    //{
                    //    if (!vprlist.Any(v => v.VendorId == item.VendorId))
                    //    {
                    //        vprlist.Add(item);
                    //    }
                    //}

                    int totalAV = 20;

                    if (assessments.Category == "Nationwide") totalAV = 20;
                    else if (assessments.Category == "A" || assessments.Type == "B") totalAV = 10;
                    else totalAV = 5;

                    //var topvpr = vprlist
                    //    .Where(w => w.TotalScore >= 10)
                    //    .OrderByDescending(o => o.TransactionAmount)
                    //    .Take(totalAV)
                    //    .ToList();

                    var topvpr = new List<AssessmentVendors>();

                    foreach (var item in vprlist)
                    {
                        if(item.VPRScore != null || item.VPRScore > 0) topvpr.Add(item);
                    }

                    foreach (var item in assessments.Vendors)
                    {
                        if (item.TotalScore >= 10 && !topvpr.Any(v => v.VendorId == item.VendorId)) topvpr.Add(item);
                    }

                    var refreshVPR = Service.SVT.StrategicVendorService.RefreshAssessmentVendors(vpr.Id, topvpr);

                    Service.SVT.EmailTemplateService.SendNotification(
                        "Strategic Vendor Tools Notification",
                        assessments.BusinessArea,
                        21,
                        new { assessment_name = assessments.Name }
                    );

                    Service.SVT.StrategicVendorService.ExecuteQuery($"UPDATE StrategicVendorTools.dbo.Assessments SET Status = 'revise', UpdatedDate = GETDATE(), UpdatedBy = '{UserID}' WHERE Id = {vpr.Id}");
                    return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Submit Success" }, JsonRequestBehavior.AllowGet);


                    //int totalAV = 20;

                    //if (assessments.Category == "Nationwide") totalAV = 20;
                    //else if (assessments.Category == "A" || assessments.Type == "B") totalAV = 10;
                    //else totalAV = 5;

                    //var generateVPR = "DECLARE @AssessmentId int;\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[Assessments] (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)\r\nVALUES (\r\n'vpr',\r\n'" + assessments.Name + "',\r\n'" + assessments.Category + "',\r\n'" + assessments.BusinessArea + "',\r\n'" + assessments.StartPeriodDate + "',\r\n'" + assessments.EndPeriodDate + "',\r\n'revise',\r\n'" + UserID + "',\r\n'system',\r\nGETDATE()\r\n);\r\n\r\nSET @AssessmentId = SCOPE_IDENTITY();\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors]\r\nSELECT TOP " + totalAV + "\r\nVendorId,\r\n@AssessmentId,\r\nTransactionAmount,\r\nTransactionCategory,\r\nIndustryCode,\r\nVPRScore,\r\nVPREvaluateDate,\r\nVPRFile,\r\nVPRResult,\r\nTotPerformScore,\r\nTotPerformResult,\r\nRCASafety,\r\nRCAScore,\r\nRCAOLI,\r\nRCAOLIDesc,\r\nRCAOLIScore,\r\nRCASL,\r\nRCASLScore,\r\nRCAIC,\r\nRCAICScore,\r\nRCABU,\r\nRCABUDesc,\r\nRCABUScore,\r\nTotalScore,\r\nRiskAssessment,\r\n'system',\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\nnull,\r\n1,\r\nnull FROM [StrategicVendorTools].[dbo].[AssessmentVendors ]\r\nWHERE AssessmentId = " + assessments.Id + " AND TotalScore >= 10 ORDER BY TransactionAmount DESC";
                    //Service.SVT.StrategicVendorService.ExecuteQuery(generateVPR);

                    return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Submit Success" }, JsonRequestBehavior.AllowGet);
                }

                Service.SVT.EmailTemplateService.SendNotification(
                    "Strategic Vendor Tools Notification", 
                    assessments.BusinessArea, 
                    10, 
                    new { assessment_name = assessments.Name }
                );

                if (assessments.Type == "potential") status = "completed";


                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = '"+ status +"', UpdatedDate = GETDATE(), UpdatedBy = '"+ UserID + "', SubmitSRMDate = GETDATE(), SubmitSRMBy = '"+ UserID +"' WHERE Id = " + assessments.Id + ";\n";

                foreach (var vendor in assessments.Vendors)
                {
                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] " +
                     "SET RCAOLI = " + vendor.RCAOLI + ", " +
                     "RCAOLIDesc = '" + vendor.RCAOLIDesc + "', " +
                     "RCAOLIScore = " + vendor.RCAOLIScore + ", " +
                     "RCABU = " + vendor.RCABU + ", " +
                     "TransactionCategory = '" + vendor.TransactionCategory + "', " +
                     "IndustryCode = " + (vendor.IndustryCode ?? 0) + ", " +
                     //"VPRScore = " + vendor.VPRScore + ", " +
                     //"VPRFile = '" + vendor.VPRFile + "', " +
                     //"VPREvaluateDate = GETDATE(), " +
                     //"VPRResult = '" + vendor.VPRResult + "', " +
                     //"TotPerformScore = " + vendor.TotPerformScore + ", " +
                     //"TotPerformResult = '" + vendor.TotPerformResult + "', " +
                     "RCASafety = '" + vendor.RCASafety + "', " +
                     "RCAScore = " + vendor.RCAScore + ", " +
                     "RCASL = '" + vendor.RCASL + "', " +
                     "RCASLScore = " + vendor.RCASLScore + ", " +
                     "RCAIC = " + (vendor.RCAIC ?? 0) + ", " +
                     "RCAICScore = " + vendor.RCAICScore + ", " +
                     "RCABUDesc = '" + vendor.RCABUDesc + "', " +
                     "RCABUScore = " + vendor.RCABUScore + ", " +
                     "TotalScore = " + vendor.TotalScore + ", " +
                     "RiskAssessment = '" + vendor.RiskAssessment + "', " +
                     "UpdatedBy = '"+ UserID +"', " +
                     "UpdatedDate = GETDATE()" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Submit Success" }, JsonRequestBehavior.AllowGet);
            }
            if (action == "revise") {
                var qEmail = "EXEC msdb.dbo.sp_send_dbmail\r\n    @profile_name = 'StrategicVendor',\r\n    @recipients = 'luthfi@abimantrana.id',\r\n    @body = 'SVL Need to Revise!',\r\n    @subject = 'Strategic Vendor Tools Notification';";
                Service.SVT.StrategicVendorService.ExecuteQuery(qEmail);
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET Status = 'revise', , UpdatedDate = GETDATE(), UpdatedBy = '"+ UserID +"' WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Update status to Revise success!" }, JsonRequestBehavior.AllowGet);
            }
            if (action == "approve") {
                var qEmail = "EXEC msdb.dbo.sp_send_dbmail\r\n    @profile_name = 'StrategicVendor',\r\n    @recipients = 'luthfi@abimantrana.id',\r\n    @body = 'SVL Has been approved. Need to Acknowledge!',\r\n    @subject = 'Strategic Vendor Tools Notification';";
                Service.SVT.StrategicVendorService.ExecuteQuery(qEmail);
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = 'approved', " +
                    "UpdatedDate = GETDATE(), " +
                    "UpdatedBy = '"+ UserID +"'," +
                    "ApprovedBy = '" + UserID +"'," +
                    "ApprovedDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Approved!" }, JsonRequestBehavior.AllowGet);
            }
            if (action == "acknowledge") {
                var qEmail = "EXEC msdb.dbo.sp_send_dbmail\r\n    @profile_name = 'StrategicVendor',\r\n    @recipients = 'luthfi@abimantrana.id',\r\n    @body = 'SVL Has been completed! Please Upload VPR',\r\n    @subject = 'Strategic Vendor Tools Notification';";
                Service.SVT.StrategicVendorService.ExecuteQuery(qEmail);
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = 'completed', " +
                    "UpdatedDate = GETDATE(), " +
                    "UpdatedBy = '"+ UserID +"'," +
                    "AcknowledgeBy = '" + UserID + "'," +
                    "AcknowledgeDate = GETDATE()," +
                    "CompletedDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);

                var generateVPR = "DECLARE @AssessmentId int;\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[Assessments] (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)\r\nVALUES (\r\n'vpr',\r\n'"+ assessments.Name +"_Trade',\r\n'"+ assessments.Category +"',\r\n'"+assessments.BusinessArea+"',\r\n'"+ assessments.StartPeriodDate +"',\r\n'"+ assessments.EndPeriodDate +"',\r\n'new',\r\n'"+ UserID +"',\r\n'system',\r\nGETDATE()\r\n);\r\n\r\nSET @AssessmentId = SCOPE_IDENTITY();\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors]\r\nSELECT TOP 20\r\nVendorId,\r\n@AssessmentId,\r\nTransactionAmount,\r\nTransactionCategory,\r\nIndustryCode,\r\nVPRScore,\r\nVPREvaluateDate,\r\nVPRFile,\r\nVPRResult,\r\nTotPerformScore,\r\nTotPerformResult,\r\nRCASafety,\r\nRCAScore,\r\nRCAOLI,\r\nRCAOLIDesc,\r\nRCAOLIScore,\r\nRCASL,\r\nRCASLScore,\r\nRCAIC,\r\nRCAICScore,\r\nRCABU,\r\nRCABUDesc,\r\nRCABUScore,\r\nTotalScore,\r\nRiskAssessment,\r\n'system',\r\nnull,\r\nnull,\r\nnull\r\nFROM [StrategicVendorTools].[dbo].[AssessmentVendors ]\r\nWHERE AssessmentId = "+ assessments.Id +" AND TotalScore >= 10 ORDER BY TransactionAmount DESC";
                Service.SVT.StrategicVendorService.ExecuteQuery(generateVPR);
                //var qTrade = "DECLARE @AssessmentId int;\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[Assessments] (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)\r\nVALUES (\r\n'vpr',\r\n'"+ assessments.Name +"_Trade',\r\n'"+ assessments.Category +"',\r\n'"+assessments.BusinessArea+"',\r\n'2023-01-01',\r\n'2023-12-31',\r\n'new',\r\n'"+ UserID +"',\r\n'system',\r\nGETDATE()\r\n);\r\n\r\nSET @AssessmentId = SCOPE_IDENTITY();\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors]\r\nSELECT TOP 20\r\nVendorId,\r\n@AssessmentId,\r\nTransactionAmount,\r\nTransactionCategory,\r\nIndustryCode,\r\nVPRScore,\r\nVPREvaluateDate,\r\nVPRFile,\r\nVPRResult,\r\nTotPerformScore,\r\nTotPerformResult,\r\nRCASafety,\r\nRCAScore,\r\nRCAOLI,\r\nRCAOLIDesc,\r\nRCAOLIScore,\r\nRCASL,\r\nRCASLScore,\r\nRCAIC,\r\nRCAICScore,\r\nRCABU,\r\nRCABUDesc,\r\nRCABUScore,\r\nTotalScore,\r\nRiskAssessment,\r\n'system',\r\nnull,\r\nnull,\r\nnull\r\nFROM [StrategicVendorTools].[dbo].[AssessmentVendors ]\r\nWHERE AssessmentId = "+ assessments.Id +" AND TransactionCategory = 'trade' AND TotalScore >= 10 ORDER BY TransactionAmount DESC";
                //var qNonTrade = "DECLARE @AssessmentId int;\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[Assessments] (Type, Name, Category, BusinessArea, StartPeriodDate, EndPeriodDate, Status, InitiatedBy, CreatedBy, CreatedDate)\r\nVALUES (\r\n'vpr',\r\n'"+ assessments.Name +"_NonTrade',\r\n'"+ assessments.Category +"',\r\n'"+assessments.BusinessArea+"',\r\n'2023-01-01',\r\n'2023-12-31',\r\n'new',\r\n'"+ UserID +"',\r\n'system',\r\nGETDATE()\r\n);\r\n\r\nSET @AssessmentId = SCOPE_IDENTITY();\r\n\r\nINSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors]\r\nSELECT TOP 20\r\nVendorId,\r\n@AssessmentId,\r\nTransactionAmount,\r\nTransactionCategory,\r\nIndustryCode,\r\nVPRScore,\r\nVPREvaluateDate,\r\nVPRFile,\r\nVPRResult,\r\nTotPerformScore,\r\nTotPerformResult,\r\nRCASafety,\r\nRCAScore,\r\nRCAOLI,\r\nRCAOLIDesc,\r\nRCAOLIScore,\r\nRCASL,\r\nRCASLScore,\r\nRCAIC,\r\nRCAICScore,\r\nRCABU,\r\nRCABUDesc,\r\nRCABUScore,\r\nTotalScore,\r\nRiskAssessment,\r\n'system',\r\nnull,\r\nnull,\r\nnull\r\nFROM [StrategicVendorTools].[dbo].[AssessmentVendors ]\r\nWHERE AssessmentId = "+ assessments.Id +" AND TransactionCategory = 'nonTrade' AND TotalScore >= 10 ORDER BY TransactionAmount DESC";

                //if (assessments.Type == "strategic")
                //{
                //    Service.SVT.StrategicVendorService.ExecuteQuery(qTrade);
                //    Service.SVT.StrategicVendorService.ExecuteQuery(qNonTrade);
                //}

                if (!res) return Json(new JsonObject { Status = 1, Msg = "Submit data failed!" }, JsonRequestBehavior.AllowGet);

                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Acknowledged!" }, JsonRequestBehavior.AllowGet);
            }
            if (action == "saveVPR")
            {
                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = 'draft'," +
                    "UpdatedDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                foreach (var vendor in assessments.Vendors)
                {
                    var TotPerformResult = "null";
                    var VPRResult = "null";

                    //TotPerformResult
                    if (vendor.VPRScore >= 3.26) TotPerformResult = "Very Satisfied";
                    else if (vendor.VPRScore >= 2.51) TotPerformResult = "Satisfied";
                    else if (vendor.VPRScore >= 1.76) TotPerformResult = "Unsatisfied";
                    else TotPerformResult = "Unacceptable";

                    //VPRResult
                    if (vendor.VPRScore >= 3.26) VPRResult = "A";
                    else if (vendor.VPRScore >= 2.51) VPRResult = "B";
                    else if (vendor.VPRScore >= 1.76) VPRResult = "C";
                    else VPRResult = "D";

                    string v = "";

                    string uploadFile = null;
                    string VPREvaluateDate = "VPREvaluateDate = null";

                    if (!string.IsNullOrEmpty(vendor.VPRFile) && vendor.VPRFile.Contains(";base64"))
                    {
                        uploadFile = await UploadFile(vendor.Id,"VPR-" + assessments.Id + vendor.VendorId + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + GetExtension(vendor.VPRFile), vendor.VPRFile);
                        v += "VPRFile = '" + uploadFile + "', ";
                    }

                    if (vendor.VPREvaluateDate?.Year > 2000) VPREvaluateDate = "VPREvaluateDate = '" + vendor.VPREvaluateDate + "'";

                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] SET " +
                     "VPRScore = " + (vendor.VPRScore ?? 0) + ", " +
                     "TotalScore = RCAScore+RCAOLIScore+RCASLScore+RCAICScore+RCABUScore+ " + (vendor.VPRScore ?? 0) + ", " +
                     v +
                     VPREvaluateDate + ", " +
                     "VPRResult = '" + (VPRResult ?? "null") + "', " +
                     "TotPerformScore = " + (vendor.VPRScore ?? 0) + ", " +
                     "TotPerformResult = '" + (TotPerformResult ?? "null") + "'" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Save VPR Completed." }, JsonRequestBehavior.AllowGet);
            }
            if (action == "uploadVPR")
            {
                Service.SVT.EmailTemplateService.SendNotification(
                    "Strategic Vendor Tools Notification",
                    assessments.BusinessArea,
                    19,
                    new { assessment_name = assessments.Name }
                );

                var q = "UPDATE [StrategicVendorTools].[dbo].[Assessments] SET " +
                    "Status = 'completed',"+
                    "UpdatedDate = GETDATE()," +
                    "CompletedDate = GETDATE()" +
                    " WHERE Id = " + assessments.Id + ";\n";

                foreach (var vendor in assessments.Vendors)
                {
                    var TotPerformResult = "null";
                    var VPRResult = "null";

                    //TotPerformResult
                    if (vendor.VPRScore >= 3.26) TotPerformResult = "Very Satisfied";
                    else if (vendor.VPRScore >= 2.51) TotPerformResult = "Satisfied";
                    else if (vendor.VPRScore >= 1.76) TotPerformResult = "Unsatisfied";
                    else TotPerformResult = "Unacceptable";

                    //VPRResult
                    if (vendor.VPRScore >= 3.26) VPRResult = "A";
                    else if (vendor.VPRScore >= 2.51) VPRResult = "B";
                    else if (vendor.VPRScore >= 1.76) VPRResult = "C";
                    else VPRResult = "D";

                    string v = "";

                    string uploadFile = null;
                    string VPREvaluateDate = "VPREvaluateDate = null";

                    if (!string.IsNullOrEmpty(vendor.VPRFile) && vendor.VPRFile.Contains(";base64"))
                    {
                        uploadFile = await UploadFile(vendor.Id, "VPR-" + assessments.Id + vendor.VendorId + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + GetExtension(vendor.VPRFile), vendor.VPRFile);
                        v += "VPRFile = '"+ uploadFile +"', ";
                    }

                    if (vendor.VPREvaluateDate?.Year > 2000) VPREvaluateDate = "VPREvaluateDate = '" + vendor.VPREvaluateDate + "'";

                    q += "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] SET " +
                     "VPRScore = " + (vendor.VPRScore ?? 0) + ", " +
                     v +
                     VPREvaluateDate + ", " +
                     "VPRResult = '" + (VPRResult ?? "null") + "', " +
                     "TotPerformScore = " + (vendor.VPRScore ?? 0) + ", " +
                     "TotPerformResult = '" + (TotPerformResult ?? "null") + "'" +
                     " WHERE Id = " + vendor.Id + ";\n";
                }

                var res = Service.SVT.StrategicVendorService.ExecuteQuery(q);
                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Upload VPR Completed." }, JsonRequestBehavior.AllowGet);
            }

            return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Action Errors." }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public string GetExtension(string base64Data)
        {
            string base64Content = base64Data.Substring(base64Data.IndexOf(",") + 1);

            byte[] fileBytes = Convert.FromBase64String(base64Content);

            string fileSignature = BitConverter.ToString(fileBytes, 0, 8).Replace("-", "");

            var fileSignatures = new Dictionary<string, string>
            {
                // Images
                { "FFD8FF", "jpg" }, // JPEG
                { "89504E47", "png" }, // PNG
                { "47494638", "gif" }, // GIF
                { "49492A00", "tif" }, // TIFF (little-endian)
                { "4D4D002A", "tif" }, // TIFF (big-endian)
                { "52494646", "webp" }, // WEBP
                { "424D", "bmp" }, // BMP
                { "3C3F786D", "svg" }, // SVG (XML-based vector)

                // PDFs
                { "25504446", "pdf" }, // PDF

                // Text files
                { "EFBBBF", "txt" }, // UTF-8 Encoded Text
                { "FFFE", "txt" }, // UTF-16 LE Text
                { "FEFF", "txt" }, // UTF-16 BE Text
                { "0D0A", "txt" }, // ASCII Text with CRLF
            };

            string fileExtension = "txt";
            foreach (var signature in fileSignatures)
            {
                if (fileSignature.StartsWith(signature.Key))
                {
                    fileExtension = signature.Value;
                    break;
                }
            }

            return "." + fileExtension;
        }

        public static async Task<string> UploadFile(int Id, string attachmentFilename, string attachmentByte)
        {
            string url = "https://devapps.trakindo.co.id/ServiceSAP365/API/v1/Services/UploadFile";

            var payload = new
            {
                Id = 1,
                SecretValue = "DWh8Q~2QkK~kqwdIHS~R4sXhbq9mrQRg3PWAQbck",
                AttachmentFilename = attachmentFilename,
                AttachmentByte = attachmentByte
            };

            string jsonPayload = JsonConvert.SerializeObject(payload);

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url)
                    {
                        Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    };

                    HttpResponseMessage response = await client.SendAsync(request);

                    response.EnsureSuccessStatusCode();

                    string responseContent = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(responseContent);
                    string DocumentLink = jsonResponse["d"]?["ServerRelativeUrl"]?.ToString();
                    return DocumentLink;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

        #region calculate
        //[HttpPost]
        //public JsonResult StrategicVendorCalculate()
        //{
        //    var Id = Request.QueryString["Id"];
        //    var result = Service.SVT.StrategicVendorService.CalculateFinanceData(Convert.ToInt16(Id));
        //    return Json(new { Status = "success", Data = result.ToArray() });
        //}
        #endregion


        private List<RiskCategories> GetRiskCategories()
        {
            var RiskCategories = Service.SVT.StrategicVendorService.GetRiskCategories();

            return RiskCategories;
        }

        [HttpGet]
        public JsonResult GetIndustryStock()
        {
            var IndustryStock = Service.SVT.StrategicVendorService.GetRiskCategories();

            return Json(IndustryStock, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetItemCategories()
        {
            var ItemCategories = Service.SVT.StrategicVendorService.GetRiskAssessmentDefinition("item_category");

            return Json(ItemCategories, JsonRequestBehavior.AllowGet);
        }

        private List<RiskAssessmentDefinition> GetRiskAssessmentDefinition()
        {
            var RiskAssessmentDefinition = Service.SVT.StrategicVendorService.GetRiskAssessmentDefinition();

            return RiskAssessmentDefinition;
        }

        [HttpPost]
        public JsonResult AssessmentVendorsDelete(long Id)
        {

            var model = Service.SVT.StrategicVendorService.RemoveStrategicVendor(Id);
            if (model)
            {
                return JsonCRUDMessage("D");
            }
            return Json(new { success = false });
        }
    }
}