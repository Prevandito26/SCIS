using App.Data.BodyRequest;
using App.Data.Caching;
using App.Data.Domain.POST;
using App.Data.Domain.POST.CKB;
using App.Domain;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static NPOI.HSSF.Util.HSSFColor;

namespace App.Service.POST {
    public static class CkbService {
        public const string CacheName = "App.POST.CkbService";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();
        public readonly static XSSFWorkbook workbookInvApproval = new XSSFWorkbook();

        #region Class
        public class GetDataInvCKBToSAP {
            public long IdApproval { get; set; }
            public string InvoiceNumber { get; set; }
            public string FakturPajak { get; set; }
            public string ShipmentNumber { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
            public string ServiceType { get; set; }
            public decimal InvoiceAmount { get; set; }
            public string StatusSAP { get; set; }
            public string SAPReturn { get; set; }
        }

        public class TableSummaryDeliverToCkb {
            public long Id { get; set; }
            public string Items { get; set; }
            public string PRNumber { get; set; }
            public long ItemID { get; set; }
            public string Length { get; set; }
            public string Width { get; set; }
            public string Height { get; set; }
            public string Qty { get; set; }
            public int GrossWeight { get; set; }
            public string UomWeight { get; set; }
            public string Dimension { get; set; }
            public string UomDimension { get; set; }
        }

        public class ResultSummaryDeliverToCkb {
            public long Id { get; set; }
            public string DeliveryPoint { get; set; }
            public string ServiceType { get; set; }
            public string EndDestination { get; set; }
            public string EstimatedTimeArrived { get; set; }
            public int? ETA { get; set; }
            public int? Rate { get; set; }
            public decimal? Cost { get; set; }
            public string TotalQty { get; set; }
            public string AddressCode { get; set; }
            public string Status { get; set; }
            public string ShipmentNo { get; set; }
            public DateTime? RateValidFrom { get; set; }
            public DateTime? RateValidTo { get; set; }
            public string StatusShipment { get; set; }
            public string PRCreator { get; set; }
            public List<TableSummaryDeliverToCkb> TableSummary { get; set; } = new List<TableSummaryDeliverToCkb>();
        }

        private class GetHistoryShipment {
            public long Id { get; set; }
            public string Name { get; set; }
            public string EndDestinationId { get; set; }
            public string EndDestination { get; set; }
            public string ServiceType { get; set; }
            public string AddCode { get; set; }
            public string ServiceTypeId { get; set; }
            public decimal Qty { get; set; }
            public string ItemText { get; set; }
            public decimal GrossWeight { get; set; }
            public string UOMWeight { get; set; }
            public int Dimension { get; set; }
            public string UOMDimension { get; set; }
            public decimal TotalWeight { get; set; }
            public decimal TotalQty { get; set; }
            public string Status { get; set; }
        }

        private class GetHistoryShipmentByPONum {
            public long Id { get; set; }
            public string PoNumber { get; set; }
            public string AddCode { get; set; }
            public string EndDestinationId { get; set; }
            public string ETA { get; set; }
            public decimal? Cost { get; set; }
            public string DeliveryPoint { get; set; }
            public string ServiceType { get; set; }
            public string Status { get; set; }
            public string EndDestination { get; set; }
            public long ItemID { get; set; }
            public string ItemText { get; set; }
            public decimal TotalQty { get; set; }
            public decimal Qty { get; set; }
            public decimal GrossWeight { get; set; }
            public string UOMWeight { get; set; }
            public int Dimension { get; set; }
            public string UOMDimension { get; set; }
        }

        public class LogApproval {
            public string EmpID { get; set; }
            public string EmpName { get; set; }
            public string PositionName { get; set; }
            public string StatusApproval { get; set; }
            public string StepApproval { get; set; }
        }
        #endregion

        #region logic
        public static List<GetDataShipmentTrackingCkb> GetDataTrackingShipment(ShipmentTrackingCkb param) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@BasedOn", param.BasedOn));
                parameterList.Add(new SqlParameter("@TrackingNo", param.TrackingNo));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetDataShipmentTrackingCkb>(
                               @"exec [dbo].[sp_GetDataShipmentTrackingCkb] 
                               @BasedOn,
                               @TrackingNo",
                               parameters
                           ).ToList();
                return data;
            }
        }

        public static List<GetCalculateShipmentRate> GetCalculateShipmentRate (ShipmentRateCkb param) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@deliveryPoint", param.DeliveryPoint));
                parameterList.Add(new SqlParameter("@destination", param.Destination));
                parameterList.Add(new SqlParameter("@weight", param.Weight));
                parameterList.Add(new SqlParameter("@serviceType", param.ServiceType));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetCalculateShipmentRate>(
                               @"exec [dbo].[sp_GetCalculateShipmentRate] 
                               @deliveryPoint,
                               @destination,
                               @weight,
                               @serviceType",
                               parameters
                           ).ToList();
                return data;
            }
        }

        public static List<GetDataDeliverToCkb> GetDataDeliverToCkb(DeliverToCkbParam model) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@poNum", model.PoNum));
                if(model.PoItem != null) {
                    parameterList.Add(new SqlParameter("@poItem", model.PoItem));
                }
                else {
                    parameterList.Add(new SqlParameter("@poItem", DBNull.Value));
                }

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetDataDeliverToCkb>(
                               @"exec [dbo].[sp_GetDataDeliverToCkb] 
                               @poNum,
                               @poItem",
                               parameters
                           ).ToList();

                return data;
            }
        }

        public static List<GetDataApprovalCKB> GetDataInvoiceCKBApproval(InvoiceCKBApprovalParam model) {
            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                if(model.Destination != null) {
                    parameterList.Add(new SqlParameter("@destination", model.Destination));
                }
                else {
                    parameterList.Add(new SqlParameter("@destination", DBNull.Value));
                }

                if (model.ServiceType != null) {
                    parameterList.Add(new SqlParameter("@servicetype", model.ServiceType));
                }
                else {
                    parameterList.Add(new SqlParameter("@servicetype", DBNull.Value));
                }

                if (model.Status != null) {
                    parameterList.Add(new SqlParameter("@status", model.Status));
                }
                else {
                    parameterList.Add(new SqlParameter("@status", DBNull.Value));
                }

                if (model.DANo != null) {
                    parameterList.Add(new SqlParameter("@danumber", model.DANo));
                }
                else {
                    parameterList.Add(new SqlParameter("@danumber", DBNull.Value));
                }

                if (model.ApprovalDateFrom != null) {
                    parameterList.Add(new SqlParameter("@approvaldatefrom", model.ApprovalDateFrom));
                }
                else {
                    parameterList.Add(new SqlParameter("@approvaldatefrom", DBNull.Value));
                }

                if (model.ApprovalDateTo != null) {
                    parameterList.Add(new SqlParameter("@approvaldateto", model.ApprovalDateTo));
                }
                else {
                    parameterList.Add(new SqlParameter("@approvaldateto", DBNull.Value));
                }

                if (model.PodDateFrom != null) {
                    parameterList.Add(new SqlParameter("@poddatefrom", model.PodDateFrom));
                }
                else {
                    parameterList.Add(new SqlParameter("@poddatefrom", DBNull.Value));
                }

                if (model.PodDateTo != null) {
                    parameterList.Add(new SqlParameter("@poddateto", model.PodDateTo));
                }
                else {
                    parameterList.Add(new SqlParameter("@poddateto", DBNull.Value));
                }

                parameterList.Add(new SqlParameter("@username", model.Username));
                parameterList.Add(new SqlParameter("@userid", model.UserId));
                

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetDataApprovalCKB>(
                               @"exec [dbo].[sp_GetDataCKBInvoiceApproval] 
                               @destination,
                               @servicetype,
                               @danumber,
                               @status,
                               @approvaldatefrom,
                               @approvaldateto,
                               @poddatefrom,
                               @poddateto,
                               @username,
                               @userid",
                               parameters
                           ).ToList();

                var prAprData = new List<GetDataApprovalCKB>();

                if(data != null && data.Count() > 0) {
                    //if (data.FirstOrDefault().RoleId == 57) {

                    //    if (data.FirstOrDefault().StepApproval == "0") {
                    //        return data;
                    //    }
                    //    else {
                    //        return data.Where(x => x.StatusApproval == "Waiting Approval").ToList();
                    //    }
                    //}
                    //else {

                    //foreach (var item in data) {
                    //    var stepApr = (Convert.ToInt32(item.StepApproval) - 1).ToString();
                    //    var prevApr = dbx.CKBInvoiceApproval.Where(x => x.ShipmentNumber == item.ShipmentNumber && x.StepApproval == stepApr && x.CKBInvoiceId == item.CKBInvoiceId).FirstOrDefault();

                    //    if (prevApr != null) {
                    //        if (prevApr.StatusApproval == "Approved") {
                    //            prAprData.Add(item);
                    //        }
                    //    }
                    //}

                    //    if(prAprData.FirstOrDefault().StepApproval == "0") {
                    //        return prAprData;
                    //    }
                    //    else {
                    //        return prAprData.Where(x => x.StatusApproval == "Waiting Approval").ToList();
                    //    }

                    //}

                    foreach (var item in data) {

                        if(item.StepApproval == "0") {
                            prAprData.Add(item);
                        }
                        else {

                            if(item.StatusApproval != "Approved") {
                                var stepApr = (Convert.ToInt32(item.StepApproval) - 1).ToString();
                                var prevApr = dbx.CKBInvoiceApproval.Where(x => x.ShipmentNumber == item.ShipmentNumber && x.StepApproval == stepApr && x.CKBInvoiceId == item.CKBInvoiceId).FirstOrDefault();

                                if (prevApr != null) {
                                    if (prevApr.StatusApproval == "Approved") {
                                        prAprData.Add(item);
                                    }
                                }
                            }
                            
                        }
                    }

                    return prAprData;
                }
                else {
                    return data;
                }
            }
        }

        public static List<GetDataInvCKBToSAP> GetDataInvoiceCKBToSAP(InvoiceToSAPParam param) {
            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                if (param.ShipNo != null) {
                    parameterList.Add(new SqlParameter("@shipmentNumber", param.ShipNo));
                }
                else {
                    parameterList.Add(new SqlParameter("@shipmentNumber", DBNull.Value));
                }

                if (param.Status != null) {
                    bool result = param.Status == "1";

                    parameterList.Add(new SqlParameter("@status", result));
                }
                else {
                    parameterList.Add(new SqlParameter("@status", DBNull.Value));
                }


                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetDataInvCKBToSAP>(
                               @"exec [dbo].[sp_GetDataCKBInvoiceToSAP] 
                               @shipmentNumber,
                               @status",
                               parameters
                           ).ToList();

                return data;
            }
        }

        public static bool InvoiceCKBApproval(GetDataApprovalCKB[] model, string notes, string type) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            using (var dbx = new Data.POSTContext()) {
                try {

                    var result = model
                            .GroupBy(p => p.ShipmentNumber)
                            .Select(g => g.First())
                            .ToArray();

                    //foreach (var item in model) {
                    foreach (var item in result) {

                            var appr = dbx.CKBInvoiceApproval.Where(x => x.Id == item.IdApproval).FirstOrDefault();

                        if (appr != null) {
                            var req = dbx.CKBInvoiceApproval.Where(x => x.ShipmentNumber == appr.ShipmentNumber && x.CKBInvoiceId == appr.CKBInvoiceId && x.StepApproval == "0").FirstOrDefault();

                            if (type == "Approved") {
                                var stepApr = (Convert.ToInt32(item.StepApproval) + 1).ToString();
                                var nextAppr = dbx.CKBInvoiceApproval.Where(x => x.CKBInvoiceId == item.CKBInvoiceId && x.ShipmentNumber == item.ShipmentNumber && x.StepApproval == stepApr).FirstOrDefault();

                                if(nextAppr != null) {
                                    appr.ApprovalDate = DateTime.Now;
                                    appr.StatusApproval = type;

                                    var civ = dbx.CKBInvoiceVerification.Where(x => x.Id == item.CivId).FirstOrDefault();
                                    civ.Status = "Waiting Approval";
                                    civ.SentFTP = false;

                                    dbx.SaveChanges();

                                    SendEmailCKB(nextAppr.Employee_id, appr.ExecutionID, appr.ShipmentNumber, nextAppr.Email, req.Email, "APPROVAL_INV_CKB_L0");
                                }
                                else {
                                    appr.ApprovalDate = DateTime.Now;
                                    appr.StatusApproval = "Fully Approved";

                                    var civ = dbx.CKBInvoiceVerification.Where(x => x.Id == item.CivId).FirstOrDefault();
                                    civ.Status = "Fully Approved";
                                    civ.DAStatus = "Y";
                                    civ.SentFTP = false;


                                    dbx.SaveChanges();

                                    //db.DbContext.Database.CommandTimeout = 600;
                                    //List<SqlParameter> parameterList = new List<SqlParameter>();

                                    //// Tambahkan parameter untuk stored procedure sp_start_job
                                    //parameterList.Add(new SqlParameter("@job_name", "POST_APPS-ShipmentProcessed"));

                                    //SqlParameter[] parameters = parameterList.ToArray();

                                    //// Jalankan stored procedure untuk memulai job
                                    //db.DbContext.Database.ExecuteSqlCommand(
                                    //    @"EXEC msdb.dbo.sp_start_job @job_name",
                                    //    parameters
                                    //);

                                    //Console.WriteLine("Job berhasil dijalankan.");

                                    SendEmailCKB(appr.Employee_id, appr.ExecutionID, appr.ShipmentNumber, appr.Email, req.Email, "FULLYAPPROVE_INV_CKB");
                                }
                            }
                            else {                                
                               
                                appr.ApprovalDate = DateTime.Now;
                                appr.StatusApproval = type;
                                appr.Notes = notes;

                                var civ = dbx.CKBInvoiceVerification.Where(x => x.Id == item.CivId).FirstOrDefault();
                                civ.Status = type;
                                civ.DAStatus = "R";
                                civ.Reason = "R";
                                civ.ReasonDescription = notes;
                                civ.SentFTP = false;

                                dbx.SaveChanges();
                                var stepApr = (Convert.ToInt32(item.StepApproval)).ToString();
                                var nextAppr = dbx.CKBInvoiceApproval.Where(x => x.CKBInvoiceId == item.CKBInvoiceId && x.ShipmentNumber == item.ShipmentNumber && x.StepApproval == stepApr).FirstOrDefault();

                                SendEmailCKB(nextAppr.Employee_id, appr.ExecutionID, appr.ShipmentNumber, nextAppr.Email, req.Email, "REJECT_INV_CKB_L0");

                                //db.DbContext.Database.CommandTimeout = 600;
                                //List<SqlParameter> parameterList = new List<SqlParameter>();

                                //// Tambahkan parameter untuk stored procedure sp_start_job
                                //parameterList.Add(new SqlParameter("@job_name", "POST_APPS-ShipmentProcessed"));

                                //SqlParameter[] parameters = parameterList.ToArray();

                                //// Jalankan stored procedure untuk memulai job
                                //db.DbContext.Database.ExecuteSqlCommand(
                                //    @"EXEC msdb.dbo.sp_start_job @job_name",
                                //    parameters
                                //);

                                //Console.WriteLine("Job berhasil dijalankan.");
                                //jalankan sp generate ftp rejected
                            }
                        }    
                    }

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                }
            }
        }

        private static void SendEmailCKB(string empId, string executionId, string shipNo, string emailTo, string emailReq, string type) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                try {
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();

                    parameterList.Add(new SqlParameter("@EmpID", empId));
                    parameterList.Add(new SqlParameter("@ExecutionId", executionId));
                    parameterList.Add(new SqlParameter("@ShipNo", shipNo));
                    parameterList.Add(new SqlParameter("@EmailTo", emailTo));
                    parameterList.Add(new SqlParameter("@EmailReq", emailReq));
                    parameterList.Add(new SqlParameter("@Type", type));

                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<int>(
                               @"exec [dbo].[sp_SendEmailNotifyInvoiceCKB] 
                               @EmpID, @ExecutionId, @ShipNo, @EmailTo, @EmailReq, @Type",
                               parameters
                           ).FirstOrDefault();

                }
                catch {
                    Console.WriteLine("Error!");
                }
            }
        }

        public static bool ProcessToSAP() {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                try {
                    db.DbContext.Database.CommandTimeout = 600;

                    var data = db.DbContext.Database.SqlQuery<int>(
                              @"exec [dbo].[sp_ProcessToSAPCKB]"
                          ).FirstOrDefault();

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                }
            }
        }

        public static InvoiceCKBDetailDTO GetInvoiceCKBDetail(long id) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                parameterList.Add(new SqlParameter("@id", id));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<InvoiceCKBDetailDTO>(
                               @"exec [dbo].[sp_GetDetailInvoiceCKB] 
                               @id",
                               parameters
                           ).FirstOrDefault();

                return data;
            }
        }

        public static bool SaveDetailInvoice(long id, string costCenter, string glAccount) {
            using (var dbx = new Data.POSTContext()) {
                try {

                    var invVerif = dbx.CKBInvoiceVerification.Where(x => x.Id == id).FirstOrDefault();

                    invVerif.CostCenter = costCenter;
                    invVerif.GLAccount = glAccount;

                    dbx.SaveChanges();

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                }
            }
        }

        public static List<LogApproval> GetLogApproval(LogApprovalParam model) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", model.Id));
                parameterList.Add(new SqlParameter("@shipNo", model.ShipNo));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<LogApproval>(
                               @"exec [dbo].[sp_GetLogApprovalShipmentCKB] @id, @shipNo",
                               parameters
                           ).ToList();  

                return data;
            }
        }

        public static List<ResultSummaryDeliverToCkb> GetDataHistoryShipmentByPoNum(string poNum, string flag) {
            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                var list = new Dictionary<long, ResultSummaryDeliverToCkb>();

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@poNum", poNum));
                parameterList.Add(new SqlParameter("@flag", flag));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<GetHistoryShipmentByPONum>(
                               @"exec [dbo].[sp_GetHistoryShipmentCkbByPoNum] @poNum, @flag",
                               parameters
                           ).ToList();

                foreach (var item in data) {
                    if (!list.ContainsKey(item.Id)) {
                        var shipment = dbx.ShipmentCKB.Where(x => x.Id == item.Id).FirstOrDefault();

                        List<SqlParameter> parameterListIn = new List<SqlParameter>();
                        parameterListIn.Add(new SqlParameter("@ShipNo", shipment.ShipmentNumber));

                        SqlParameter[] parametersIn = parameterListIn.ToArray();

                        var dataIn = db.DbContext.Database.SqlQuery<string>(
                                       @"exec [dbo].[sp_GetStatusShipmentCkb] @ShipNo",
                                       parametersIn
                                   ).ToList();

                        string status = "-";

                        if (dataIn.Count() > 0 && dataIn.FirstOrDefault() != null) {
                            status = dataIn.FirstOrDefault();
                        }

                        var newModel = new ResultSummaryDeliverToCkb {
                            Id = item.Id,
                            DeliveryPoint = item.DeliveryPoint,
                            ServiceType = item.ServiceType,
                            EndDestination = item.EndDestination,
                            ETA = null,
                            EstimatedTimeArrived = item.ETA + " day(s)",
                            Rate = null,
                            Cost = item.Cost,
                            TotalQty = item.TotalQty.ToString(),
                            AddressCode = item.AddCode,
                            Status = item.Status,
                            ShipmentNo = shipment.ShipmentNumber,
                            StatusShipment = status
                        };

                        var tabel = new TableSummaryDeliverToCkb {
                            Items = item.ItemText,
                            Qty = item.Qty.ToString(),
                            GrossWeight = Convert.ToInt32(item.GrossWeight),
                            UomWeight = item.UOMWeight,
                            Dimension = item.Dimension.ToString(),
                            UomDimension = item.UOMDimension,
                            ItemID = item.ItemID
                        };

                        newModel.TableSummary.Add(tabel);

                        list.Add(item.Id, newModel);
                    }
                    else {
                        var obj = list[item.Id];

                        var tabel = new TableSummaryDeliverToCkb {
                            Items = item.ItemText,
                            Qty = item.Qty.ToString(),
                            GrossWeight = Convert.ToInt32(item.GrossWeight),
                            UomWeight = item.UOMWeight,
                            Dimension = item.Dimension.ToString(),
                            UomDimension = item.UOMDimension,
                            ItemID = item.ItemID
                        };

                        obj.TableSummary.Add(tabel);
                    }
                }

                return list.Select(x => x.Value).ToList();
            }
        }

        private static List<ResultSummaryDeliverToCkb> GetDataHistoryShipment(List<SummaryDeliverToCkbParam> model) {
            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                var list = new Dictionary<long, ResultSummaryDeliverToCkb>();

                foreach (var item in model) {
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poItem", item.ItemID));

                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<GetHistoryShipment>(
                                   @"exec [dbo].[sp_GetHistorySShipmentCkb] @poItem",
                                   parameters
                               ).ToList();

                    var shipmentId = data.FirstOrDefault().Id;

                    var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipmentId).FirstOrDefault();

                    if (!list.ContainsKey(data.FirstOrDefault().Id)) {
                        var shipmentRate = new ShipmentRateCkb {
                            DeliveryPoint = data.FirstOrDefault().AddCode,
                            ServiceType = data.FirstOrDefault().ServiceTypeId,
                            Weight = data.FirstOrDefault().TotalWeight,
                            Destination = data.FirstOrDefault().EndDestinationId
                        };

                        var eta = GetCalculateShipmentRate(shipmentRate);

                        var newModel = new ResultSummaryDeliverToCkb {
                            DeliveryPoint = data.FirstOrDefault().Name,
                            ServiceType = data.FirstOrDefault().ServiceType,
                            EndDestination = data.FirstOrDefault().EndDestination,
                            ETA = eta.FirstOrDefault().LeadTime,
                            EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                            Rate = eta.FirstOrDefault().Rate,
                            Cost = eta.FirstOrDefault().EstimateCost,
                            TotalQty = data.FirstOrDefault().TotalQty.ToString(),
                            AddressCode = "",
                            Status = data.FirstOrDefault().Status,
                            ShipmentNo = shipment.ShipmentNumber
                        };

                        var tabel = new TableSummaryDeliverToCkb {
                            Items = data.FirstOrDefault().ItemText,
                            Qty = data.FirstOrDefault().Qty.ToString(),
                            GrossWeight = Convert.ToInt32(data.FirstOrDefault().GrossWeight),
                            UomWeight = data.FirstOrDefault().UOMWeight,
                            Dimension = data.FirstOrDefault().Dimension.ToString(),
                            UomDimension = data.FirstOrDefault().UOMDimension
                        };

                        newModel.TableSummary.Add(tabel);

                        list.Add(data.FirstOrDefault().Id, newModel);
                    }
                    else {
                        var obj = list[data.FirstOrDefault().Id];

                        var tabel = new TableSummaryDeliverToCkb {
                            Items = data.FirstOrDefault().ItemText,
                            Qty = data.FirstOrDefault().Qty.ToString(),
                            GrossWeight = Convert.ToInt32(data.FirstOrDefault().GrossWeight),
                            UomWeight = data.FirstOrDefault().UOMWeight,
                            Dimension = data.FirstOrDefault().Dimension.ToString(),
                            UomDimension = data.FirstOrDefault().UOMDimension
                        };

                        obj.TableSummary.Add(tabel);
                    } 
                }

                return list.Select(x => x.Value).ToList();
            }
        }

        public static List<ResultSummaryDeliverToCkb> GetDataSumaryDeliverToCkb(SummaryDeliverToCkbParam[] model, string deliveryPoint, string serviceType, string deliveryPointId, string serviceTypeId) {
            using (var dbx = new Data.POSTContext()) {
                var list = new Dictionary<string, ResultSummaryDeliverToCkb>();

                var history = GetDataHistoryShipment(model.Where(x => x.StatusShipment == "Submitted").ToList());
                var listServiceType = Service.POST.Global.GetSelectServiceTypeCkb("",null);

                if (model.Count() > 0) {

                    foreach (var item in model.Where(x => x.StatusShipment == "Waiting")) {

                        if (!list.ContainsKey(item.EndDestinationId + item.PRCreator)) {
                            //var forTotQty = model.Where(x => x.EndDestinationId == item.EndDestinationId).Sum(param => {
                            //    int qty;

                            //    return int.TryParse(param.Qty, out qty) ? qty : 0;
                            //});

                            var totQty = 0;
                            var forTotQty = model.Where(x => x.EndDestinationId == item.EndDestinationId && x.StatusShipment == "Waiting" && x.PRCreator == item.PRCreator).ToList();

                            if (forTotQty.Count() > 0) {
                                foreach (var val in forTotQty) {
                                    double doubleValue = double.Parse(val.Qty, CultureInfo.InvariantCulture);
                                    int intValue = (int)doubleValue;

                                    totQty += intValue;
                                }
                            }


                            var totWeight = model.Where(x => x.EndDestinationId == item.EndDestinationId && x.PRCreator == item.PRCreator).Sum(param => {
                                int weight;

                                return int.TryParse(param.GrossWeight, out weight) ? weight : 0;
                            });

                            var addCode = dbx.AddressCode.Where(x => x.AddressNumber == deliveryPointId).FirstOrDefault();

                            var shipmentRate = new ShipmentRateCkb {
                                DeliveryPoint = addCode.AddCode,
                                ServiceType = serviceTypeId,
                                Weight = totWeight,
                                Destination = item.EndDestinationId
                            };

                            var eta = GetCalculateShipmentRate(shipmentRate);

                            var newModel = new ResultSummaryDeliverToCkb {
                                DeliveryPoint = addCode.Name,
                                ServiceType = listServiceType.Where(x => x.id == serviceTypeId).FirstOrDefault().text,
                                EndDestination = item.EndDestination,
                                ETA = eta.FirstOrDefault().LeadTime,
                                EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                Rate = eta.FirstOrDefault().Rate,
                                Cost = eta.FirstOrDefault().EstimateCost,
                                TotalQty = totQty.ToString(),
                                AddressCode = "",
                                Status = "-"
                            };

                            var tabel = new TableSummaryDeliverToCkb {
                                Items = item.ItemText,
                                Qty = item.Qty,
                                GrossWeight = Convert.ToInt32(item.GrossWeight),
                                UomWeight = item.UomWeight,
                                Dimension = (Convert.ToInt32(item.Panjang) * Convert.ToInt32(item.Lebar) * Convert.ToInt32(item.Tinggi)).ToString(),
                                UomDimension = item.UomDimension
                            };

                            newModel.TableSummary.Add(tabel);

                            list.Add(item.EndDestinationId + item.PRCreator, newModel);

                        }
                        else {
                            var obj = list[item.EndDestinationId + item.PRCreator];

                            var tabel = new TableSummaryDeliverToCkb {
                                Items = item.ItemText,
                                Qty = item.Qty,
                                GrossWeight = Convert.ToInt32(item.GrossWeight),
                                UomWeight = item.UomWeight,
                                Dimension = (Convert.ToInt32(item.Panjang) * Convert.ToInt32(item.Lebar) * Convert.ToInt32(item.Tinggi)).ToString(),
                                UomDimension = item.UomDimension
                            };

                            obj.TableSummary.Add(tabel);
                        }

                    }

                }

                var summary = list.Select(x => x.Value).ToList();

                foreach (var item in history) {
                    summary.Add(item);
                }

                return summary;
            }
        }

        public static List<Select2Result> GetSelectAddItemsDeliverToCkb(string search, string poNum) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                parameterList.Add(new SqlParameter("@poNum", poNum ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectAddItemsDeliverToCkb]@search, @poNum", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectOriginDeliverToCkb(string search) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectOriginDeliverToCkb]@search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectShipmentNumberCkb(string search) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[GetSelectShipmentNumberCKB]@search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectDAnoCkb(string search, string user) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectDANumberCKB]@search,@user", parameters).ToList();
                return data;
            }
        }

        public static bool SaveShipmentCkb(SummaryDeliverToCkbParam[] model, string deliveryPointId, string serviceTypeId, string poNum) {

            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                try {
                    var list = new Dictionary<string, ResultSummaryDeliverToCkb>();

                    if (model.Count() > 0) {

                        foreach (var item in model.Where(x => x.StatusShipment == "Waiting")) {

                            if (!list.ContainsKey(item.EndDestinationId + "-" + item.PRCreator)) {
                                //var totQty = model.Where(x => x.EndDestinationId == item.EndDestinationId).Sum(param => {
                                //    int qty;

                                //    return int.TryParse(param.Qty, out qty) ? qty : 0;
                                //});

                                var totQty = 0;
                                var forTotQty = model.Where(x => x.EndDestinationId == item.EndDestinationId && x.PRCreator == item.PRCreator && x.StatusShipment == "Waiting").ToList();

                                if (forTotQty.Count() > 0) {
                                    foreach (var val in forTotQty) {
                                        double doubleValue = double.Parse(val.Qty, CultureInfo.InvariantCulture);
                                        int intValue = (int)doubleValue;

                                        totQty += intValue;
                                    }
                                }

                                var totWeight = model.Where(x => x.EndDestinationId == item.EndDestinationId && x.PRCreator == item.PRCreator).Sum(param => {
                                    int weight;

                                    return int.TryParse(param.GrossWeight, out weight) ? weight : 0;
                                });

                                var addCode = dbx.AddressCode.Where(x => x.AddressNumber == deliveryPointId).FirstOrDefault();

                                var shipmentRate = new ShipmentRateCkb {
                                    DeliveryPoint = addCode.AddCode,
                                    ServiceType = serviceTypeId,
                                    Weight = totWeight,
                                    Destination = item.EndDestinationId
                                };

                                var eta = GetCalculateShipmentRate(shipmentRate);

                                var newModel = new ResultSummaryDeliverToCkb {
                                    DeliveryPoint = "",
                                    ServiceType = "",
                                    EndDestination = item.EndDestination,
                                    EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                    ETA = eta.FirstOrDefault().LeadTime,
                                    Rate = eta.FirstOrDefault().Rate,
                                    Cost = eta.FirstOrDefault().EstimateCost,
                                    RateValidFrom = eta.FirstOrDefault().RateValidFrom,
                                    RateValidTo = eta.FirstOrDefault().RateValidTo,
                                    TotalQty = totQty.ToString(),
                                    AddressCode = addCode.AddCode,
                                    PRCreator = item.PRCreator
                                };

                                var tabel = new TableSummaryDeliverToCkb {
                                    Qty = item.Qty,
                                    GrossWeight = Convert.ToInt32(item.GrossWeight),
                                    UomWeight = item.UomWeight,
                                    UomDimension = item.UomDimension,
                                    PRNumber = item.PR_Number,
                                    ItemID = item.ItemID,
                                    Length = item.Panjang,
                                    Height = item.Tinggi,
                                    Width = item.Lebar
                                };

                                newModel.TableSummary.Add(tabel);

                                list.Add(item.EndDestinationId + "-" + item.PRCreator, newModel);

                            }
                            else {
                                var obj = list[item.EndDestinationId + "-" + item.PRCreator];

                                var tabel = new TableSummaryDeliverToCkb {
                                    Items = item.ItemText,
                                    Qty = item.Qty,
                                    GrossWeight = Convert.ToInt32(item.GrossWeight),
                                    UomWeight = item.UomWeight,
                                    Dimension = (Convert.ToInt32(item.Panjang) * Convert.ToInt32(item.Lebar) * Convert.ToInt32(item.Tinggi)).ToString(),
                                    UomDimension = item.UomDimension,
                                    PRNumber = item.PR_Number,
                                    ItemID = item.ItemID,
                                    Length = item.Panjang,
                                    Height = item.Tinggi,
                                    Width = item.Lebar
                                };

                                obj.TableSummary.Add(tabel);
                            }

                        }
                    }

                    foreach (KeyValuePair<string, ResultSummaryDeliverToCkb> entry in list) {
                        var splitKey = entry.Key.Split('-');
                        var endDes = splitKey[0];
                        var prCre = splitKey[1];

                        var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == poNum 
                                                                      && x.AddressNumber == deliveryPointId 
                                                                      && x.EndDestination == endDes 
                                                                      && x.ServiceType == serviceTypeId 
                                                                      && x.SentFTP == false 
                                                                      && x.Status != "Void"
                                                                      && x.Status != "Generated"
                                                                      && x.UserID == prCre
                                           ).FirstOrDefault();

                        if (shipmentSame != null) {
                            foreach (var item in entry.Value.TableSummary) {

                                var newShipDtl = new Data.Domain.POST.ShipmentCKBDetail {
                                    ShipmentCKBID = shipmentSame.Id,
                                    PRNumber = item.PRNumber,
                                    ItemID = item.ItemID,
                                    Qty = Convert.ToDecimal(item.Qty),
                                    GrossWeight = item.GrossWeight,
                                    UOMWeight = item.UomWeight,
                                    Length = item.Length,
                                    Width = item.Width,
                                    Height = item.Height,
                                    UOMDimension = item.UomDimension,
                                    CreatedBy = "System",
                                    CreatedDate = DateTime.Now,
                                    UpdatedBy = "System",
                                    UpdatedDate = DateTime.Now,
                                    IsDeleted = false,
                                    DeletedDate = DateTime.Now,
                                };

                                dbx.ShipmentCKBDetail.Add(newShipDtl);

                                dbx.SaveChanges();
                            }

                            var shipDtl = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();

                            var shipmentRate = new ShipmentRateCkb {
                                DeliveryPoint = shipmentSame.AddCode,
                                ServiceType = serviceTypeId,
                                Weight = shipDtl.Sum(x => x.GrossWeight),
                                Destination = shipmentSame.EndDestination
                            };

                            var eta = GetCalculateShipmentRate(shipmentRate);

                            shipmentSame.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                            shipmentSame.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                            shipmentSame.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);

                            dbx.SaveChanges();

                            db.DbContext.Database.CommandTimeout = 600;
                            List<SqlParameter> parameterList = new List<SqlParameter>();
                            parameterList.Add(new SqlParameter("@ShipmentId", shipmentSame.Id));
                            parameterList.Add(new SqlParameter("@PoNum", poNum));
                            parameterList.Add(new SqlParameter("@ShipmentNum",shipmentSame.ShipmentNumber));

                            SqlParameter[] parameters = parameterList.ToArray();

                            var data = db.DbContext.Database.SqlQuery<int>(
                                           @"exec [dbo].[sp_SendEmailDeliveryCostCKB] 
                                                       @ShipmentId,
                                                       @PoNum,
                                                       @ShipmentNum",
                                       parameters
                                       ).ToList();
                        }
                        else {
                            db.DbContext.Database.CommandTimeout = 600;
                            List<SqlParameter> parameterList = new List<SqlParameter>();
                            parameterList.Add(new SqlParameter("@PoNum", poNum));
                            parameterList.Add(new SqlParameter("@Origin", deliveryPointId));
                            parameterList.Add(new SqlParameter("@AddCode", entry.Value.AddressCode));
                            parameterList.Add(new SqlParameter("@ServiceType", serviceTypeId));
                            parameterList.Add(new SqlParameter("@EndDestination", endDes));
                            if (entry.Value.Cost == null) {
                                parameterList.Add(new SqlParameter("@Cost", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@Cost", entry.Value.Cost));
                            }
                            if (entry.Value.ETA == null) {
                                parameterList.Add(new SqlParameter("@ETA", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@ETA", entry.Value.ETA));
                            }
                            if (entry.Value.Rate == null) {
                                parameterList.Add(new SqlParameter("@Rate", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@Rate", entry.Value.Rate));
                            }
                            if (entry.Value.RateValidFrom == null) {
                                parameterList.Add(new SqlParameter("@RateValidFrom", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@RateValidFrom", entry.Value.RateValidFrom));
                            }
                            if (entry.Value.RateValidTo == null) {
                                parameterList.Add(new SqlParameter("@RateValidTo", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@RateValidTo", entry.Value.RateValidTo));
                            }
                            if (entry.Value.PRCreator == null) {
                                parameterList.Add(new SqlParameter("@UserId", DBNull.Value));
                            }
                            else {
                                parameterList.Add(new SqlParameter("@UserId", entry.Value.PRCreator));
                            }


                            SqlParameter[] parameters = parameterList.ToArray();

                            var data = db.DbContext.Database.SqlQuery<int>(
                                           @"exec [dbo].[sp_CreateShipmentCKB] 
                                                       @PoNum,
                                                       @Origin,
                                                       @AddCode,
                                                       @ServiceType,
                                                       @EndDestination,
                                                       @Cost,
                                                       @ETA,
                                                       @Rate,
                                                       @RateValidFrom,
                                                       @RateValidTo,
                                                       @UserId",
                                       parameters
                                       ).ToList();

                            foreach (var item in entry.Value.TableSummary) {

                                var shipmentCKBID = (long)data[0];

                                var newShipDtl = new Data.Domain.POST.ShipmentCKBDetail {
                                    ShipmentCKBID = shipmentCKBID,
                                    PRNumber = item.PRNumber,
                                    ItemID = item.ItemID,
                                    Qty = Convert.ToDecimal(item.Qty),
                                    GrossWeight = item.GrossWeight,
                                    UOMWeight = item.UomWeight,
                                    Length = item.Length,
                                    Width = item.Width,
                                    Height = item.Height,
                                    UOMDimension = item.UomDimension,
                                    CreatedBy = "System",
                                    CreatedDate = DateTime.Now,
                                    UpdatedBy = "System",
                                    UpdatedDate = DateTime.Now,
                                    IsDeleted = false,
                                    DeletedDate = DateTime.Now,
                                };

                                dbx.ShipmentCKBDetail.Add(newShipDtl);


                                dbx.SaveChanges();
                            }

                            var id = (long)data[0];

                            var shipment = dbx.ShipmentCKB.Where(x => x.Id == id).FirstOrDefault();

                            db.DbContext.Database.CommandTimeout = 600;
                            List<SqlParameter> parameterList1 = new List<SqlParameter>();
                            parameterList1.Add(new SqlParameter("@ShipmentId", id));
                            parameterList1.Add(new SqlParameter("@PoNum", poNum));
                            parameterList1.Add(new SqlParameter("@ShipmentNum", shipment.ShipmentNumber));

                            SqlParameter[] parameters1 = parameterList1.ToArray();

                            var data1 = db.DbContext.Database.SqlQuery<int>(
                                           @"exec [dbo].[sp_SendEmailDeliveryCostCKB] 
                                                       @ShipmentId,
                                                       @PoNum,
                                                       @ShipmentNum",
                                       parameters1
                                       ).ToList();
                        }
                    }

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                }
            }
        }

        public static List<ResultSummaryDeliverToCkb> GetCalculateReRoute(DropdownReRoute[] newDest, DropdownReRoute[] newSerty) {
            using (var dbx = new Data.POSTContext()) {
                var listServiceType = Service.POST.Global.GetSelectServiceTypeCkb("", null);
                var list = new Dictionary<string, ResultSummaryDeliverToCkb>();
                var shipList = new Dictionary<long, List<long>>();
                var addCode = dbx.AddressCode;
                var destCode = dbx.DestinationCode;

                if (newDest != null && newDest.Count() > 0) {

                    foreach (var item in newDest) {
                        string[] parts = item.Id.Split('-');
                        var shipmentId = parts[0];
                        var shipmentDetailId = parts[1];

                        if (!shipList.ContainsKey(Convert.ToInt64(shipmentId))) {
                            var listIdDtl = new List<long>();
                            listIdDtl.Add(Convert.ToInt64(shipmentDetailId));
                            shipList.Add(Convert.ToInt64(shipmentId), listIdDtl);
                        }
                        else {
                            var obj = shipList[Convert.ToInt64(shipmentId)];

                            obj.Add(Convert.ToInt64(shipmentDetailId));
                        }

                        DropdownReRoute newService = null;

                        if(newSerty != null) {
                            newService = newSerty.Where(x => x.Id == item.Id).FirstOrDefault();
                        }

                        if (newService != null) {
                            long shipId = long.Parse(shipmentId);
                            long shipDtlId = long.Parse(shipmentDetailId);

                            var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                            var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();


                            if (!list.ContainsKey(item.Value + newService.Value + shipment.AddressNumber + shipment.UserID)) {
                                var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                        && x.EndDestination == item.Value 
                                                                        && x.ServiceType == newService.Value 
                                                                        && x.AddressNumber == shipment.AddressNumber 
                                                                        && x.Status != "Void"
                                                                        && x.UserID == shipment.UserID
                                                                        && x.SentFTP == false).FirstOrDefault();

                                if (shipmentSame != null) {
                                   if(shipmentSame.Id == shipment.Id) {
                                        var shipmentDetailAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id).ToList();

                                        var dest = destCode.Where(x => x.Code == shipment.EndDestination).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipment.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = Convert.ToInt32(shipment.ETA),
                                            EstimatedTimeArrived = shipment.ETA + " day(s)",
                                            Rate = Convert.ToInt32(shipment.Rate),
                                            Cost = shipment.Cost,
                                            TotalQty = shipmentDetailAll.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipment.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDetailAll) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipment.EndDestination + shipment.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                    }
                                    else {
                                        var shipmentDtlSame = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();
                                        shipmentDtlSame.Add(shipmentDetail);

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipmentSame.AddCode.ToString(),
                                            ServiceType = shipmentSame.ServiceType,
                                            Weight = shipmentDtlSame.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                            Destination = shipmentSame.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        var dest = destCode.Where(x => x.Code == item.Value).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipmentSame.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipmentSame.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = eta.FirstOrDefault().LeadTime,
                                            EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                            Rate = eta.FirstOrDefault().Rate,
                                            Cost = eta.FirstOrDefault().EstimateCost,
                                            TotalQty = shipmentDtlSame.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipmentSame.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDtlSame) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipmentSame.EndDestination + shipmentSame.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                    }   
                                }
                                else {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = shipment.AddCode.ToString(),
                                        ServiceType = newService.Value,
                                        Weight = shipmentDetail.GrossWeight,
                                        Destination = item.Value
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);

                                    var dest = destCode.Where(x => x.Code == item.Value).FirstOrDefault();

                                    var newModel = new ResultSummaryDeliverToCkb {
                                        DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                        ServiceType = listServiceType.Where(x => x.id == newService.Value).FirstOrDefault().text,
                                        EndDestination = dest.Name2 + " - " + dest.Street1,
                                        ETA = eta.FirstOrDefault().LeadTime,
                                        EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                        Rate = eta.FirstOrDefault().Rate,
                                        Cost = eta.FirstOrDefault().EstimateCost,
                                        TotalQty = shipmentDetail.Qty.ToString(),
                                        AddressCode = shipment.AddCode.ToString(),
                                        Status = "Submitted"
                                    };

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && x.Id == shipmentDetail.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = shipDtlId,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };
                                    newModel.TableSummary.Add(tabel);

                                    list.Add(item.Value + newService.Value + shipment.AddressNumber + shipment.UserID, newModel);
                                }
                            }
                            else {
                                var obj = list[item.Value + newService.Value + shipment.AddressNumber + shipment.UserID];

                                bool isAny = obj.TableSummary.Any(x => x.Id == shipDtlId);

                                if (!isAny) {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = obj.AddressCode.ToString(),
                                        ServiceType = newService.Value,
                                        Weight = obj.TableSummary.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                        Destination = item.Value
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);

                                    obj.ETA = eta.FirstOrDefault().LeadTime;
                                    obj.EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)";
                                    obj.Rate = eta.FirstOrDefault().Rate;
                                    obj.Cost = eta.FirstOrDefault().EstimateCost;

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && x.Id == shipmentDetail.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = shipDtlId,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };

                                    obj.TableSummary.Add(tabel);
                                }
                            }
                        }
                        else {
                            long shipId = long.Parse(shipmentId);
                            long shipDtlId = long.Parse(shipmentDetailId);

                            var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                            var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();

                            if (!list.ContainsKey(item.Value + shipment.ServiceType + shipment.AddressNumber + shipment.UserID)) {
                                var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                            && x.EndDestination == item.Value 
                                                                            && x.AddressNumber == shipment.AddressNumber 
                                                                            && x.ServiceType == shipment.ServiceType 
                                                                            && x.Status != "Void"
                                                                            && x.UserID == shipment.UserID
                                                                            && x.SentFTP == false).FirstOrDefault();

                                if (shipmentSame != null) {

                                    if (shipmentSame.Id == shipment.Id) {
                                        var shipmentDetailAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id).ToList();

                                        var dest = destCode.Where(x => x.Code == shipment.EndDestination).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipment.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = Convert.ToInt32(shipment.ETA),
                                            EstimatedTimeArrived = shipment.ETA + " day(s)",
                                            Rate = Convert.ToInt32(shipment.Rate),
                                            Cost = shipment.Cost,
                                            TotalQty = shipmentDetailAll.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipment.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDetailAll) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipment.EndDestination + shipment.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                    }
                                    else {
                                        var shipmentDtlSame = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();
                                        shipmentDtlSame.Add(shipmentDetail);

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipmentSame.AddCode.ToString(),
                                            ServiceType = shipmentSame.ServiceType,
                                            Weight = shipmentDtlSame.Sum(x => x.GrossWeight),
                                            Destination = shipmentSame.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);
                                        var dest = destCode.Where(x => x.Code == item.Value).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipmentSame.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipmentSame.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = eta.FirstOrDefault().LeadTime,
                                            EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                            Rate = eta.FirstOrDefault().Rate,
                                            Cost = eta.FirstOrDefault().EstimateCost,
                                            TotalQty = shipmentDtlSame.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipmentSame.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDtlSame) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipmentSame.EndDestination + shipmentSame.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                    }
                                }
                                else {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = shipment.AddCode.ToString(),
                                        ServiceType = shipment.ServiceType,
                                        Weight = shipmentDetail.GrossWeight,
                                        Destination = item.Value
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);
                                    var dest = destCode.Where(x => x.Code == item.Value).FirstOrDefault();

                                    var newModel = new ResultSummaryDeliverToCkb {
                                        DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                        ServiceType = listServiceType.Where(x => x.id == shipment.ServiceType).FirstOrDefault().text,
                                        EndDestination = dest.Name2 + " - " + dest.Street1,
                                        ETA = eta.FirstOrDefault().LeadTime,
                                        EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                        Rate = eta.FirstOrDefault().Rate,
                                        Cost = eta.FirstOrDefault().EstimateCost,
                                        TotalQty = shipmentDetail.Qty.ToString(),
                                        AddressCode = shipment.AddCode.ToString(),
                                        Status = "Submitted"
                                    };

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && x.Id == shipmentDetail.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = shipDtlId,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };

                                    newModel.TableSummary.Add(tabel);

                                    list.Add(item.Value + shipment.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                }
                            }
                            else {
                                var obj = list[item.Value + shipment.ServiceType + shipment.AddressNumber + shipment.UserID];

                                bool isAny = obj.TableSummary.Any(x => x.Id == shipDtlId);

                                if (!isAny) {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = obj.AddressCode.ToString(),
                                        ServiceType = shipment.ServiceType,
                                        Weight = obj.TableSummary.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                        Destination = item.Value
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);

                                    obj.ETA = eta.FirstOrDefault().LeadTime;
                                    obj.EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)";
                                    obj.Rate = eta.FirstOrDefault().Rate;
                                    obj.Cost = eta.FirstOrDefault().EstimateCost;

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && x.Id == shipmentDetail.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };

                                    obj.TableSummary.Add(tabel);
                                }
                            }
                        }
                    }

                }

                if (newSerty != null && newSerty.Count() > 0) {

                    foreach (var item in newSerty) {
                        string[] parts = item.Id.Split('-');
                        var shipmentId = parts[0];
                        var shipmentDetailId = parts[1];

                        if (!shipList.ContainsKey(Convert.ToInt64(shipmentId))) {
                            var listIdDtl = new List<long>();
                            listIdDtl.Add(Convert.ToInt64(shipmentDetailId));
                            shipList.Add(Convert.ToInt64(shipmentId), listIdDtl);
                        }
                        else {
                            var obj = shipList[Convert.ToInt64(shipmentId)];

                            obj.Add(Convert.ToInt64(shipmentDetailId));
                        }

                        DropdownReRoute newDesti = null;

                        if (newDest != null) {
                            newDesti = newDest.Where(x => x.Id == item.Id).FirstOrDefault();
                        }

                        if (newDesti == null) {
                            long shipId = long.Parse(shipmentId);
                            long shipDtlId = long.Parse(shipmentDetailId);

                            var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                            var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();

                            if (!list.ContainsKey(shipment.EndDestination + item.Value + shipment.AddressNumber + shipment.UserID)) {
                                var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                                && x.AddressNumber == shipment.AddressNumber 
                                                                                && x.EndDestination == shipment.EndDestination 
                                                                                && x.ServiceType == item.Value
                                                                                && x.UserID == shipment.UserID
                                                                                && x.Status != "Void" 
                                                                                && x.SentFTP == false).FirstOrDefault();

                                if (shipmentSame != null) {

                                    if (shipmentSame.Id == shipment.Id) {
                                        var shipmentDetailAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id).ToList();

                                        var dest = destCode.Where(x => x.Code == shipment.EndDestination).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipment.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = Convert.ToInt32(shipment.ETA),
                                            EstimatedTimeArrived = shipment.ETA + " day(s)",
                                            Rate = Convert.ToInt32(shipment.Rate),
                                            Cost = shipment.Cost,
                                            TotalQty = shipmentDetailAll.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipment.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDetailAll) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipment.EndDestination + shipment.ServiceType + shipment.AddressNumber + shipment.UserID, newModel);
                                    }
                                    else {

                                        var shipmentDtlSame = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();
                                        shipmentDtlSame.Add(shipmentDetail);

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipmentSame.AddCode.ToString(),
                                            ServiceType = shipmentSame.ServiceType,
                                            Weight = shipmentDtlSame.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                            Destination = shipmentSame.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);
                                        var dest = destCode.Where(x => x.Code == shipmentSame.EndDestination).FirstOrDefault();

                                        var newModel = new ResultSummaryDeliverToCkb {
                                            DeliveryPoint = addCode.Where(x => x.AddressNumber == shipmentSame.AddressNumber).FirstOrDefault().Name,
                                            ServiceType = listServiceType.Where(x => x.id == shipmentSame.ServiceType).FirstOrDefault().text,
                                            EndDestination = dest.Name2 + " - " + dest.Street1,
                                            ETA = eta.FirstOrDefault().LeadTime,
                                            EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                            Rate = eta.FirstOrDefault().Rate,
                                            Cost = eta.FirstOrDefault().EstimateCost,
                                            TotalQty = shipmentDtlSame.Sum(q => q.Qty).ToString(),
                                            AddressCode = shipmentSame.AddCode.ToString(),
                                            Status = "Submitted"
                                        };

                                        foreach (var dtl in shipmentDtlSame) {
                                            var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                            var tabel = new TableSummaryDeliverToCkb {
                                                Id = dtl.Id,
                                                Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                                Qty = dtl.Qty.ToString(),
                                                GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                                UomWeight = dtl.UOMWeight,
                                                Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                                UomDimension = dtl.UOMDimension
                                            };
                                            newModel.TableSummary.Add(tabel);
                                        }

                                        list.Add(shipmentSame.EndDestination + item.Value + shipment.AddressNumber + shipment.UserID, newModel);
                                    }
                                }
                                else {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = shipment.AddCode.ToString(),
                                        ServiceType = item.Value,
                                        Weight = shipmentDetail.GrossWeight,
                                        Destination = shipment.EndDestination
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);
                                    var dest = destCode.Where(x => x.Code == shipment.EndDestination).FirstOrDefault();

                                    var newModel = new ResultSummaryDeliverToCkb {
                                        DeliveryPoint = addCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault().Name,
                                        ServiceType = listServiceType.Where(x => x.id == item.Value).FirstOrDefault().text,
                                        EndDestination = dest.Name2 + " - " + dest.Street1,
                                        ETA = eta.FirstOrDefault().LeadTime,
                                        EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                        Rate = eta.FirstOrDefault().Rate,
                                        Cost = eta.FirstOrDefault().EstimateCost,
                                        TotalQty = shipmentDetail.Qty.ToString(),
                                        AddressCode = shipment.AddCode.ToString(),
                                        Status = "Submitted"
                                    };

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && shipmentDetail.ItemID == x.Id).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = shipDtlId,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };

                                    newModel.TableSummary.Add(tabel);

                                    list.Add(shipment.EndDestination + item.Value + shipment.AddressNumber + shipment.UserID, newModel);
                                }
                            }
                            else {
                                var obj = list[shipment.EndDestination + item.Value + shipment.AddressNumber + shipment.UserID];

                                bool isAny = obj.TableSummary.Any(x => x.Id == shipDtlId);

                                if (!isAny) {
                                    var shipmentRate = new ShipmentRateCkb {
                                        DeliveryPoint = obj.AddressCode.ToString(),
                                        ServiceType = item.Value,
                                        Weight = obj.TableSummary.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                        Destination = shipment.EndDestination
                                    };

                                    var eta = GetCalculateShipmentRate(shipmentRate);

                                    obj.ETA = eta.FirstOrDefault().LeadTime;
                                    obj.EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)";
                                    obj.Rate = eta.FirstOrDefault().Rate;
                                    obj.Cost = eta.FirstOrDefault().EstimateCost;

                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == shipmentDetail.PRNumber && x.Id == shipmentDetail.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = shipDtlId,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = shipmentDetail.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(shipmentDetail.GrossWeight),
                                        UomWeight = shipmentDetail.UOMWeight,
                                        Dimension = (Convert.ToInt32(shipmentDetail.Length) * Convert.ToInt32(shipmentDetail.Width) * Convert.ToInt32(shipmentDetail.Height)).ToString(),
                                        UomDimension = shipmentDetail.UOMDimension
                                    };

                                    obj.TableSummary.Add(tabel);
                                }
                            }
                        }
                    }
                }

                if (shipList != null && shipList.Count() > 0) {

                    foreach (var item in shipList) {
                        var shipHead = dbx.ShipmentCKB.Where(x => x.Id == item.Key && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                        var shipDet = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipHead.Id);

                        if (shipDet != null) {
                            var filteredShipDet = shipDet.Where(x => !item.Value.Contains(x.Id)).ToList();

                            if (filteredShipDet != null && filteredShipDet.Count() > 0) {
                                var shipmentRate = new ShipmentRateCkb {
                                    DeliveryPoint = shipHead.AddCode.ToString(),
                                    ServiceType = shipHead.ServiceType,
                                    Weight = filteredShipDet.Sum(x => x.GrossWeight),
                                    Destination = shipHead.EndDestination
                                };

                                var eta = GetCalculateShipmentRate(shipmentRate);
                                var dest = destCode.Where(x => x.Code == shipHead.EndDestination).FirstOrDefault();

                                var newModel = new ResultSummaryDeliverToCkb {
                                    DeliveryPoint = addCode.Where(x => x.AddressNumber == shipHead.AddressNumber).FirstOrDefault().Name,
                                    ServiceType = listServiceType.Where(x => x.id == shipHead.ServiceType).FirstOrDefault().text,
                                    EndDestination = dest.Name2 + " - " + dest.Street1,
                                    ETA = eta.FirstOrDefault().LeadTime,
                                    EstimatedTimeArrived = eta.FirstOrDefault().LeadTime + " day(s)",
                                    Rate = eta.FirstOrDefault().Rate,
                                    Cost = eta.FirstOrDefault().EstimateCost,
                                    TotalQty = filteredShipDet.Sum(q => q.Qty).ToString(),
                                    AddressCode = shipHead.AddCode.ToString(),
                                    Status = "Submitted"
                                };

                                foreach (var dtl in filteredShipDet) {
                                    var trItem = dbx.TrItem.Where(x => x.PR_Number == dtl.PRNumber && x.Id == dtl.ItemID).FirstOrDefault();

                                    var tabel = new TableSummaryDeliverToCkb {
                                        Id = dtl.Id,
                                        Items = trItem.PR_Number + " " + trItem.POItem + " - " + trItem.ItemDescription,
                                        Qty = dtl.Qty.ToString(),
                                        GrossWeight = Convert.ToInt32(dtl.GrossWeight),
                                        UomWeight = dtl.UOMWeight,
                                        Dimension = (Convert.ToInt32(dtl.Length) * Convert.ToInt32(dtl.Width) * Convert.ToInt32(dtl.Height)).ToString(),
                                        UomDimension = dtl.UOMDimension
                                    };

                                    newModel.TableSummary.Add(tabel);
                                }

                                list.Add(shipHead.EndDestination + shipHead.ServiceType + shipHead.AddressNumber + shipHead.UserID, newModel);
                            }
                        }
                    }
                }

                return list.Select(x => x.Value).ToList();
            }
        }

        public static bool GeneratedShipment(string poNum) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            using (var dbx = new Data.POSTContext()) {
                try {
                    var shipment = dbx.ShipmentCKB.Where(x => x.PoNumber == poNum && x.Status == "Submitted" && x.SentFTP == false && x.ServiceType != "XE").ToList();

                    //var shipmentnonxq = dbx.ShipmentCKB.Where(x => x.PoNumber == poNum && x.Status == "Submitted" && x.SentFTP == false && x.ServiceType != "XQ").ToList();


                    if(shipment.Count() > 0 && shipment != null) {
                        foreach (var item in shipment) {
                            item.SentFTP = true;
                        }

                        SendEmailShipmentNumber(poNum);
                    }

                    //if (shipmentnonxq.Count() > 0 && shipmentnonxq != null) {
                    //    foreach (var item in shipmentnonxq) {
                    //        SendEmailShipmentNumber(poNum);

                    //        item.Status = "Generated";
                    //    }
                    //}


                    dbx.SaveChanges();

                    db.DbContext.Database.CommandTimeout = 600;

                    List<SqlParameter> parameterList = new List<SqlParameter>();

                    // Tambahkan parameter untuk stored procedure sp_start_job
                    parameterList.Add(new SqlParameter("@job_name", "POST_APPS-ShipmentToFTP"));

                    SqlParameter[] parameters = parameterList.ToArray();

                    // Jalankan stored procedure untuk memulai job
                    db.DbContext.Database.ExecuteSqlCommand(
                        @"EXEC msdb.dbo.sp_start_job @job_name",
                        parameters
                    );

                    Console.WriteLine("Job berhasil dijalankan.");

                    

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                } 
            }
        }

        private static void SendEmailShipmentNumber(string poNum) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;

                List<SqlParameter> parameterList1 = new List<SqlParameter>();
                parameterList1.Add(new SqlParameter("@PoNum", poNum));

                SqlParameter[] parameters1 = parameterList1.ToArray();

                var data1 = db.DbContext.Database.SqlQuery<int>(
                               @"exec [dbo].[sp_SendEmailShipmentNumber] @PoNum",
                           parameters1
                           ).ToList();
            }   
        }

        public static bool SubmitReRoute (DropdownReRoute[] newDest, DropdownReRoute[] newSerty) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            using (var dbx = new Data.POSTContext()) {
                try {
                    if (newDest != null && newDest.Count() > 0) {

                        foreach (var item in newDest) {
                            DropdownReRoute newService = null;

                            if (newSerty != null) {
                                newService = newSerty.Where(x => x.Id == item.Id).FirstOrDefault();
                            }

                            if (newService != null) {
                                string[] parts = item.Id.Split('-');
                                var shipmentId = parts[0];
                                var shipmentDetailId = parts[1];

                                long shipId = long.Parse(shipmentId);
                                long shipDtlId = long.Parse(shipmentDetailId);

                                var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                                var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();

                                if (shipment != null && shipmentDetail != null) {

                                    var shipLog = new ShipmentLog {
                                        ShipmentCKBId = shipment.Id,
                                        ShipmentCKBDetailId = shipmentDetail.Id,
                                        ShipmentNumberOld = shipment.ShipmentNumber,
                                        EndDestinationOld = shipment.EndDestination,
                                        ServiceTypeOld = shipment.ServiceType,
                                        CreatedBy = "System",
                                        CreatedDate = DateTime.Now,
                                        UpdatedBy = "System",
                                        UpdatedDate = DateTime.Now,
                                        IsDeleted = false,
                                        DeletedDate = DateTime.Now
                                    };

                                    dbx.ShipmentLog.Add(shipLog);

                                    var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                                    && x.EndDestination == item.Value 
                                                                                    && x.ServiceType == newService.Value 
                                                                                    && x.AddressNumber == shipment.AddressNumber 
                                                                                    && x.Status != "Void"
                                                                                    && x.UserID == shipment.UserID
                                                                                    && x.SentFTP == false).FirstOrDefault();

                                    if (shipmentSame != null) {

                                        if(shipment.Id != shipmentSame.Id) {
                                            var shipmentSameDtl = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();

                                            var shipmentRate = new ShipmentRateCkb {
                                                DeliveryPoint = shipmentSame.AddCode,
                                                ServiceType = shipmentSame.ServiceType,
                                                Weight = shipmentSameDtl.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                                Destination = shipmentSame.EndDestination
                                            };

                                            var eta = GetCalculateShipmentRate(shipmentRate);

                                            shipmentSame.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                            shipmentSame.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                            shipmentSame.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);

                                            shipmentDetail.ShipmentCKBID = shipmentSame.Id;
                                        }
                                    }
                                    else {
                                
                                        var addCode = dbx.AddressCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault();

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = addCode.AddCode,
                                            ServiceType = newService.Value,
                                            Weight = shipmentDetail.GrossWeight,
                                            Destination = item.Value
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        db.DbContext.Database.CommandTimeout = 600;
                                        List<SqlParameter> parameterList = new List<SqlParameter>();
                                        parameterList.Add(new SqlParameter("@PoNum", shipment.PoNumber));
                                        parameterList.Add(new SqlParameter("@Origin", shipment.AddressNumber));
                                        parameterList.Add(new SqlParameter("@AddCode", addCode.AddCode));
                                        parameterList.Add(new SqlParameter("@ServiceType", newService.Value));
                                        parameterList.Add(new SqlParameter("@EndDestination", item.Value));
                                        if (eta.FirstOrDefault().EstimateCost == null) {
                                            parameterList.Add(new SqlParameter("@Cost", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Cost", eta.FirstOrDefault().EstimateCost));
                                        }
                                        if (eta.FirstOrDefault().LeadTime == null) {
                                            parameterList.Add(new SqlParameter("@ETA", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@ETA", eta.FirstOrDefault().LeadTime));
                                        }
                                        if (eta.FirstOrDefault().Rate == null) {
                                            parameterList.Add(new SqlParameter("@Rate", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Rate", eta.FirstOrDefault().Rate));
                                        }
                                        if (eta.FirstOrDefault().RateValidFrom == null) {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", eta.FirstOrDefault().RateValidFrom));
                                        }
                                        if (eta.FirstOrDefault().RateValidTo == null) {
                                            parameterList.Add(new SqlParameter("@RateValidTo", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidTo", eta.FirstOrDefault().RateValidTo));
                                        }
                                        if (shipment.UserID == null) {
                                            parameterList.Add(new SqlParameter("@UserId", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@UserId", shipment.UserID));
                                        }

                                        SqlParameter[] parameters = parameterList.ToArray();

                                        var data = db.DbContext.Database.SqlQuery<int>(
                                                       @"exec [dbo].[sp_CreateShipmentCKB] 
                                                           @PoNum,
                                                           @Origin,
                                                           @AddCode,
                                                           @ServiceType,
                                                           @EndDestination,
                                                           @Cost,
                                                           @ETA,
                                                           @Rate,
                                                           @RateValidFrom,
                                                           @RateValidTo,
                                                           @UserId",
                                                   parameters
                                                   ).ToList();

                                        var shipmentCKBID = (long)data[0];

                                        shipmentDetail.ShipmentCKBID = shipmentCKBID;
                                    }

                                    var shipDtlAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id && x.Id != shipmentDetail.Id).ToList();

                                    if (shipDtlAll != null && shipDtlAll.Count() > 0) { 
                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipment.AddCode,
                                            ServiceType = shipment.ServiceType,
                                            Weight = shipDtlAll.Sum(x => x.GrossWeight),
                                            Destination = shipment.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        shipment.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                        shipment.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                        shipment.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);
                                    }
                                    else {
                                        shipment.Status = "Void";
                                    }

                                    dbx.SaveChanges();
                                }
                            } 
                            else {
                                string[] parts = item.Id.Split('-');
                                var shipmentId = parts[0];
                                var shipmentDetailId = parts[1];

                                long shipId = long.Parse(shipmentId);
                                long shipDtlId = long.Parse(shipmentDetailId);

                                var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                                var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();

                                if (shipment != null && shipmentDetail != null) {


                                    var shipLog = new ShipmentLog {
                                        ShipmentCKBId = shipment.Id,
                                        ShipmentCKBDetailId = shipmentDetail.Id,
                                        ShipmentNumberOld = shipment.ShipmentNumber,
                                        EndDestinationOld = shipment.EndDestination,
                                        ServiceTypeOld = shipment.ServiceType,
                                        CreatedBy = "System",
                                        CreatedDate = DateTime.Now,
                                        UpdatedBy = "System",
                                        UpdatedDate = DateTime.Now,
                                        IsDeleted = false,
                                        DeletedDate = DateTime.Now
                                    };

                                    dbx.ShipmentLog.Add(shipLog);

                                    var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                                  && x.EndDestination == item.Value 
                                                                                  && x.ServiceType == shipment.ServiceType 
                                                                                  && x.AddressNumber == shipment.AddressNumber
                                                                                  && x.UserID == shipment.UserID
                                                                                  && x.Status != "Void" 
                                                                                  && x.SentFTP == false).FirstOrDefault();

                                    if (shipmentSame != null) {

                                        if(shipment.Id != shipmentSame.Id) {
                                            var shipmentSameDtl = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();

                                            var shipmentRate = new ShipmentRateCkb {
                                                DeliveryPoint = shipmentSame.AddCode,
                                                ServiceType = shipmentSame.ServiceType,
                                                Weight = shipmentSameDtl.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                                Destination = shipmentSame.EndDestination
                                            };

                                            var eta = GetCalculateShipmentRate(shipmentRate);

                                            shipmentSame.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                            shipmentSame.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                            shipmentSame.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);

                                            shipmentDetail.ShipmentCKBID = shipmentSame.Id;
                                        }
                                    }
                                    else {
                                        var addCode = dbx.AddressCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault();

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = addCode.AddCode,
                                            ServiceType = shipment.ServiceType,
                                            Weight = shipmentDetail.GrossWeight,
                                            Destination = item.Value
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        db.DbContext.Database.CommandTimeout = 600;
                                        List<SqlParameter> parameterList = new List<SqlParameter>();
                                        parameterList.Add(new SqlParameter("@PoNum", shipment.PoNumber));
                                        parameterList.Add(new SqlParameter("@Origin", shipment.AddressNumber));
                                        parameterList.Add(new SqlParameter("@AddCode", addCode.AddCode));
                                        parameterList.Add(new SqlParameter("@ServiceType", shipment.ServiceType));
                                        parameterList.Add(new SqlParameter("@EndDestination", item.Value));
                                        if (eta.FirstOrDefault().EstimateCost == null) {
                                            parameterList.Add(new SqlParameter("@Cost", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Cost", eta.FirstOrDefault().EstimateCost));
                                        }
                                        if (eta.FirstOrDefault().LeadTime == null) {
                                            parameterList.Add(new SqlParameter("@ETA", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@ETA", eta.FirstOrDefault().LeadTime));
                                        }
                                        if (eta.FirstOrDefault().Rate == null) {
                                            parameterList.Add(new SqlParameter("@Rate", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Rate", eta.FirstOrDefault().Rate));
                                        }
                                        if (eta.FirstOrDefault().RateValidFrom == null) {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", eta.FirstOrDefault().RateValidFrom));
                                        }
                                        if (eta.FirstOrDefault().RateValidTo == null) {
                                            parameterList.Add(new SqlParameter("@RateValidTo", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidTo", eta.FirstOrDefault().RateValidTo));
                                        }
                                        if (shipment.UserID == null) {
                                            parameterList.Add(new SqlParameter("@UserId", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@UserId", shipment.UserID));
                                        }

                                        SqlParameter[] parameters = parameterList.ToArray();

                                        var data = db.DbContext.Database.SqlQuery<int>(
                                                       @"exec [dbo].[sp_CreateShipmentCKB] 
                                                   @PoNum,
                                                   @Origin,
                                                   @AddCode,
                                                   @ServiceType,
                                                   @EndDestination,
                                                   @Cost,
                                                   @ETA,
                                                   @Rate,
                                                   @RateValidFrom,
                                                   @RateValidTo,
                                                   @UserId",
                                                   parameters
                                                   ).ToList();

                                        var shipmentCKBID = (long)data[0];

                                        shipmentDetail.ShipmentCKBID = shipmentCKBID;
                                    }

                                    var shipDtlAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id && x.Id != shipmentDetail.Id).ToList();

                                    if (shipDtlAll != null && shipDtlAll.Count() > 0) {
                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipment.AddCode,
                                            ServiceType = shipment.ServiceType,
                                            Weight = shipDtlAll.Sum(x => x.GrossWeight),
                                            Destination = shipment.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        shipment.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                        shipment.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                        shipment.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);
                                    }
                                    else {
                                        shipment.Status = "Void";
                                    }

                                    dbx.SaveChanges();
                                }
                            }
                        }
                    } 
                    
                    if (newSerty != null && newSerty.Count() > 0) {
                        foreach (var item in newSerty) {

                            DropdownReRoute newDesti = null;

                            if (newDest != null) {
                                newDesti = newDest.Where(x => x.Id == item.Id).FirstOrDefault();
                            }

                            if(newDesti == null) {
                                string[] parts = item.Id.Split('-');
                                var shipmentId = parts[0];
                                var shipmentDetailId = parts[1];

                                long shipId = long.Parse(shipmentId);
                                long shipDtlId = long.Parse(shipmentDetailId);

                                var shipment = dbx.ShipmentCKB.Where(x => x.Id == shipId && x.Status != "Void" && x.SentFTP == false).FirstOrDefault();
                                var shipmentDetail = dbx.ShipmentCKBDetail.Where(x => x.Id == shipDtlId).FirstOrDefault();

                                if (shipment != null && shipmentDetail != null) {
                                    var shipLog = new ShipmentLog {
                                        ShipmentCKBId = shipment.Id,
                                        ShipmentCKBDetailId = shipmentDetail.Id,
                                        ShipmentNumberOld = shipment.ShipmentNumber,
                                        EndDestinationOld = shipment.EndDestination,
                                        ServiceTypeOld = shipment.ServiceType,
                                        CreatedBy = "System",
                                        CreatedDate = DateTime.Now,
                                        UpdatedBy = "System",
                                        UpdatedDate = DateTime.Now,
                                        IsDeleted = false,
                                        DeletedDate = DateTime.Now
                                    };

                                    dbx.ShipmentLog.Add(shipLog);

                                    var shipmentSame = dbx.ShipmentCKB.Where(x => x.PoNumber == shipment.PoNumber 
                                                                                && x.EndDestination == shipment.EndDestination 
                                                                                && x.AddressNumber == shipment.AddressNumber 
                                                                                && x.ServiceType == item.Value
                                                                                && x.UserID == shipment.UserID
                                                                                && x.Status != "Void" 
                                                                                && x.SentFTP == false).FirstOrDefault();

                                    if (shipmentSame != null) {

                                        if(shipment.Id != shipmentSame.Id) {
                                            var shipmentSameDtl = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipmentSame.Id).ToList();

                                            var shipmentRate = new ShipmentRateCkb {
                                                DeliveryPoint = shipmentSame.AddCode,
                                                ServiceType = shipmentSame.ServiceType,
                                                Weight = shipmentSameDtl.Sum(x => x.GrossWeight) + shipmentDetail.GrossWeight,
                                                Destination = shipmentSame.EndDestination
                                            };

                                            var eta = GetCalculateShipmentRate(shipmentRate);

                                            shipmentSame.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                            shipmentSame.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                            shipmentSame.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);

                                            shipmentDetail.ShipmentCKBID = shipmentSame.Id;
                                        }  
                                    }
                                    else {
                                        var addCode = dbx.AddressCode.Where(x => x.AddressNumber == shipment.AddressNumber).FirstOrDefault();

                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = addCode.AddCode,
                                            ServiceType = item.Value,
                                            Weight = shipmentDetail.GrossWeight,
                                            Destination = shipment.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        db.DbContext.Database.CommandTimeout = 600;
                                        List<SqlParameter> parameterList = new List<SqlParameter>();
                                        parameterList.Add(new SqlParameter("@PoNum", shipment.PoNumber));
                                        parameterList.Add(new SqlParameter("@Origin", shipment.AddressNumber));
                                        parameterList.Add(new SqlParameter("@AddCode", addCode.AddCode));
                                        parameterList.Add(new SqlParameter("@ServiceType", item.Value));
                                        parameterList.Add(new SqlParameter("@EndDestination", shipment.EndDestination));
                                        if (eta.FirstOrDefault().EstimateCost == null) {
                                            parameterList.Add(new SqlParameter("@Cost", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Cost", eta.FirstOrDefault().EstimateCost));
                                        }
                                        if (eta.FirstOrDefault().LeadTime == null) {
                                            parameterList.Add(new SqlParameter("@ETA", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@ETA", eta.FirstOrDefault().LeadTime));
                                        }
                                        if (eta.FirstOrDefault().Rate == null) {
                                            parameterList.Add(new SqlParameter("@Rate", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@Rate", eta.FirstOrDefault().Rate));
                                        }
                                        if (eta.FirstOrDefault().RateValidFrom == null) {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidFrom", eta.FirstOrDefault().RateValidFrom));
                                        }
                                        if (eta.FirstOrDefault().RateValidTo == null) {
                                            parameterList.Add(new SqlParameter("@RateValidTo", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@RateValidTo", eta.FirstOrDefault().RateValidTo));
                                        }
                                        if (shipment.UserID == null) {
                                            parameterList.Add(new SqlParameter("@UserId", DBNull.Value));
                                        }
                                        else {
                                            parameterList.Add(new SqlParameter("@UserId", shipment.UserID));
                                        }

                                        SqlParameter[] parameters = parameterList.ToArray();

                                        var data = db.DbContext.Database.SqlQuery<int>(
                                                      @"exec [dbo].[sp_CreateShipmentCKB] 
                                                   @PoNum,
                                                   @Origin,
                                                   @AddCode,
                                                   @ServiceType,
                                                   @EndDestination,
                                                   @Cost,
                                                   @ETA,
                                                   @Rate,
                                                   @RateValidFrom,
                                                   @RateValidTo,
                                                   @UserId",
                                                  parameters
                                                  ).ToList();

                                        var shipmentCKBID = (long)data[0];

                                        shipmentDetail.ShipmentCKBID = shipmentCKBID;
                                    }

                                    var shipDtlAll = dbx.ShipmentCKBDetail.Where(x => x.ShipmentCKBID == shipment.Id && x.Id != shipmentDetail.Id).ToList();

                                    if (shipDtlAll != null && shipDtlAll.Count() > 0) {
                                        var shipmentRate = new ShipmentRateCkb {
                                            DeliveryPoint = shipment.AddCode,
                                            ServiceType = shipment.ServiceType,
                                            Weight = shipDtlAll.Sum(x => x.GrossWeight),
                                            Destination = shipment.EndDestination
                                        };

                                        var eta = GetCalculateShipmentRate(shipmentRate);

                                        shipment.Rate = eta.FirstOrDefault().Rate == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().Rate);
                                        shipment.ETA = eta.FirstOrDefault().LeadTime == null ? "" : eta.FirstOrDefault().LeadTime.ToString();
                                        shipment.Cost = eta.FirstOrDefault().EstimateCost == null ? 0 : Convert.ToDecimal(eta.FirstOrDefault().EstimateCost);
                                    }
                                    else {
                                        shipment.Status = "Void";
                                    }

                                    dbx.SaveChanges();
                                }
                            }
                        }
                    }

                    return true;
                }
                catch {
                    Console.WriteLine("Error!");
                    return false;
                }
            }    
        }

        #endregion

        #region excel
        public static MemoryStream DownloadToExcelInvoiceApproval(InvoiceCKBApprovalParam model) {
            try {
                XSSFWorkbook workbookGR = new XSSFWorkbook();

                ISheet sheetGR = workbookGR.CreateSheet("Invoice Approval");

                //Create a header row

                var headerRow = sheetGR.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("Shipment Number");
                headerRow.CreateCell(1).SetCellValue("Origin");
                headerRow.CreateCell(2).SetCellValue("Destination");
                headerRow.CreateCell(3).SetCellValue("Service Type");
                headerRow.CreateCell(4).SetCellValue("Item Description");
                headerRow.CreateCell(5).SetCellValue("Chargeable Weight");
                headerRow.CreateCell(6).SetCellValue("PR Number");
                headerRow.CreateCell(7).SetCellValue("Cost Center");
                headerRow.CreateCell(8).SetCellValue("GL Account");
                headerRow.CreateCell(9).SetCellValue("Status");

                int rowNumber = 1;

                var data = Service.POST.CkbService.GetDataInvoiceCKBApproval(model);

                foreach (var item in data) {
                    var rowQuestion = sheetGR.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.ShipmentNumber);
                    rowQuestion.CreateCell(1).SetCellValue(item.Origin);
                    rowQuestion.CreateCell(2).SetCellValue(item.Destination);

                    //string formattedValuePlan = item.PlanAmount != null ? $"{item.PlanAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(3).SetCellValue(item.ServiceType);

                    //string formattedValueActual = item.ActualAmount != null ? $"{item.ActualAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(4).SetCellValue(item.ItemDescription);

                    rowQuestion.CreateCell(5).SetCellValue((double)item.ChargeableWeight);
                    rowQuestion.CreateCell(6).SetCellValue(item.PRNumber);

                    //string formattedValueDiff = item.DiffAmount != null ? $"{item.DiffAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(7).SetCellValue(item.CostCenter);

                    rowQuestion.CreateCell(8).SetCellValue(item.GLAcc);
                    rowQuestion.CreateCell(9).SetCellValue(item.StatusApproval);


                    rowNumber = rowNumber + 1;
                }

                for (int i = 0; i <= 8; i++) {
                    sheetGR.AutoSizeColumn(i);
                }

                MemoryStream output = new MemoryStream();
                workbookGR.Write(output);

                return output;
            }
            catch (Exception ex) {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookInvApproval.Write(output);
                return output;
            }
        }
            #endregion
    }
}
