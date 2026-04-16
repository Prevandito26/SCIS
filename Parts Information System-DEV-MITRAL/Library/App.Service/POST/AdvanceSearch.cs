using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using App.Data.Domain.POST;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Web;

namespace App.Service.POST
{
    public static class AdvanceSearh
    {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();
        public readonly static XSSFWorkbook workbookSLA = new XSSFWorkbook();
        public readonly static XSSFWorkbook workbookGR = new XSSFWorkbook();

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

        public static IRow CreateHeaderRowSla(ISheet sheet)
        {
            var headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("NPWP");
            headerRow.CreateCell(1).SetCellValue("MAP");
            headerRow.CreateCell(2).SetCellValue("KJS");
            headerRow.CreateCell(3).SetCellValue("MasaPajak");
            headerRow.CreateCell(4).SetCellValue("MasaPajak2");
            headerRow.CreateCell(4).SetCellValue("TahunPajak");
            headerRow.CreateCell(4).SetCellValue("Amount");

            return headerRow;
        }

        public static ICell SetCellStyleSla(ICell Cell, string Value, ICellStyle CellStyle)
        {
            CellStyle.BorderLeft = BorderStyle.Medium;
            CellStyle.BorderTop = BorderStyle.Medium;
            CellStyle.BorderRight = BorderStyle.Medium;
            CellStyle.BorderBottom = BorderStyle.Medium;
            Cell.SetCellValue(Value);
            Cell.CellStyle = CellStyle;
            return Cell;
        }

        public static MemoryStream DownloadToExcelSla(SearchReport model, string user)
        {
            try
            {
                //Create new Excel Sheet
                XSSFWorkbook workbookSLA = new XSSFWorkbook();
                ISheet sheetSLA = workbookSLA.CreateSheet();

                //Create a header row
                var font = workbookSLA.CreateFont();
                var headerRow = sheetSLA.CreateRow(0);

                string[] HeaderNames =
                    {
                    "PR Date Approval"
                    ,"PR Number"
                    ,"PR line item"
                    ,"PR Date"
                    ,"PR Creator"
                    ,"Ordering By"
                    ,"PO Creator"
                    ,"Request Date"
                    ,"PO No"
                    ,"PO Type"
                    ,"Tracking No"
                    ,"PO Date"
                    ,"Vendor"
                    ,"PO Line Item"
                    ,"Item Desc"
                    ,"Line Amount"
                    ,"Qty PO"
                    ,"Qty Done"
                    ,"Qty Outstanding"
                    ,"Deletion Indicator"
                    ,"Promise Date"
                    ,"PO Confirm Date"
                    ,"Plant"
                    ,"ETD"
                    ,"ATD"
                    ,"ETA"
                    ,"ATA"
                    ,"PO Status"
                    ,"Delivery Aging"
                    ,"Delivery Performance Vendor"
                    ,"Currency"
                    ,"PO Amount"
                    ,"Amount Penalty"
                    ,"GR/SA Number"
                    ,"GR/SA Posting Date"
                    ,"GR/SA Document Date"
                    ,"GR/SA Amount"
                    ,"WBS Element"
                    ,"Invoice Upload Date (Vendor)"
                    ,"Invoice Posting No"
                    ,"Invoice Nomor By Vendor"
                    ,"Invoice Approval Date"
                    ,"Invoice Posting Date"
                    ,"Invoice Date"
                    ,"Invoice Clearing No"
                    ,"Invoice Clearing Date"
                    ,"SLA Purchasing"
                    ,"SLA Confirmation"
                    ,"SLA Processing"
                    ,"SLA Delivering"
                    ,"SLA Bast"
                    ,"SLA GR"
                    ,"SLA Invoice Submit"
                    ,"SLA Invoice Posted"
                    ,"SLA Invoice Paid"
                    };

                for (var i = 0; i < HeaderNames.Length; i++)
                {
                    headerRow.CreateCell(i).SetCellValue(HeaderNames[i]);
                };


                for (var i = 0; i <= 49; i++)
                {
                    sheetSLA.AutoSizeColumn(i);
                }

                int rowNumber = 1;
                model.isExport = true;
                var data = Service.POST.Report.GetListReportSla(user, model);

                foreach (var item in data)
                {
                    var rowQuestion = sheetSLA.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.PrDateApproval);
                    rowQuestion.CreateCell(1).SetCellValue(item.PR_Number);
                    rowQuestion.CreateCell(2).SetCellValue(item.PR_lineitem);
                    //if (item.PR_Date.HasValue)
                    rowQuestion.CreateCell(3).SetCellValue(item.PR_Date == null ? "" : item.PR_Date.ToString());
                    rowQuestion.CreateCell(4).SetCellValue(item.PR_Creator);
                    rowQuestion.CreateCell(5).SetCellValue(item.OrderingBy);
                    rowQuestion.CreateCell(6).SetCellValue(item.POCreator);
                    rowQuestion.CreateCell(7).SetCellValue(item.RequestDate == null ? "" : item.RequestDate.ToString());
                    //if (item.RequestDate.HasValue)
                    //    rowQuestion.CreateCell(7).SetCellValue(item.RequestDate.ToString());
                    rowQuestion.CreateCell(8).SetCellValue(item.PO_Number);
                    rowQuestion.CreateCell(9).SetCellValue(item.PoTypeDesc);
                    rowQuestion.CreateCell(10).SetCellValue(item.TrackingNo);
                    //if (item.PO_Date.HasValue)
                    //    rowQuestion.CreateCell(11).SetCellValue(item.PO_Date.ToString());
                    rowQuestion.CreateCell(11).SetCellValue(item.PO_Date == null ? "" : item.PO_Date.ToString());
                    rowQuestion.CreateCell(12).SetCellValue(item.VendorName);
                    rowQuestion.CreateCell(13).SetCellValue(item.PO_lineitem);
                    rowQuestion.CreateCell(14).SetCellValue(item.ItemDescription);
                    rowQuestion.CreateCell(15).SetCellValue(item.LineItemAmount);
                    rowQuestion.CreateCell(16).SetCellValue(item.QtyPO);
                    rowQuestion.CreateCell(17).SetCellValue(item.QtyDone);
                    rowQuestion.CreateCell(18).SetCellValue(item.QtyOutstanding);
                    rowQuestion.CreateCell(19).SetCellValue(item.DeletionIndicator);
                    rowQuestion.CreateCell(20).SetCellValue(item.PromiseDate.ToString());
                    //if (item.PO_ConfirmDate.HasValue)
                    //    rowQuestion.CreateCell(21).SetCellValue(item.PO_ConfirmDate.ToString());
                    rowQuestion.CreateCell(21).SetCellValue(item.PO_ConfirmDate == null ? "" : item.PO_ConfirmDate.ToString());
                    rowQuestion.CreateCell(22).SetCellValue(item.Plant);
                    rowQuestion.CreateCell(23).SetCellValue(item.ETD);
                    rowQuestion.CreateCell(24).SetCellValue(item.ATD);
                    rowQuestion.CreateCell(25).SetCellValue(item.ETA);
                    rowQuestion.CreateCell(26).SetCellValue(item.ATA);
                    rowQuestion.CreateCell(27).SetCellValue(item.PO_Status);
                    rowQuestion.CreateCell(28).SetCellValue(item.SLA);
                    rowQuestion.CreateCell(29).SetCellValue(item.PerformanceVendor);
                    rowQuestion.CreateCell(30).SetCellValue(item.PoAmountCurrency);
                    rowQuestion.CreateCell(31).SetCellValue(item.PoAmount);
                    rowQuestion.CreateCell(32).SetCellValue(item.AmountPenalty);
                    rowQuestion.CreateCell(33).SetCellValue(item.SA_Number);
                    rowQuestion.CreateCell(34).SetCellValue(item.SA_PostingDate);
                    rowQuestion.CreateCell(35).SetCellValue(item.SA_DocumentDate);
                    rowQuestion.CreateCell(36).SetCellValue(item.SA_Amount);
                    rowQuestion.CreateCell(37).SetCellValue(item.WbsElement);
                    rowQuestion.CreateCell(38).SetCellValue(item.InvoiceUploadDate == null ? "" : item.InvoiceUploadDate.ToString());
                    //if (item.InvoiceUploadDate.HasValue)
                    //    rowQuestion.CreateCell(38).SetCellValue(item.InvoiceUploadDate.ToString());
                    rowQuestion.CreateCell(39).SetCellValue(item.Invoice_Number);
                    rowQuestion.CreateCell(40).SetCellValue(item.InvoiceNoVendor);
                    rowQuestion.CreateCell(41).SetCellValue(item.InvoiceApprovalDate);
                    //if (item.Invoice_PostingDate.HasValue)
                    rowQuestion.CreateCell(42).SetCellValue(item.Invoice_PostingDate == null ? "" : item.Invoice_PostingDate.ToString());
                    //if (item.Invoice_Date.HasValue)
                    rowQuestion.CreateCell(43).SetCellValue(item.Invoice_Date == null ? "" : item.Invoice_Date.ToString());
                    rowQuestion.CreateCell(44).SetCellValue(item.InvoiceClearingNo);
                    rowQuestion.CreateCell(45).SetCellValue(item.InvoiceClearingDate);
                    rowQuestion.CreateCell(46).SetCellValue(item.SlaPurchasing);
                    rowQuestion.CreateCell(47).SetCellValue(item.SlaConfirmation);
                    rowQuestion.CreateCell(48).SetCellValue(item.SlaProcessing);
                    rowQuestion.CreateCell(49).SetCellValue(item.SlaDelivering);
                    rowQuestion.CreateCell(50).SetCellValue(item.SlaBast);
                    rowQuestion.CreateCell(51).SetCellValue(item.SlaGR);
                    rowQuestion.CreateCell(52).SetCellValue(item.SlaInvoiceSubmit);
                    rowQuestion.CreateCell(53).SetCellValue(item.SlaInvoicePosted);
                    rowQuestion.CreateCell(54).SetCellValue(item.SlaInvoicePaid);

                    rowNumber = rowNumber + 1;

                }
                MemoryStream output = new MemoryStream();
                workbookSLA.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookSLA.Write(output);
                return output;
            }
        }

        public static MemoryStream DownloadToExcelPayment(SearchPaymentProgress model, string user)
        {
            try
            {
                //Create new Excel Sheet
                XSSFWorkbook workbookSLA = new XSSFWorkbook();
                ISheet sheetSLA = workbookSLA.CreateSheet();

                //Create a header row
                var font = workbookSLA.CreateFont();
                var headerRow = sheetSLA.CreateRow(0);

                string[] HeaderNames =
                    {
                    "Vendor ID"
                    ,"Vendor Name"
                    ,"PO Number"
                    ,"Invoice Date"
                    ,"Invoice Number"
                    ,"Currency"
                    ,"Amount"
                    ,"Invoice Upload Date"
                    ,"File Name Invoice"
                    ,"SAP Document Number"
                    ,"Actual Posting Date"
                    ,"Period"
                    ,"Estimate Payment Due"
                    ,"Clearing Number"
                    ,"Actual Clearing Date"
                    ,"Invoice Status"
                    ,"Remark"
                    
                    };

                for (var i = 0; i < HeaderNames.Length; i++)
                {
                    headerRow.CreateCell(i).SetCellValue(HeaderNames[i]);
                };


                for (var i = 0; i <= 49; i++)
                {
                    sheetSLA.AutoSizeColumn(i);
                }

                int rowNumber = 1;
                model.isExport = true;
                var data = Service.POST.Report.GetListReportPayment(user, model);

                foreach (var item in data)
                {
                    var rowQuestion = sheetSLA.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.VendorID);
                    rowQuestion.CreateCell(1).SetCellValue(item.VendorName);
                    rowQuestion.CreateCell(2).SetCellValue(item.PONumber);                  
                    rowQuestion.CreateCell(3).SetCellValue(item.InvoiceDate == null ? "" : item.InvoiceDate.ToString());
                    rowQuestion.CreateCell(4).SetCellValue(item.VendorInvoiceNumber);
                    rowQuestion.CreateCell(5).SetCellValue(item.Currency);
                    rowQuestion.CreateCell(6).SetCellValue(item.Amount.ToString());
                    rowQuestion.CreateCell(7).SetCellValue(item.InvoiceUploadDate == null ? "" : item.InvoiceUploadDate.ToString());                    
                    rowQuestion.CreateCell(8).SetCellValue(item.InvoiceFileName);
                    rowQuestion.CreateCell(9).SetCellValue(item.SAPDocumentNumber);
                    rowQuestion.CreateCell(10).SetCellValue(item.ActualPostingDate == null ? "" : item.ActualPostingDate.ToString());
                    rowQuestion.CreateCell(11).SetCellValue(item.Period == null);
                    rowQuestion.CreateCell(12).SetCellValue(item.EstimatePaymentDue);
                    rowQuestion.CreateCell(13).SetCellValue(item.ClearingNumber);
                    rowQuestion.CreateCell(14).SetCellValue(item.ClearingDate == null ? "" : item.ClearingDate.ToString());
                    rowQuestion.CreateCell(15).SetCellValue(item.InvoiceStatus);
                    rowQuestion.CreateCell(16).SetCellValue(item.Remark);                   

                    rowNumber = rowNumber + 1;

                }
                MemoryStream output = new MemoryStream();
                workbookSLA.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookSLA.Write(output);
                return output;
            }
        }

        public static MemoryStream DownloadToExcelGR(string PoNo, string ItemId)
        {
            try
            {
                //Create new Excel Sheet
                XSSFWorkbook workbookGR = new XSSFWorkbook();
                ISheet sheetGR = workbookGR.CreateSheet();

                //Create a header row
                var font = workbookGR.CreateFont();
                var headerRow = sheetGR.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("PO Number");
                headerRow.CreateCell(1).SetCellValue("Line Number");
                headerRow.CreateCell(2).SetCellValue("Item Deskripsi");
                headerRow.CreateCell(3).SetCellValue("GR/SA Number");
                headerRow.CreateCell(4).SetCellValue("GR/SA Cancel");
                headerRow.CreateCell(5).SetCellValue("GR/SA Posting Date");
                headerRow.CreateCell(6).SetCellValue("GR/SA Cancel Date");
                headerRow.CreateCell(7).SetCellValue("QTY");
                headerRow.CreateCell(8).SetCellValue("Amount");
                headerRow.CreateCell(9).SetCellValue("Performance Review");
                headerRow.CreateCell(10).SetCellValue("Status GR/SA");


                int rowNumber = 1;

                var data = Service.POST.Transaction.GetDataEGR(PoNo, "");

                foreach (var item in data)
                {
                    var rowQuestion = sheetGR.CreateRow(rowNumber);
                    rowQuestion.CreateCell(0).SetCellValue(item.PO_Number);
                    rowQuestion.CreateCell(1).SetCellValue(item.POItem);
                    rowQuestion.CreateCell(2).SetCellValue(item.ItemDescription);
                    rowQuestion.CreateCell(3).SetCellValue(item.GR_SANumber);
                    rowQuestion.CreateCell(4).SetCellValue(item.GR_SACancel);
                    rowQuestion.CreateCell(5).SetCellValue(item.GR_SAPostingDate.ToString());
                    rowQuestion.CreateCell(6).SetCellValue(item.GR_SACancelDate?.ToString() ?? "");
                    rowQuestion.CreateCell(7).SetCellValue(item.QtyGR?.ToString());
                    rowQuestion.CreateCell(8).SetCellValue(item.Amount?.ToString() ?? "");
                    rowQuestion.CreateCell(9).SetCellValue(item.PerformanceReview?.ToString() ?? "");
                    rowQuestion.CreateCell(10).SetCellValue(item.Item_StatusGR == "X" ? "Complete" : "Not Yet");

                    rowNumber = rowNumber + 1;
                }

                MemoryStream output = new MemoryStream();
                workbookGR.Write(output);

                return output;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                MemoryStream output = new MemoryStream();
                workbookGR.Write(output);
                return output;
            }
        }
    }
}
