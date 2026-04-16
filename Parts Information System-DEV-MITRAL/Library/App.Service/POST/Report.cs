using App.Data.Caching;
using App.Data.Domain.POST;
using App.Domain;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace App.Service.POST
{
    public static class Report
    {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public readonly static XSSFWorkbook workbookVendorPerformance = new XSSFWorkbook();
        public readonly static XSSFWorkbook workbookBOP = new XSSFWorkbook();

        #region List

        public static MemoryStream DownloadToExcelBOP(SearchBOPMonthly model)
        {
            try
            {
                //Create new Excel Sheet
                XSSFWorkbook workbookGR = new XSSFWorkbook();
                ISheet sheetGRSummary = workbookGR.CreateSheet("Summary");
                var font = workbookGR.CreateFont();
                var firstRow = sheetGRSummary.CreateRow(0);

                ICellStyle dateCellStyle = workbookGR.CreateCellStyle();
                short dateFormat = workbookGR.CreateDataFormat().GetFormat("yyyy-MM-dd");
                dateCellStyle.DataFormat = dateFormat;

                firstRow.CreateCell(0).SetCellValue("Period From :");
                var periodFrom = firstRow.CreateCell(1);
                if (model.PeriodFrom.HasValue)
                {
                    periodFrom.SetCellValue(model.PeriodFrom.Value);
                    periodFrom.CellStyle = dateCellStyle;
                }
                else
                {
                    periodFrom.SetCellValue("-");
                }

                var secondRow = sheetGRSummary.CreateRow(1);
                secondRow.CreateCell(0).SetCellValue("Period To :");
                var periodTo = secondRow.CreateCell(1);
                if (model.PeriodFrom.HasValue)
                {
                    periodTo.SetCellValue(model.PeriodTo.Value);
                    periodTo.CellStyle = dateCellStyle;
                }
                else
                {
                    periodTo.SetCellValue("-");
                }

                var thirdRow = sheetGRSummary.CreateRow(2);
                thirdRow.CreateCell(0).SetCellValue("Account Assignment :");
                thirdRow.CreateCell(1).SetCellValue(model.AccountAssignment ?? "-");

                var fourthRow = sheetGRSummary.CreateRow(3);
                fourthRow.CreateCell(0).SetCellValue("Payment Milestone :");
                var paymentMils = "";
                if (model.PaymentMilestone == 2)
                {
                    paymentMils = "Full Payment";
                }
                else if (model.PaymentMilestone == 3)
                {
                    paymentMils = "Down Payment";
                }
                else if (model.PaymentMilestone == 5)
                {
                    paymentMils = "Approval Drawing";
                }
                else if (model.PaymentMilestone == 6)
                {
                    paymentMils = "Material Ready To Ship";
                }
                else if (model.PaymentMilestone == 7)
                {
                    paymentMils = "Material On Site";
                }
                else if (model.PaymentMilestone == 8)
                {
                    paymentMils = "Installation/Commisioning";
                }
                else if (model.PaymentMilestone == 9)
                {
                    paymentMils = "Retention";
                }
                else
                {
                    paymentMils = "-";
                }

                fourthRow.CreateCell(1).SetCellValue(paymentMils);

                var sixthRow = sheetGRSummary.CreateRow(5);
                sixthRow.CreateCell(0).SetCellValue("Year");
                sixthRow.CreateCell(1).SetCellValue("Month");
                sixthRow.CreateCell(2).SetCellValue("Plan Amount");
                sixthRow.CreateCell(3).SetCellValue("Actual Amount");

                int rowNumberSummary = 6;

                var dataSummary = Service.POST.Report.GetListBopMonthlyCharts(model);

                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat;
                nfi.NumberDecimalDigits = 2;

                foreach (var item in dataSummary)
                {
                    var rowQuestion = sheetGRSummary.CreateRow(rowNumberSummary);
                    rowQuestion.CreateCell(0).SetCellValue(item.IYear);
                    rowQuestion.CreateCell(1).SetCellValue(item.MMonth);

                    string formattedValuePlan = item.PlanAmount != null ? $"{item.PlanAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(2).SetCellValue(formattedValuePlan);

                    string formattedValueActual = item.ActualAmount != null ? $"{item.ActualAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(3).SetCellValue(formattedValueActual);

                    rowNumberSummary = rowNumberSummary + 1;
                }

                for (int i = 0; i <= 3; i++)
                {
                    sheetGRSummary.AutoSizeColumn(i);
                }

                /* Sheet 2 */

                ISheet sheetGR = workbookGR.CreateSheet("Detail");

                //Create a header row

                var headerRow = sheetGR.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("PO Number");
                headerRow.CreateCell(1).SetCellValue("Vendor Name");
                headerRow.CreateCell(2).SetCellValue("Currency");
                headerRow.CreateCell(3).SetCellValue("Total Amount Plan");
                headerRow.CreateCell(4).SetCellValue("Total Amount Actual");
                headerRow.CreateCell(5).SetCellValue("Plan Due Date");
                headerRow.CreateCell(6).SetCellValue("Actual Date");
                headerRow.CreateCell(7).SetCellValue("Diff Amount");
                headerRow.CreateCell(8).SetCellValue("Milestone Status");


                int rowNumber = 1;

                var data = Service.POST.Report.GetListBopMonthlyReports(model);

                foreach (var item in data)
                {
                    var rowQuestion = sheetGR.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.PO_Number);
                    rowQuestion.CreateCell(1).SetCellValue(item.VendorName);
                    rowQuestion.CreateCell(2).SetCellValue(item.Currency);

                    string formattedValuePlan = item.PlanAmount != null ? $"{item.PlanAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(3).SetCellValue(formattedValuePlan);

                    string formattedValueActual = item.ActualAmount != null ? $"{item.ActualAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(4).SetCellValue(formattedValueActual);

                    rowQuestion.CreateCell(5).SetCellValue(item.PlanDate.ToString() ?? "-");
                    rowQuestion.CreateCell(6).SetCellValue(item.ActualDate.ToString() ?? "-");

                    string formattedValueDiff = item.DiffAmount != null ? $"{item.DiffAmount:#,##0.00}" : "";
                    rowQuestion.CreateCell(7).SetCellValue(item.DiffAmount.ToString() ?? "-");

                    rowQuestion.CreateCell(8).SetCellValue(item.MilestoneStatusText);


                    rowNumber = rowNumber + 1;
                }

                for (int i = 0; i <= 8; i++)
                {
                    sheetGR.AutoSizeColumn(i);
                }

                MemoryStream output = new MemoryStream();
                workbookGR.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookBOP.Write(output);
                return output;
            }
        }

        public static List<BopMonthlyReport> GetListBopMonthlyReports(SearchBOPMonthly param)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                if (param.AccountAssignment == null || param.AccountAssignment == "")
                {
                    parameterList.Add(new SqlParameter("@accountAssignment",
                    DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@accountAssignment",
                    param.AccountAssignment));
                }

                if (param.PeriodFrom == null)
                {
                    parameterList.Add(new SqlParameter("@PeridoFrom",
                     DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@PeridoFrom",
                     param.PeriodFrom));
                }

                if (param.PeriodFrom == null)
                {
                    parameterList.Add(new SqlParameter("@PeriodTo",
                     DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@PeriodTo",
                     param.PeriodTo));
                }

                if (param.PaymentMilestone == null || param.PaymentMilestone == 0)
                {
                    parameterList.Add(new SqlParameter("@milestoneid",
                    DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@milestoneid",
                    param.PaymentMilestone));
                }

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<BopMonthlyReport>(
                               @"exec [dbo].[Sp_GetDataBopMonthlyReportDetail] 
                               @accountAssignment,
                               @PeridoFrom,
                               @PeriodTo,
                               @milestoneid",
                               parameters
                           ).ToList();
                return data;
            }
        }

        public static List<BopMonthlyChart> GetListBopMonthlyCharts(SearchBOPMonthly param)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                if (param.AccountAssignment == null || param.AccountAssignment == "")
                {
                    parameterList.Add(new SqlParameter("@accountAssignment",
                    DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@accountAssignment",
                    param.AccountAssignment));
                }

                if (param.PeriodFrom == null)
                {
                    parameterList.Add(new SqlParameter("@PeridoFrom",
                     DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@PeridoFrom",
                     param.PeriodFrom));
                }

                if (param.PeriodFrom == null)
                {
                    parameterList.Add(new SqlParameter("@PeriodTo",
                     DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@PeriodTo",
                     param.PeriodTo));
                }

                if (param.PaymentMilestone == null || param.PaymentMilestone == 0)
                {
                    parameterList.Add(new SqlParameter("@milestoneid",
                    DBNull.Value));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@milestoneid",
                    param.PaymentMilestone));
                }


                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<BopMonthlyChart>(
                               @"exec [dbo].[Sp_GetDataBopMonthlyReport] 
                               @accountAssignment,
                               @PeridoFrom,
                               @PeriodTo,
                               @milestoneid",
                               parameters
                           ).ToList();

                return data;
            }
        }

        public static List<ReportSLAModel> GetListReportSla(string user, SearchReport param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = DateTime.ParseExact(param.startPrDateRelease, Global.dateformatParam, null).ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = DateTime.ParseExact(param.endPrDateRelease, Global.dateformatParam, null).ToString();


            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", param.isTotal ? 1 : 0));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));
                parameterList.Add(new SqlParameter("@pono", param.pono ?? ""));
                parameterList.Add(new SqlParameter("@invoiceno", param.invoiceno ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@accountAssignment", param.accountAssignment == null ? "" : param.accountAssignment));
                parameterList.Add(new SqlParameter("@milestoneId", param.milestoneId == null ? "" : param.milestoneId.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@milestoneStatus", param.milestoneStatus == null ? "" : param.milestoneStatus));
                if (param.milestoneStatus == "1")
                {
                    parameterList.Add(new SqlParameter("@isCreated", "0"));
                }
                else if (param.milestoneStatus == "2")
                {
                    parameterList.Add(new SqlParameter("@isCreated", "1"));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@isCreated", ""));
                }
                parameterList.Add(new SqlParameter("@requestBySAP", param.pocreator == null ? "" : param.pocreator.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ReportSLAModel>(@"exec [dbo].[SP_ReportSLA_LIST]
	                @user		   
                  , @statusPO	   
                  , @startPODate	   
                  , @endPODate		   
                  , @branch			   
                  , @supplier		   
                  , @userPIC
                  , @startDeliveryDate 
                  , @endDeliveryDate   
                  , @skip
                  , @take
                  , @isExport
                  , @isTotal
                  , @order
                  , @sort
                  , @pono
                  , @invoiceno 
                  , @prNumber
                  , @starPrDateRelease
                  , @endPrDateRelease
                  , @poDocType
                  , @bussinessArea
                  , @poDocTypeCategory
                  , @performanceVendor
                  , @area
                  , @invoiceNoByVendor
                  , @wbsElement
                  , @trackingNo                  
                  , @accountAssignment
                  , @milestoneId
                  , @milestoneStatus
                  , @isCreated
                  , @requestBySAP
                ", parameters).ToList();
                return data;
            }
        }
        public static List<PaymentProgressReportModel> GetListReportPayment(string user, SearchPaymentProgress param)
        {
            if (param.InvoiceDateStart != null) param.InvoiceDateStart = DateTime.ParseExact(param.InvoiceDateStart, Global.dateformatParam, null).ToString();
            if (param.InvoiceDateEnd != null) param.InvoiceDateEnd = DateTime.ParseExact(param.InvoiceDateEnd, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleStart != null) param.PaymentScheduleStart = DateTime.ParseExact(param.PaymentScheduleStart, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleEnd != null) param.PaymentScheduleEnd = DateTime.ParseExact(param.PaymentScheduleEnd, Global.dateformatParam, null).ToString();



            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", param.InvoiceDateStart ?? ""));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", param.InvoiceDateEnd ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", param.PaymentScheduleStart ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", param.PaymentScheduleEnd ?? ""));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", param.InvoiceNo ?? ""));
                parameterList.Add(new SqlParameter("@ClearingNumber", param.ClearingNumber ?? ""));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus ?? ""));
                parameterList.Add(new SqlParameter("@PONumber", param.PoNo ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", param.isTotal ? 1 : 0));
                // parameterList.Add(new SqlParameter("@isClearing", 0));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PaymentProgressReportModel>(@"exec [dbo].[SP_GetPaymentProgressReportNew]
                  @user 
	              ,@InvoiceDateFrom	
                  , @InvoiceDateTo	  
                  , @PaymentScheduleFrom	 
                  , @PaymentScheduleTo	  
                  , @VendorInvoiceNumber
				  , @PONumber
                  , @ClearingNumber	   
                  , @invoiceStatus		
                  , @sort	
	              , @order	
	              , @skip
	              , @take					
	              , @isTotal
	              , @isExport
                ", parameters).ToList();
                return data;
            }
        }

        public static int GetTotalRowSla(string user, SearchReport param)
        {
            //if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            //if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            //if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            //if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();


            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", "0"));
                parameterList.Add(new SqlParameter("@isTotal", "1"));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "item.PO_Number"));
                parameterList.Add(new SqlParameter("@pono", param.pono ?? ""));
                parameterList.Add(new SqlParameter("@invoiceno", param.invoiceno ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@accountAssignment", param.accountAssignment == null ? "" : param.accountAssignment));
                parameterList.Add(new SqlParameter("@milestoneId", param.milestoneId == null ? "" : param.milestoneId.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@milestoneStatus", param.milestoneStatus == null ? "" : param.milestoneStatus));
                if (param.milestoneStatus == "1")
                {
                    parameterList.Add(new SqlParameter("@isCreated", "0"));
                }
                else if (param.milestoneStatus == "2")
                {
                    parameterList.Add(new SqlParameter("@isCreated", "1"));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@isCreated", ""));
                }
                //parameterList.Add(new SqlParameter("@requestBySAP", param.pocreator == null ? "" : param.pocreator.Replace(",", "','")));

                parameterList.Add(new SqlParameter("@requestBySAP", param.pocreator == null ? "" : param.pocreator));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<TotalSla>(@"exec [dbo].[SP_ReportSLA_LIST]
	                @user		   
                  , @statusPO	   
                  , @startPODate	   
                  , @endPODate		   
                  , @branch			   
                  , @supplier		   
                  , @userPIC		   
                  , @startDeliveryDate 
                  , @endDeliveryDate   
                  , @skip
                  , @take
                  , @isExport
                  , @isTotal
                  , @order
                  , @sort
                  , @pono
                  , @invoiceno
                  , @prNumber
                  , @starPrDateRelease
                  , @endPrDateRelease
                  , @poDocType
                  , @bussinessArea
                  , @poDocTypeCategory
                  , @performanceVendor
                  , @area
                  , @invoiceNoByVendor
                  , @wbsElement
                  , @trackingNo                  
                  , @accountAssignment
                  , @milestoneId
                  , @milestoneStatus
                  , @isCreated
                  , @requestBySAP
                ", parameters).FirstOrDefault();
                return data.CountTotal;
            }
        }

        public static CountingSummaryFeedback GetCountingFeedbackVendorPerformance(string user, ParamSearchFeedbackPerformance param)
        {
            var result = new CountingSummaryFeedback();
            List<FeedbackFromVendorModel> listData = GetListFeedbackVendorPerformance(user, param).ToList();

            var countDelivered = listData.Count();
            var countGood = listData.Where(o => o.LetterType == "GOOD").Count();
            var countPoor = listData.Where(o => o.LetterType == "POOR").Count();
            var countFeedback = listData.Where(o => o.LetterType == "POOR" && o.FeedbackDate != null).Count();
            var countOutstandingFeedback = listData.Where(o => o.LetterType == "POOR" && o.FeedbackDate == null).Count();

            result.LetterDelivered = countDelivered;
            result.LetterGood = countGood;
            result.LetterPoor = countPoor;
            result.Feedback = countFeedback;
            result.OutstandingFeedback = countOutstandingFeedback;

            return result;
        }

        public static List<FeedbackFromVendorModel> GetListFeedbackVendorPerformance(string user, ParamSearchFeedbackPerformance param)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> ParametersList = new List<SqlParameter>();
                ParametersList.Add(new SqlParameter("@user", user ?? ""));
                ParametersList.Add(new SqlParameter("@vendorId", param.vendorId ?? ""));
                ParametersList.Add(new SqlParameter("@periodYear", param.periodYear ?? ""));
                ParametersList.Add(new SqlParameter("@periodMonth", param.periodMonth ?? ""));
                ParametersList.Add(new SqlParameter("@purchasingdoctype", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                ParametersList.Add(new SqlParameter("@letterType", param.letterType ?? ""));

                SqlParameter[] parameters = ParametersList.ToArray();

                var data = db.DbContext.Database.SqlQuery<FeedbackFromVendorModel>(@" exec [dbo].[SP_GetFeedbackPerformanceFromVendor]
                      @user
                    , @vendorId
                    , @periodYear                    
                    , @periodMonth          
                    , @purchasingdoctype  
                    , @letterType

                ", parameters).ToList();

                return data;
            }
        }

        public static List<ReportVendorPerformanceModel> GetListReportVendorPerformance(string user, ParamSearchVendorPerformance param)
        {
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", param.isTotal ? 1 : 0));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@vendorId", param.vendorId ?? ""));
                parameterList.Add(new SqlParameter("@orderingPerformanceBy", param.orderingPerformanceBy == null ? "" : param.orderingPerformanceBy.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@regionOrSite", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branchOrPlant", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@order", param.order ?? ""));
                parameterList.Add(new SqlParameter("@purchasingdoctype", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));


                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ReportVendorPerformanceModel>(@"exec [dbo].[SP_GetReportVendorPerformance]
	                @isHaveParam		   
                  , @skip	   
                  , @take	   
                  , @isExport		   
                  , @isTotal			   
                  , @user		   
                  , @startPODate
                  , @endPODate                   
                  , @startDeliveryDate 
                  , @endDeliveryDate 
                  , @vendorId   
                  , @orderingPerformanceBy                  
                  , @area
                  , @regionOrSite
                  , @branchOrPlant                  
                  , @order          
                  , @purchasingdoctype
                  , @poDocTypeCategory
                ", parameters).ToList();
                return data;
            }
        }
        public static int GetTotalRowVendorPerformance(string user, ParamSearchVendorPerformance param)
        {
            //if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            //if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();


            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", "1"));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@vendorId", param.vendorId ?? ""));
                parameterList.Add(new SqlParameter("@orderingPerformanceBy", param.orderingPerformanceBy == null ? "" : param.orderingPerformanceBy.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@regionOrSite", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branchOrPlant", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@order", param.order ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<TotalVendorPerformance>(@"exec [dbo].[SP_GetReportVendorPerformance]
	                @isHaveParam		   
                  , @skip	   
                  , @take	   
                  , @isExport		   
                  , @isTotal			   
                  , @user		   
                  , @startPODate
                  , @endPODate 
                  , @startDeliveryDate 
                  , @endDeliveryDate 
                  , @vendorId   
                  , @orderingPerformanceBy
                  , @area
                  , @regionOrSite
                  , @branchOrPlant
                  , @order
                  , @poDocTypeCategory
                ", parameters).ToList();
                return data.Count;
            }
        }
        public static List<PoPaymentStatus> GetPoPaymentStatus(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = DateTime.ParseExact(param.startPrDateRelease, Global.dateformatParam, null).ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = DateTime.ParseExact(param.endPrDateRelease, Global.dateformatParam, null).ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                List<PoPaymentStatus> results = new List<PoPaymentStatus>();
                PoPaymentStatus status = new PoPaymentStatus();
                status.StatusConfirmation = GetDataConfirmation(user, param).ToString();
                status.StatusProcessing = GetDataProcessing(user, param).ToString();
                status.StatusDelivering = GetDataDELIVERY(user, param).ToString();
                status.StatusBAST = GetDataBAST(user, param).ToString();
                status.StatusGRSA = GetDataGRSA(user, param).ToString();
                status.StatusInvoiceSubmit = GetDataInvoice(user, param).ToString();
                status.StatusInvoiceHardcopy = GetDataInvoiceHArdCopy(user, param).ToString();
                status.StatusInvoicePosted = GetDataPosted(user, param).ToString();
                status.StatusInvoicePaid = GetDataInvoicePAID(user, param).ToString();
                results.Add(status);
                return results;
            }

        }
        public static int GetDataInvoicePAID(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentPAID]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataPosted(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentPOSTED]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataInvoiceHArdCopy(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentINVOICEHARDCOPY]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataInvoice(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusINVOICE]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataGRSA(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusGRSA]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataDELIVERY(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusDELIVERY]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataBAST(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusBAST]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataProcessing(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusProcessing]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }


        }
        public static int GetDataConfirmation(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = param.startDeliveryDate.ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = param.endDeliveryDate.ToString();
            if (param.startPODate != null) param.startPODate = param.startPODate.ToString();
            if (param.endPODate != null) param.endPODate = param.endPODate.ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = param.startPrDateRelease.ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = param.endPrDateRelease.ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();
                var countData = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetDataCountPoPaymentStatusConfirmation]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor                  
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo   
                  , @userPIC   
                ", parameters).FirstOrDefault();
                return countData;
            }

        }
        public static List<PoProgressStatus> GetDataPoProgressStatus(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = DateTime.ParseExact(param.startPrDateRelease, Global.dateformatParam, null).ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = DateTime.ParseExact(param.endPrDateRelease, Global.dateformatParam, null).ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                //parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory ?? ""));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PoProgressStatus>(@"exec [dbo].[SP_GetDataPoProgressStatus]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDate
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo 
                  , @userPIC
                ", parameters).ToList();

                return data;

            }
        }

        public static List<DeliveryStatusChart> GetDataDeliveryStatus(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = DateTime.ParseExact(param.startPrDateRelease, Global.dateformatParam, null).ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = DateTime.ParseExact(param.endPrDateRelease, Global.dateformatParam, null).ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDatev", param.endDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DeliveryStatusChart>(@"exec [dbo].[SP_GetDataDeliveryStatus]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDatev
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo 
                  , @userPIC
                ", parameters).ToList();

                return data;
            }
        }

        public static List<OtifDeliveryChart> GetDataOtifDellivery(string user, ParamSearchDeliveryProgress param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();
            if (param.startPrDateRelease != null) param.startPrDateRelease = DateTime.ParseExact(param.startPrDateRelease, Global.dateformatParam, null).ToString();
            if (param.endPrDateRelease != null) param.endPrDateRelease = DateTime.ParseExact(param.endPrDateRelease, Global.dateformatParam, null).ToString();

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@isHaveParam", param.isHaveParam ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@poNumber", param.poNumber ?? ""));
                parameterList.Add(new SqlParameter("@prNumber", param.prNumber ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDatev", param.endDeliveryDate ?? "")); 
                
                parameterList.Add(new SqlParameter("@poDocType", param.poDocType == null ? "" : param.poDocType.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@calculateDataBy", param.calculateDataBy ?? ""));
                parameterList.Add(new SqlParameter("@poDocTypeCategory", param.poDocTypeCategory == null ? "" : param.poDocTypeCategory.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@area", param.area ?? ""));
                parameterList.Add(new SqlParameter("@bussinessArea", param.bussinessArea == null ? "" : param.bussinessArea.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@branch", param.branch == null ? "" : param.branch.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@supplier", param.supplier == null ? "" : param.supplier.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus == null ? "" : param.invoiceStatus.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@performanceVendor", param.performanceVendor == null ? "" : param.performanceVendor.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@wbsElement", param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@starPrDateRelease", param.startPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@endPrDateRelease", param.endPrDateRelease ?? ""));
                parameterList.Add(new SqlParameter("@invoiceNoByVendor", param.invoiceNoByVendor ?? ""));
                parameterList.Add(new SqlParameter("@trackingNo", param.trackingNo == null ? "" : param.trackingNo.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC == null ? "" : param.userPIC.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<OtifDeliveryChart>(@"exec [dbo].[SP_GetDataOtifDelivery]
                    @isHaveParam  
                  , @user
                  , @poNumber
                  , @prNumber                  
                  , @startPODate
                  , @endPODate
                  , @startDeliveryDate
                  , @endDeliveryDatev
                  , @poDocType
                  , @statusPO
                  , @calculateDataBy
                  , @poDocTypeCategory
                  , @area
                  , @bussinessArea
                  , @branch
                  , @supplier
                  , @invoiceStatus
                  , @performanceVendor
                  , @wbsElement
                  , @starPrDateRelease   
                  , @endPrDateRelease   
                  , @invoiceNoByVendor   
                  , @trackingNo 
                  , @userPIC
                ", parameters).ToList();

                return data;
            }
        }

        public static List<PoProgressStatusChart> GetDataPoProgressStatusItem(List<PoProgressStatus> DataPoProgress)
        {
            List<PoProgressStatusChart> dataList = new List<PoProgressStatusChart>();

            PoProgressStatusChart data = new PoProgressStatusChart
            {
                Incoming = DataPoProgress.Count(status => status.PO_ProgressStatus == "DRAFT"),
                InProgress = DataPoProgress.Count(status => status.PO_ProgressStatus == "PROGRESS"),
                Completed = DataPoProgress.Count(status => status.PO_ProgressStatus == "DONE"),
                Rejected = DataPoProgress.Count(status => status.PO_ProgressStatus == "REJECT"),
                Sla_GR = DataPoProgress.Sum(o => o.Sla_GR),
                Total = DataPoProgress.Count()
            };

            dataList.Add(data);

            return dataList;
        }

        public static List<PoProgressStatusChart> GetDataPoProgressStatusPo(List<PoProgressStatus> DataPoProgress)
        {
            List<PoProgressStatusChart> dataList = new List<PoProgressStatusChart>();

            var distinctDataList = DataPoProgress
                                    .GroupBy(d => d.PO_Number)
                                    .Select(g => g.First())
                                    .ToList();



            PoProgressStatusChart data = new PoProgressStatusChart
            {
                Incoming = distinctDataList.Count(status => status.PO_ProgressStatus == "DRAFT"),
                InProgress = distinctDataList.Count(status => status.PO_ProgressStatus == "PROGRESS"),
                Rejected = distinctDataList.Count(status => status.PO_ProgressStatus == "REJECT"),
                Completed = distinctDataList.Count(status => status.PO_ProgressStatus == "DONE"),
                Sla_GR = DataPoProgress.Sum(o => o.Sla_GR),
                Total = distinctDataList.Count()
            };

            dataList.Add(data);

            return dataList;
        }

        public static List<PoProgressStatusAmountChart> GetDataTotalAmountPoProgress(List<PoProgressStatus> DataPoProgress)
        {
            List<PoProgressStatusAmountChart> dataList = new List<PoProgressStatusAmountChart>();

            var distinctDataList = DataPoProgress
                                    .GroupBy(d => d.PO_Number)
                                    .Select(g => g.First())
                                    .ToList();

            PoProgressStatusAmountChart data = new PoProgressStatusAmountChart
            {
                Incoming = distinctDataList.Count(status => status.PO_ProgressStatus == "DRAFT") == 0 ? 0 : distinctDataList.Where(status => status.PO_ProgressStatus == "DRAFT").Sum(o => decimal.Parse(o.PO_Amount)),
                InProgress = distinctDataList.Count(status => status.PO_ProgressStatus == "PROGRESS") == 0 ? 0 : distinctDataList.Where(status => status.PO_ProgressStatus == "PROGRESS").Sum(o => decimal.Parse(o.PO_Amount)),
                Rejected = distinctDataList.Count(status => status.PO_ProgressStatus == "REJECT") == 0 ? 0 : distinctDataList.Where(status => status.PO_ProgressStatus == "REJECT").Sum(o => decimal.Parse(o.PO_Amount)),
                Completed = distinctDataList.Count(status => status.PO_ProgressStatus == "DONE") == 0 ? 0 : distinctDataList.Where(status => status.PO_ProgressStatus == "DONE").Sum(o => decimal.Parse(o.PO_Amount)),
                Total = distinctDataList.Count() == 0 ? 0 : distinctDataList.Sum(o => decimal.Parse(o.PO_Amount))
            };

            data.Incoming = decimal.Parse(convertToUSD(data.Incoming.ToString()));
            data.InProgress = decimal.Parse(convertToUSD(data.InProgress.ToString()));
            data.Rejected = decimal.Parse(convertToUSD(data.Rejected.ToString()));
            data.Completed = decimal.Parse(convertToUSD(data.Completed.ToString()));
            data.Total = decimal.Parse(convertToUSD(data.Total.ToString()));

            dataList.Add(data);

            return dataList;
        }

        public static List<DeliveryStatusTable> GetDataDeliveryStatusForTable(List<DeliveryStatusChart> DataOtifDelivery)
        {
            List<DeliveryStatusTable> dataList = new List<DeliveryStatusTable>();

            var dataDeliveryStatus = DataOtifDelivery
                .GroupBy(d => d.PoYearMonth)
                .Select(g => new
                {
                    PoYearMonth = g.Key,
                    OnProcessCount = g.Count(d => d.PO_Deliverytatus == "ON PROCESS"),
                    PartialCount = g.Count(d => d.PO_Deliverytatus == "PARTIAL"),
                    CompletedCount = g.Count(d => d.PO_Deliverytatus == "COMPLETED"),
                    totalCount = g.Count(),
                    Sla_Purchasing = g.Sum(d => d.Sla_Purchasing)
                })
                .ToList();

            foreach (var item in dataDeliveryStatus)
            {
                DeliveryStatusTable DeliveryStatusTable = new DeliveryStatusTable
                {
                    PoYearMonth = item.PoYearMonth,
                    OnProcessCount = item.OnProcessCount,
                    PartialCount = item.PartialCount,
                    CompletedCount = item.CompletedCount,
                    totalCount = item.totalCount,
                    Sla_Purchasing = item.Sla_Purchasing
                };

                dataList.Add(DeliveryStatusTable);
            }

            return dataList;
        }

        public static List<OtifDeliveryTable> GetDataOtifDelliveryForTable(List<OtifDeliveryChart> DataOtifDelivery)
        {
            List<OtifDeliveryTable> dataList = new List<OtifDeliveryTable>();

            var dataOtif = DataOtifDelivery
                .GroupBy(d => d.PoYearMonth)
                .Select(g => new
                {
                    PoYearMonth = g.Key,
                    GoodCount = g.FirstOrDefault(d => d.PerformanceVendor.Trim() == "GOOD")?.CountPerformanceVendor ?? 0,
                    MeetCount = g.FirstOrDefault(d => d.PerformanceVendor.Trim() == "MEET TARGET")?.CountPerformanceVendor ?? 0,
                    PoorCount = g.FirstOrDefault(d => d.PerformanceVendor.Trim() == "POOR")?.CountPerformanceVendor ?? 0
                })
                .ToList();

            foreach (var item in dataOtif)
            {
                OtifDeliveryTable otifTable = new OtifDeliveryTable
                {
                    PoYearMonth = item.PoYearMonth,
                    GoodCount = item.GoodCount,
                    MeetCount = item.MeetCount,
                    PoorCount = item.PoorCount,
                    totalCount = item.GoodCount + item.MeetCount + item.PoorCount
                };

                dataList.Add(otifTable);
            }

            return dataList;
        }


        public static string convertToUSD(string Amount)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var sqlQuery = @"SELECT [dbo].[Fn_ConvertToUsdByCurrency](@amountSend, @currencySend)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@amountSend", Amount),
                    new SqlParameter("@currencySend", "IDR")
                };

                var result = db.DbContext.Database.SqlQuery<decimal>(sqlQuery, parameters).SingleOrDefault();

                //return decima l.Parse(data);
                return result.ToString();
            }
        }

        public static string getSvpUserPuret(string userId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var sqlQuery = @"SELECT [dbo].[Fn_CheckIsSpvUserPuret](@userId)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@userId", userId)
                };

                var result = db.DbContext.Database.SqlQuery<string>(sqlQuery, parameters).SingleOrDefault();

                //return decima l.Parse(data);
                return result.ToString();
            }
        }

        public static MemoryStream DownloadToExcelFeedbackVendorPerformance(ParamSearchFeedbackPerformance model, string user)
        {
            try
            {
                // Create new Excel Sheet
                XSSFWorkbook workbookFeedbackPerformance = new XSSFWorkbook();
                ISheet sheetFeedbackPerformance = workbookFeedbackPerformance.CreateSheet();
                XSSFCellStyle cellStyle = (XSSFCellStyle)workbookFeedbackPerformance.CreateCellStyle();
                XSSFFont Font = (XSSFFont)workbookFeedbackPerformance.CreateFont();
                Font.FontName = "Arial";
                cellStyle.WrapText = false;
                cellStyle.Alignment = HorizontalAlignment.Center;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;
                //cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Medium;
                cellStyle.SetFont(Font);
                //Create a header row
                var font = workbookFeedbackPerformance.CreateFont();
                var headerRow = sheetFeedbackPerformance.CreateRow(0);

                string[] HeaderNames =
                {
                      "Vendor Name"
                    , "Nomor Surat"
                    , "Period"
                    , "PIC"
                    , "Total Item PO"
                    , "Total Item Good"
                    , "Total Item Poor"
                    , "Percentage Good"
                    , "Percentage Poor"
                    , "Feedback By"
                    , "Position"
                    , "Feedback Date"
                    , "Problem Root Caused"
                    , "Correcting Action"
                    , "Improvement Action Plan"
                    , "Improvement Timeplan"
                };

                for (var i = 0; i < HeaderNames.Length; i++)
                {
                    headerRow.CreateCell(i).SetCellValue(HeaderNames[i]);
                };

                for (var i = 0; i <= HeaderNames.Length; i++)
                {
                    if (i == 0 || i == 1)
                    {
                        sheetFeedbackPerformance.SetColumnWidth(i, 15 * 2 * 256);
                    }
                    else
                    {
                        sheetFeedbackPerformance.SetColumnWidth(i, 5 * 2 * 256);
                    }
                }

                int rowNumber = 1;
                //model.isExport = true;
                var data = Service.POST.Report.GetListFeedbackVendorPerformance(user, model);

                foreach (var item in data)
                {
                    var rowQuestion = sheetFeedbackPerformance.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.VendorName);
                    rowQuestion.CreateCell(1).SetCellValue(item.LetterNumber);
                    rowQuestion.CreateCell(2).SetCellValue(item.PeriodFrom);
                    rowQuestion.CreateCell(3).SetCellValue(item.Pic);
                    rowQuestion.CreateCell(4).SetCellValue(item.TotalItemPo);
                    rowQuestion.CreateCell(5).SetCellValue(item.TotalGood);
                    rowQuestion.CreateCell(6).SetCellValue(item.TotalPoor);
                    rowQuestion.CreateCell(7).SetCellValue(item.PercentageGood);
                    rowQuestion.CreateCell(8).SetCellValue(item.PercentagePoor);
                    rowQuestion.CreateCell(9).SetCellValue(item.FeedbackByName);
                    rowQuestion.CreateCell(10).SetCellValue(item.Position);
                    rowQuestion.CreateCell(11).SetCellValue(item.FeedbackDate);
                    rowQuestion.CreateCell(12).SetCellValue(item.ProblemRootCaused);
                    rowQuestion.CreateCell(13).SetCellValue(item.CorrectingAction);
                    rowQuestion.CreateCell(14).SetCellValue(item.ImprovementActionPlan);
                    rowQuestion.CreateCell(15).SetCellValue(item.ImprovementTimeplan);

                    rowNumber = rowNumber + 1;
                }

                MemoryStream output = new MemoryStream();
                workbookFeedbackPerformance.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookVendorPerformance.Write(output);
                return output;
            }
        }

        public static MemoryStream DownloadToExcelVendorPerformance(ParamSearchVendorPerformance model, string user)
        {
            try
            {
                //Create new Excel Sheet
                XSSFWorkbook workbookVendorPerformance = new XSSFWorkbook();
                ISheet sheetVendorPerformance = workbookVendorPerformance.CreateSheet();
                XSSFCellStyle cellStyle = (XSSFCellStyle)workbookVendorPerformance.CreateCellStyle();

                XSSFFont Font = (XSSFFont)workbookVendorPerformance.CreateFont();
                Font.FontHeightInPoints = (short)10;
                Font.FontName = "Arial";

                cellStyle.WrapText = false;
                cellStyle.Alignment = HorizontalAlignment.Center;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;
                //cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Medium;
                cellStyle.SetFont(Font);

                //Create a header row
                var font = workbookVendorPerformance.CreateFont();
                var headerRow = sheetVendorPerformance.CreateRow(0);
                var headerRow1 = sheetVendorPerformance.CreateRow(1);

                //Merge the cell for Header
                CellRangeAddress region = new CellRangeAddress(0, 1, 0, 0);
                sheetVendorPerformance.AddMergedRegion(region);
                CellRangeAddress region1 = new CellRangeAddress(0, 1, 1, 1);
                sheetVendorPerformance.AddMergedRegion(region1);
                CellRangeAddress region3 = new CellRangeAddress(0, 1, 2, 2);
                sheetVendorPerformance.AddMergedRegion(region3);
                CellRangeAddress region4 = new CellRangeAddress(0, 0, 3, 5);
                sheetVendorPerformance.AddMergedRegion(region4);
                CellRangeAddress region5 = new CellRangeAddress(0, 0, 6, 7);
                sheetVendorPerformance.AddMergedRegion(region5);
                CellRangeAddress region6 = new CellRangeAddress(0, 0, 8, 9);
                sheetVendorPerformance.AddMergedRegion(region6);
                CellRangeAddress region7 = new CellRangeAddress(0, 0, 10, 11);
                sheetVendorPerformance.AddMergedRegion(region7);
                CellRangeAddress region8 = new CellRangeAddress(0, 0, 12, 13);
                sheetVendorPerformance.AddMergedRegion(region8);
                CellRangeAddress region9 = new CellRangeAddress(0, 1, 14, 14);
                sheetVendorPerformance.AddMergedRegion(region9);

                headerRow.CreateCell(0).SetCellValue("Vendor Name");
                headerRow.CreateCell(1).SetCellValue("Total PO");
                headerRow.CreateCell(2).SetCellValue("Total Item PO");
                headerRow.CreateCell(3).SetCellValue("Total Performance");
                headerRow.CreateCell(6).SetCellValue("Total Days");
                headerRow.CreateCell(7).SetCellValue("Average Days of Delay");
                headerRow.CreateCell(8).SetCellValue("Average Days");
                headerRow.CreateCell(10).SetCellValue("Performance");
                headerRow.CreateCell(12).SetCellValue("Performance");
                headerRow.CreateCell(14).SetCellValue("Amount");

                headerRow1.CreateCell(3).SetCellValue("Good");
                headerRow1.CreateCell(4).SetCellValue("Meet");
                headerRow1.CreateCell(5).SetCellValue("Poor");
                headerRow1.CreateCell(6).SetCellValue("Good");
                headerRow1.CreateCell(7).SetCellValue("Poor");
                headerRow1.CreateCell(8).SetCellValue("Good");
                headerRow1.CreateCell(9).SetCellValue("Poor");
                headerRow1.CreateCell(10).SetCellValue("percentage(%)");
                headerRow1.CreateCell(11).SetCellValue("Good");
                headerRow1.CreateCell(12).SetCellValue("percentage(%)");
                headerRow1.CreateCell(13).SetCellValue("Poor");

                cellStyle.FillForegroundColor = IndexedColors.LightOrange.Index;
                cellStyle.FillPattern = FillPattern.SolidForeground;

                for (int c = 0; c < headerRow.Cells.Count; c++)
                {
                    headerRow.Cells[c].CellStyle = cellStyle;
                }
                for (int c = 0; c < headerRow1.Cells.Count; c++)
                {
                    headerRow1.Cells[c].CellStyle = cellStyle;
                }

                for (var i = 0; i <= 14; i++)
                {
                    if (i == 0 || i == 14)
                    {
                        sheetVendorPerformance.SetColumnWidth(i, 15 * 2 * 256);
                    }
                    else
                    {
                        sheetVendorPerformance.SetColumnWidth(i, 5 * 2 * 256);
                    }
                }

                int rowNumber = 2;
                model.isExport = true;
                var data = Service.POST.Report.GetListReportVendorPerformance(user, model);


                foreach (var item in data)
                {
                    var rowQuestion = sheetVendorPerformance.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.VendorName);
                    rowQuestion.CreateCell(1).SetCellValue(item.TotalOrder);
                    rowQuestion.CreateCell(2).SetCellValue(item.TotalPerformance);
                    rowQuestion.CreateCell(3).SetCellValue(item.TotalGood);
                    rowQuestion.CreateCell(4).SetCellValue(item.TotalMeet);
                    rowQuestion.CreateCell(5).SetCellValue(item.TotalPoor);
                    rowQuestion.CreateCell(6).SetCellValue(item.TotalAccelerate);
                    rowQuestion.CreateCell(7).SetCellValue(item.TotalDelay);
                    rowQuestion.CreateCell(8).SetCellValue(item.TotalAccelerate == 0 ? 0 : item.TotalAccelerate / item.TotalGood);
                    rowQuestion.CreateCell(9).SetCellValue(item.TotalDelay == 0 ? 0 : item.TotalDelay / item.TotalPoor);
                    rowQuestion.CreateCell(10).SetCellValue(((((double)item.TotalMeet + item.TotalGood) / item.TotalPerformance) * 100).ToString("0.00"));
                    rowQuestion.CreateCell(11).SetCellValue(item.Good);
                    rowQuestion.CreateCell(12).SetCellValue((((double)item.TotalPoor / item.TotalPerformance) * 100).ToString("0.00"));
                    rowQuestion.CreateCell(13).SetCellValue(item.Poor);
                    rowQuestion.CreateCell(14).SetCellValue(item.Amount == null ? "0" : FormatToQuotationRupiah(Int64.Parse(item.Amount)));
                    rowNumber = rowNumber + 1;
                }
                MemoryStream output = new MemoryStream();
                workbookVendorPerformance.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookVendorPerformance.Write(output);
                return output;
            }
        }

        public static string SentPerformance(string user, ReportVendorPerformanceModel model, string periodFrom, string periodTo, string category)
        {
            var _periodFrom = DateTime.ParseExact(periodFrom, Global.dateformatParam, null);
            var _periodTo = DateTime.ParseExact(periodTo, Global.dateformatParam, null);
            decimal percentagGood = (model.TotalGood + model.TotalMeet) == 0 ? 0 : (((decimal)model.TotalGood + (decimal)model.TotalMeet) / model.TotalPerformance) * 100;
            decimal percentagPoor = model.TotalPoor == 0 ? 0 : ((decimal)model.TotalPoor / model.TotalPerformance) * 100;
            var Id = InsertVendorPerformance(user, model, _periodFrom, _periodTo, percentagGood, percentagPoor, category);
            SentEmailNotifToVendor(Id);
            return Id.ToString();
        }

        public static int SentEmailNotifToVendor(int Id)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Id", Id));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(
                    @"exec [dbo].[SendEmailVendorPerformanceEvaluation]
                          @Id", parameters
                ).SingleOrDefault();

            }

            return 1;
        }

        public static int InsertVendorPerformance(string user, ReportVendorPerformanceModel model, DateTime _periodFrom, DateTime _periodTo, decimal percentagGood, decimal percentagPoor, string category)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorName", model.VendorName));
                parameterList.Add(new SqlParameter("@vendorId", model.VendorId));
                parameterList.Add(new SqlParameter("@letterNumber", ""));
                parameterList.Add(new SqlParameter("@pic", user));
                parameterList.Add(new SqlParameter("@totalItemPo", model.TotalPerformance));
                parameterList.Add(new SqlParameter("@totalGood", model.TotalGood));
                parameterList.Add(new SqlParameter("@totalMeet", model.TotalMeet));
                parameterList.Add(new SqlParameter("@totalPoor", model.TotalPoor));
                parameterList.Add(new SqlParameter("@percentagGood", Math.Round(percentagGood, 2).ToString() + '%'));
                parameterList.Add(new SqlParameter("@percentagPoor", Math.Round(percentagPoor, 2).ToString() + '%'));
                parameterList.Add(new SqlParameter("@periodFrom", _periodFrom));
                parameterList.Add(new SqlParameter("@periodTo", _periodTo));
                parameterList.Add(new SqlParameter("@category", category));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(
                    @"exec [dbo].[SP_SaveVendorPerformance_INSERT]
                          @vendorName
                        , @vendorId
                        , @letterNumber                        
                        , @pic                        
                        , @totalItemPo                        
                        , @totalGood                            
                        , @totalMeet                        
                        , @totalPoor
                        , @percentagGood                        
                        , @percentagPoor
                        , @periodFrom
                        , @periodTo
                        , @category", parameters
                ).SingleOrDefault();


                return data;
            }
        }

        public static List<FeedbackFromVendorModel> GetFeedbackFromVendorByVendorId(string VendorId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@VendorId", VendorId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<FeedbackFromVendorModel>(@"exec [dbo].[SP_FeedbackPerformanceFromVendorById_GET]
                	@VendorId		                  			  
                ", parameters).ToList();

                return data;
            }
        }

        public static string FormatToQuotationRupiah(Int64 Number)
        {
            string formattedNumber = Number.ToString("N0");

            formattedNumber = formattedNumber.Replace(",", ".");

            return formattedNumber;
        }

        public static void WordtoPDF()
        {

        }

        public static int IsTaskVendor(string user, int id)
        {
            var isTask = 0;

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user));
                parameterList.Add(new SqlParameter("@id", id));
                SqlParameter[] parameters = parameterList.ToArray();

                isTask = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_CheckIsVendorTask]
                	  @user
                    , @id
                ", parameters).FirstOrDefault();
            }
            return isTask;
        }

        public static FeedbackFromVendorModel GetDetailPerformance(int id)
        {
            var userLogin = SiteConfiguration.UserName;
            FeedbackFromVendorModel data = new FeedbackFromVendorModel();
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Id", id));
                SqlParameter[] parameters = parameterList.ToArray();

                data = db.DbContext.Database.SqlQuery<FeedbackFromVendorModel>(@"exec [dbo].[SP_FeedbackPerformanceById_GET]
                	@Id		                  			  
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static FeedbackFromVendorModel SaveFeedbackFromVendor(FeedbackFromVendorModel item, string user)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", item.Id));
                parameterList.Add(new SqlParameter("@feedbackByName", item.FeedbackByName ?? ""));
                parameterList.Add(new SqlParameter("@position", item.Position ?? ""));
                parameterList.Add(new SqlParameter("@problemRootCaused", item.ProblemRootCaused ?? ""));
                parameterList.Add(new SqlParameter("@correctingAction", item.CorrectingAction ?? ""));
                parameterList.Add(new SqlParameter("@improvementActionPlan", item.ImprovementActionPlan ?? ""));
                parameterList.Add(new SqlParameter("@improvementTimeplan", item.ImprovementTimeplan ?? ""));
                //parameterList.Add(new SqlParameter("@feedbackDate", item.FeedbackDate ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var dataq = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_FeedbackPerformanceFromVendor_UPDATE]
                	  @id	
                    , @feedbackByName	                    
                    , @position	
                    , @problemRootCaused
                    , @correctingAction
                    , @improvementActionPlan
                    , @improvementTimeplan
                ", parameters).FirstOrDefault();

                return GetDetailPerformance(item.Id);
            }
        }

        #endregion
        #region Progress Report new
        public static List<AdvanceSearchModel> GetListAdvanceSearch(SearchAdvance param)
        {
            if (param.startDeliveryDate != null) param.startDeliveryDate = DateTime.ParseExact(param.startDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.endDeliveryDate != null) param.endDeliveryDate = DateTime.ParseExact(param.endDeliveryDate, Global.dateformatParam, null).ToString();
            if (param.startPODate != null) param.startPODate = DateTime.ParseExact(param.startPODate, Global.dateformatParam, null).ToString();
            if (param.endPODate != null) param.endPODate = DateTime.ParseExact(param.endPODate, Global.dateformatParam, null).ToString();


            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@statusPO", param.statusPO ?? ""));
                parameterList.Add(new SqlParameter("@startPODate", param.startPODate ?? ""));
                parameterList.Add(new SqlParameter("@endPODate", param.endPODate ?? ""));
                parameterList.Add(new SqlParameter("@branch", param.branch ?? ""));
                parameterList.Add(new SqlParameter("@supplier", param.supplier ?? ""));
                parameterList.Add(new SqlParameter("@userPIC", param.userPIC ?? ""));
                parameterList.Add(new SqlParameter("@startDeliveryDate", param.startDeliveryDate ?? ""));
                parameterList.Add(new SqlParameter("@endDeliveryDate", param.endDeliveryDate ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<AdvanceSearchModel>(@"exec [dbo].[SP_AdvanceSearch_LIST]
	                @statusPO		   
                  , @startPODate	   
                  , @endPODate		   
                  , @branch			   
                  , @supplier		   
                  , @userPIC		   
                  , @startDeliveryDate 
                  , @endDeliveryDate                   
                ", parameters).ToList();
                return data;
            }
        }

        #endregion

        #region Payment Progress Report
        public static List<PaymentProgressReportModel> GetListPaymentProgressReportNew(string userLogin, SearchPaymentProgress param)
        {
            if (param.InvoiceDateStart != null) param.InvoiceDateStart = DateTime.ParseExact(param.InvoiceDateStart, Global.dateformatParam, null).ToString();
            if (param.InvoiceDateEnd != null) param.InvoiceDateEnd = DateTime.ParseExact(param.InvoiceDateEnd, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleStart != null) param.PaymentScheduleStart = DateTime.ParseExact(param.PaymentScheduleStart, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleEnd != null) param.PaymentScheduleEnd = DateTime.ParseExact(param.PaymentScheduleEnd, Global.dateformatParam, null).ToString();



            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", userLogin));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", param.InvoiceDateStart ?? ""));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", param.InvoiceDateEnd ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", param.PaymentScheduleStart ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", param.PaymentScheduleEnd ?? ""));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", param.InvoiceNo ?? ""));
                parameterList.Add(new SqlParameter("@ClearingNumber", param.ClearingNumber ?? ""));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus ?? ""));
                parameterList.Add(new SqlParameter("@PONumber", param.PoNo ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", "0"));
                // parameterList.Add(new SqlParameter("@isClearing", "0"));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));
                
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PaymentProgressReportModel>(@"exec [dbo].[SP_GetPaymentProgressReportNew]
                  @user 
	              ,@InvoiceDateFrom	
                  , @InvoiceDateTo	  
                  , @PaymentScheduleFrom	 
                  , @PaymentScheduleTo	  
                  , @VendorInvoiceNumber
				  , @PONumber
                  , @ClearingNumber	   
                  , @invoiceStatus		
                  , @sort	
	              , @order	
	              , @skip
	              , @take					
	              , @isTotal
	              , @isExport
                ", parameters).ToList();
                return data;
            }
        }
        public static PaymentTotal GetTotalRowPaymentProgressReportNew(string userLogin, SearchPaymentProgress param)
        {
            if (param.InvoiceDateStart != null) param.InvoiceDateStart = DateTime.ParseExact(param.InvoiceDateStart, Global.dateformatParam, null).ToString();
            if (param.InvoiceDateEnd != null) param.InvoiceDateEnd = DateTime.ParseExact(param.InvoiceDateEnd, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleStart != null) param.PaymentScheduleStart = DateTime.ParseExact(param.PaymentScheduleStart, Global.dateformatParam, null).ToString();
            if (param.PaymentScheduleEnd != null) param.PaymentScheduleEnd = DateTime.ParseExact(param.PaymentScheduleEnd, Global.dateformatParam, null).ToString();



            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", userLogin));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", param.InvoiceDateStart ?? ""));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", param.InvoiceDateEnd ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", param.PaymentScheduleStart ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", param.PaymentScheduleEnd ?? ""));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", param.InvoiceNo ?? ""));
                parameterList.Add(new SqlParameter("@ClearingNumber", param.ClearingNumber ?? ""));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus ?? ""));
                parameterList.Add(new SqlParameter("@PONumber", param.PoNo ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", 1));
                // parameterList.Add(new SqlParameter("@isClearing", 0));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PaymentTotal>(@"exec [dbo].[SP_GetPaymentProgressReportNew]
                  @user 
	              ,@InvoiceDateFrom	
                  , @InvoiceDateTo	  
                  , @PaymentScheduleFrom	 
                  , @PaymentScheduleTo	  
                  , @VendorInvoiceNumber
				  , @PONumber
                  , @ClearingNumber	   
                  , @invoiceStatus		
                  , @Sort	
	              , @Order	
	              , @Skip
	              , @Take					
	              , @IsTotal
	              , @IsExport
                ", parameters).FirstOrDefault();
                return data;
            }
        }

        public static async Task<List<PaymentProgressReportModel>> GetListPaymentProgressReportNewAsync(string userLogin, SearchPaymentProgress param)
        {
            DateTime tempDate;

            if (!string.IsNullOrEmpty(param.InvoiceDateStart) &&
                DateTime.TryParseExact(param.InvoiceDateStart, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
            {
                param.InvoiceDateStart = tempDate.ToString("yyyy-MM-dd");
            }

            if (!string.IsNullOrEmpty(param.InvoiceDateEnd) &&
                DateTime.TryParseExact(param.InvoiceDateEnd, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
            {
                param.InvoiceDateEnd = tempDate.ToString("yyyy-MM-dd");
            }

            if (param.PaymentScheduleStart != null) param.PaymentScheduleStart = DateTime.ParseExact(param.PaymentScheduleStart, Global.dateformatParam, null).ToString("yyyy-MM-dd");
            if (param.PaymentScheduleEnd != null) param.PaymentScheduleEnd = DateTime.ParseExact(param.PaymentScheduleEnd, Global.dateformatParam, null).ToString("yyyy-MM-dd");



            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", userLogin));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", param.InvoiceDateStart ?? ""));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", param.InvoiceDateEnd ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", param.PaymentScheduleStart ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", param.PaymentScheduleEnd ?? ""));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", param.InvoiceNo ?? ""));
                parameterList.Add(new SqlParameter("@ClearingNumber", param.ClearingNumber ?? ""));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus ?? ""));
                parameterList.Add(new SqlParameter("@PONumber", param.PoNo ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", "0"));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = await db.DbContext.Database.SqlQuery<PaymentProgressReportModel>(@"exec [dbo].[SP_GetPaymentProgressReportNew1]
                  @user 
	              ,@InvoiceDateFrom	
                  , @InvoiceDateTo	  
                  , @PaymentScheduleFrom	 
                  , @PaymentScheduleTo	  
                  , @VendorInvoiceNumber
				  , @PONumber
                  , @ClearingNumber	   
                  , @invoiceStatus		
                  , @sort	
	              , @order	
	              , @skip
	              , @take					
	              , @isTotal	
	              , @isExport
                ", parameters).ToListAsync();
                return data;
            }
        }
        public static async Task<PaymentTotal> GetTotalRowPaymentProgressReportNewAsync(string userLogin, SearchPaymentProgress param)
        { 
            DateTime tempDate;

            if (!string.IsNullOrEmpty(param.InvoiceDateStart) &&
                DateTime.TryParseExact(param.InvoiceDateStart, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
            {
                param.InvoiceDateStart = tempDate.ToString("yyyy-MM-dd");
            }

            if (!string.IsNullOrEmpty(param.InvoiceDateEnd) &&
                DateTime.TryParseExact(param.InvoiceDateEnd, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate))
            {
                param.InvoiceDateEnd = tempDate.ToString("yyyy-MM-dd");
            }

            if (param.PaymentScheduleStart != null) param.PaymentScheduleStart = DateTime.ParseExact(param.PaymentScheduleStart, Global.dateformatParam, null).ToString("yyyy-MM-dd");
            if (param.PaymentScheduleEnd != null) param.PaymentScheduleEnd = DateTime.ParseExact(param.PaymentScheduleEnd, Global.dateformatParam, null).ToString("yyyy-MM-dd");


            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", userLogin));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", param.InvoiceDateStart ?? ""));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", param.InvoiceDateEnd ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", param.PaymentScheduleStart ?? ""));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", param.PaymentScheduleEnd ?? ""));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", param.InvoiceNo ?? ""));
                parameterList.Add(new SqlParameter("@ClearingNumber", param.ClearingNumber ?? ""));
                parameterList.Add(new SqlParameter("@invoiceStatus", param.invoiceStatus ?? ""));
                parameterList.Add(new SqlParameter("@PONumber", param.PoNo ?? ""));
                parameterList.Add(new SqlParameter("@skip", param.offset));
                parameterList.Add(new SqlParameter("@take", param.limit == 0 ? 10 : param.limit));
                parameterList.Add(new SqlParameter("@isExport", param.isExport ? 1 : 0));
                parameterList.Add(new SqlParameter("@isTotal", 1));
                parameterList.Add(new SqlParameter("@order", param.order ?? "DESC"));
                parameterList.Add(new SqlParameter("@sort", param.sort ?? "PO_Date"));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = await db.DbContext.Database.SqlQuery<PaymentTotal>(@"exec [dbo].[SP_GetPaymentProgressReportTotalNew1]
                  @user 
	              ,@InvoiceDateFrom	
                  , @InvoiceDateTo	  
                  , @PaymentScheduleFrom	 
                  , @PaymentScheduleTo	  
                  , @VendorInvoiceNumber
				  , @PONumber
                  , @ClearingNumber	   
                  , @invoiceStatus		
                  , @Sort	
	              , @Order	
	              , @Skip
	              , @Take					
	              , @IsTotal
	              , @IsExport
                ", parameters).FirstOrDefaultAsync();
                return data;
            }
        }
        
        private static List<PaymentProgressReportModel> GetListPaymentProgressReportExport(
           string userID,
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

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@UserID", userID));
                parameterList.Add(new SqlParameter("@InvoiceDateFrom", invoiceDateFrom));
                parameterList.Add(new SqlParameter("@InvoiceDateTo", invoiceDateTo));
                parameterList.Add(new SqlParameter("@VendorInvoiceNumber", vendorInvoiceNumber));
                parameterList.Add(new SqlParameter("@PONumber", poNumber));
                parameterList.Add(new SqlParameter("@ClearingNumber", clearingNumber));
                parameterList.Add(new SqlParameter("@PaymentScheduleFrom", paymentScheduleFrom));
                parameterList.Add(new SqlParameter("@PaymentScheduleTo", paymentScheduleTo));
                parameterList.Add(new SqlParameter("@InvoiceStatus", invoiceStatus));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PaymentProgressReportModel>(@"
                    exec [dbo].[SP_GetPaymentProgressReport]
	                   @UserID
                      ,@InvoiceDateFrom
                      ,@InvoiceDateTo
                      ,@VendorInvoiceNumber   
                      ,@PONumber
                      ,@ClearingNumber
                      ,@PaymentScheduleFrom
                      ,@PaymentScheduleTo
                      ,@InvoiceStatus
                      ,''
                      ,''
                      ,0	   
                      ,0	   
                      ,0
                      ,1
                ", parameters).ToList();

                return data;
            }
        }
        
        private static async Task<List<PaymentProgressReportModel>> GetListPaymentProgressReportExportAsync(
           string userID,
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

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var parameterList = new List<SqlParameter>
                {
                    new SqlParameter("@UserID", userID),
                    new SqlParameter("@InvoiceDateFrom", invoiceDateFrom),
                    new SqlParameter("@InvoiceDateTo", invoiceDateTo),
                    new SqlParameter("@VendorInvoiceNumber", vendorInvoiceNumber),
                    new SqlParameter("@PONumber", poNumber),
                    new SqlParameter("@ClearingNumber", clearingNumber),
                    new SqlParameter("@PaymentScheduleFrom", paymentScheduleFrom),
                    new SqlParameter("@PaymentScheduleTo", paymentScheduleTo),
                    new SqlParameter("@InvoiceStatus", invoiceStatus),
                };

                var parameters = parameterList.ToArray();

                var data = await db.DbContext.Database.SqlQuery<PaymentProgressReportModel>(@"
                    exec [dbo].[SP_GetPaymentProgressReportNew1]
	                   @UserID
                      ,@InvoiceDateFrom
                      ,@InvoiceDateTo
                      ,@VendorInvoiceNumber   
                      ,@PONumber
                      ,@ClearingNumber
                      ,@PaymentScheduleFrom
                      ,@PaymentScheduleTo
                      ,@InvoiceStatus
                      ,''
                      ,''
                      ,0	   
                      ,0	   
                      ,0
                      ,1
                ", parameters).ToListAsync();

                return data;
            }
        }

        public static MemoryStream GeneratePaymentProgressReportExcel(
             string userID,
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
            XSSFWorkbook workbook = new XSSFWorkbook();

            ISheet sheet = workbook.CreateSheet("Payment Progress Report");

            ICellStyle dateCellStyle = workbook.CreateCellStyle();
            short dateFormat = workbook.CreateDataFormat().GetFormat("yyyy-MM-dd");
            dateCellStyle.DataFormat = dateFormat;

            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("Vendor ID");
            headerRow.CreateCell(1).SetCellValue("Vendor Name");
            headerRow.CreateCell(2).SetCellValue("PO Number");
            headerRow.CreateCell(3).SetCellValue("Invoice Date");
            headerRow.CreateCell(4).SetCellValue("Invoice Number");
            headerRow.CreateCell(5).SetCellValue("Currency");
            headerRow.CreateCell(6).SetCellValue("Amount");
            headerRow.CreateCell(7).SetCellValue("Invoice Upload Date");
            headerRow.CreateCell(8).SetCellValue("File Name Invoice");
            headerRow.CreateCell(9).SetCellValue("SAP Document Number");
            headerRow.CreateCell(10).SetCellValue("Actual Posting Date");
            headerRow.CreateCell(11).SetCellValue("Period");
            headerRow.CreateCell(12).SetCellValue("Estimate Payment Due");
            headerRow.CreateCell(13).SetCellValue("Clearing Number");
            headerRow.CreateCell(14).SetCellValue("Actual Clearing Date");
            headerRow.CreateCell(15).SetCellValue("Invoice Status");
            headerRow.CreateCell(16).SetCellValue("Remark");

            var reportData = Service.POST.Report.GetListPaymentProgressReportExport(
                userID,
                invoiceDateFrom,
                invoiceDateTo,
                vendorInvoiceNumber,
                poNumber,
                clearingNumber,
                paymentScheduleFrom,
                paymentScheduleTo,
                invoiceStatus
            ).ToList();

            for (int i = 0; i < reportData.Count; i++)
            {
                IRow row = sheet.CreateRow(i + 1);

                row.CreateCell(0).SetCellValue(reportData[i].VendorID ?? "-");
                row.CreateCell(1).SetCellValue(reportData[i].VendorName ?? "-");
                row.CreateCell(2).SetCellValue(reportData[i].PONumber ?? "-");
                row.CreateCell(3).SetCellValue(reportData[i].InvoiceDate ?? "-");
                row.CreateCell(4).SetCellValue(reportData[i].VendorInvoiceNumber ?? "-");
                row.CreateCell(5).SetCellValue(reportData[i].Currency ?? "-");
                row.CreateCell(6).SetCellValue(reportData[i].Amount?.ToString() ?? "-");
                row.CreateCell(7).SetCellValue(reportData[i].InvoiceUploadDate ?? "-");
                row.CreateCell(8).SetCellValue(reportData[i].InvoiceFileName ?? "-");
                row.CreateCell(9).SetCellValue(reportData[i].SAPDocumentNumber ?? "-");
                row.CreateCell(10).SetCellValue(reportData[i].ActualPostingDate ?? "-");
                row.CreateCell(11).SetCellValue(reportData[i].Period ?? "-");
                row.CreateCell(12).SetCellValue(reportData[i].EstimatePaymentDue ?? "-");
                row.CreateCell(13).SetCellValue(reportData[i].ClearingNumber ?? "-");
                row.CreateCell(14).SetCellValue(reportData[i].ClearingDate ?? "-");
                row.CreateCell(15).SetCellValue(reportData[i].InvoiceStatus ?? "-");
                row.CreateCell(16).SetCellValue(reportData[i].Remark ?? "-");
            }

            var ms = new MemoryStream();
            workbook.Write(ms);

            return ms;
        }

        public static async Task<MemoryStream> GeneratePaymentProgressReportExcelAsync(
             string userID,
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
            XSSFWorkbook workbook = new XSSFWorkbook();

            ISheet sheet = workbook.CreateSheet("Payment Progress Report");

            ICellStyle dateCellStyle = workbook.CreateCellStyle();
            short dateFormat = workbook.CreateDataFormat().GetFormat("yyyy-MM-dd");
            dateCellStyle.DataFormat = dateFormat;

            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("Vendor ID");
            headerRow.CreateCell(1).SetCellValue("Vendor Name");
            headerRow.CreateCell(2).SetCellValue("PO Number");
            headerRow.CreateCell(3).SetCellValue("Invoice Date");
            headerRow.CreateCell(4).SetCellValue("Invoice Number");
            headerRow.CreateCell(5).SetCellValue("Currency");
            headerRow.CreateCell(6).SetCellValue("Amount");
            headerRow.CreateCell(7).SetCellValue("SAP Document Number");
            headerRow.CreateCell(8).SetCellValue("Actual Posting Date");
            headerRow.CreateCell(9).SetCellValue("Period");
            headerRow.CreateCell(10).SetCellValue("Clearing Number");
            headerRow.CreateCell(11).SetCellValue("Actual Clearing Date");
            headerRow.CreateCell(12).SetCellValue("Invoice Status");
            headerRow.CreateCell(13).SetCellValue("Remark");

            var reportData = await Service.POST.Report.GetListPaymentProgressReportExportAsync(
                userID,
                invoiceDateFrom,
                invoiceDateTo,
                vendorInvoiceNumber,
                poNumber,
                clearingNumber,
                paymentScheduleFrom,
                paymentScheduleTo,
                invoiceStatus
            );

            for (int i = 0; i < reportData.Count; i++)
            {
                IRow row = sheet.CreateRow(i + 1);

                row.CreateCell(0).SetCellValue(reportData[i].VendorID ?? "-");
                row.CreateCell(1).SetCellValue(reportData[i].VendorName ?? "-");
                row.CreateCell(2).SetCellValue(reportData[i].PONumber ?? "-");
                row.CreateCell(3).SetCellValue(reportData[i].InvoiceDate ?? "-");
                row.CreateCell(4).SetCellValue(reportData[i].VendorInvoiceNumber ?? "-");
                row.CreateCell(5).SetCellValue(reportData[i].Currency ?? "-");
                row.CreateCell(6).SetCellValue(reportData[i].Amount?.ToString() ?? "-");
                row.CreateCell(7).SetCellValue(reportData[i].SAPDocumentNumber ?? "-");
                row.CreateCell(8).SetCellValue(reportData[i].ActualPostingDate ?? "-");
                row.CreateCell(9).SetCellValue(reportData[i].Period ?? "-");
                row.CreateCell(10).SetCellValue(reportData[i].ClearingNumber ?? "-");
                row.CreateCell(11).SetCellValue(reportData[i].ClearingDate ?? "-");
                row.CreateCell(12).SetCellValue(reportData[i].InvoiceStatus ?? "-");
                row.CreateCell(13).SetCellValue(reportData[i].Remark ?? "-");
            }

            var ms = new MemoryStream();
            workbook.Write(ms);

            return ms;
        }

        #endregion

    }
}
