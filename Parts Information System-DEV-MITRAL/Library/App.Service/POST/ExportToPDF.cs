using App.Data.Domain.POST;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace App.Service.POST
{
    public class ExportToPDF
    {
        public static string GenerateReportPerformancePDF(FeedbackFromVendorModel data, string fileExcel, string fileName, string filePath, List<ReportSLAModel> reportDataList)
        {
            Workbook workbook = new Workbook();
            workbook.LoadFromFile(fileExcel, ExcelVersion.Version97to2003);
            //workbook.LoadFromFile(fileExcel);
            Worksheet worksheet = workbook.Worksheets[0];
            VendorLetterRange cellrange = new VendorLetterRange();
            string filePDF = string.Empty;
            string filePathExcel = string.Empty;
            var _logImport = new Data.Domain.LogImport();

            try
            {
                //find the word will be replaced
                cellrange = FindReplaced(worksheet);

                //Write to Excel
                filePathExcel = FileReplacedWordandSave(data, workbook, worksheet, cellrange, filePath, reportDataList);

                //Convert
                filePDF = ConvertFileToPDF(filePathExcel, filePath, fileName);
            }
            catch (Exception ex)
            {
                filePDF = "";
                //if couldn't find the word,give a message
                //ImportFreight.setException(_logImport, ex.Message, fileName, "_ExceltoPDF", "Export PDF");
                throw new Exception(ex.Message);
            }

            return filePDF;
        }

        public static VendorLetterRange FindReplaced(Worksheet worksheet)
        {
            var _logImport = new Data.Domain.LogImport();
            VendorLetterRange cellrange = new VendorLetterRange();

            try
            {
                cellrange.Period = worksheet.FindString("ValPeriode", false, false);
                cellrange.SubmitDate = worksheet.FindString("ValSubmitDate", false, false);
                cellrange.LetterNumber = worksheet.FindString("ValLetterNumber", false, false);
                cellrange.SentTo = worksheet.FindString("ValVendorName", false, false);
                cellrange.SentFrom = worksheet.FindString("ValFrom", false, false);
                cellrange.SentCopy = worksheet.FindString("ValCc", false, false);
                cellrange.Note = worksheet.FindString("ValNote", false, false);
                cellrange.TotalPoItem = worksheet.FindString("ValTotalItem", false, false);
                cellrange.TotalGood = worksheet.FindString("ValTotalGood", false, false);
                cellrange.TotalPoor = worksheet.FindString("ValTotalPoor", false, false);
                cellrange.PercentagGood = worksheet.FindString("ValPercentagGood", false, false);
                cellrange.PercentagPoor = worksheet.FindString("ValPercentagPoor", false, false);
                cellrange.Pic = worksheet.FindString("ValPic", false, false);
                cellrange.FeedbackDate = worksheet.FindString("ValFeedbackDate", false, false);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return cellrange;
        }

        public static string FileReplacedWordandSave(FeedbackFromVendorModel data, Workbook workbook, Worksheet worksheet,
            VendorLetterRange range, string filePath, List<ReportSLAModel> reportDataList)
        {
            string rolename = Service.POST.Global.GetRoleName(data.PicId);
            var spvUserPuret = Service.POST.Report.getSvpUserPuret(data.PicId);
            var picPosition = "";
            var SentCopy = "";
            var _periodFrom = DateTime.ParseExact(data.PeriodFrom, "yyyy-MM-dd", null);
            var _submitDate = DateTime.Parse(data.SubmitDate);
            var feedbackDate = _submitDate.AddDays(3);
            var period = _periodFrom.ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));



            // Access the page setup of the worksheet
            PageSetup pageSetup = worksheet.PageSetup;

            // Set the margins to zero (or adjust as needed)
            pageSetup.LeftMargin = 0;
            pageSetup.RightMargin = 0;
            pageSetup.TopMargin = 0;
            pageSetup.BottomMargin = 0;

            pageSetup.CenterHorizontally = true;
            //pageSetup.CenterVertically = true;

            string fileExcel = string.Empty;
            var _logImport = new Data.Domain.LogImport();
            DateTime currentDate = DateTime.Now;

            if (rolename == "POSTBRANCH")
            {
                SentCopy = spvUserPuret;


            }
            else
            {
                SentCopy = "SCCP Head – Hendi Gunadi,Sourcing Manager – Nia Miranianti,Dodik A";
            }

            var SubmitDate = "Jakarta, " + _submitDate.ToString("dd-MMMM-yyyy");
            var sentFrom = "Supplier & Procurement Manager PT Trakindo Utama – Yussy Yusuf";
            var Note = "Kinerja Rekanan Periode " + period;
            var ProvidedBy = "Dokumen ini disiapkan oleh : " + data.Pic;


            try
            {
                worksheet.Replace(range.Period.Value, String.IsNullOrEmpty(period) ? "-" : period);
                worksheet.Replace(range.SubmitDate.Value, String.IsNullOrEmpty(SubmitDate) ? "-" : SubmitDate);
                worksheet.Replace(range.LetterNumber.Value, String.IsNullOrEmpty(data.LetterNumber) ? "-" : data.LetterNumber);
                worksheet.Replace(range.SentTo.Value, String.IsNullOrEmpty(data.VendorName) ? "-" : data.VendorName);
                worksheet.Replace(range.SentFrom.Value, String.IsNullOrEmpty(sentFrom) ? "-" : sentFrom);
                worksheet.Replace(range.SentCopy.Value, String.IsNullOrEmpty(SentCopy) ? "-" : SentCopy);
                worksheet.Replace(range.Note.Value, String.IsNullOrEmpty(Note) ? "-" : Note);
                worksheet.Replace(range.TotalPoItem.Value, String.IsNullOrEmpty(data.TotalItemPo.ToString()) ? "-" : data.TotalItemPo.ToString());
                worksheet.Replace(range.TotalGood.Value, String.IsNullOrEmpty((data.TotalGood + data.TotalMeet).ToString()) ? "-" : (data.TotalGood + data.TotalMeet).ToString());
                worksheet.Replace(range.TotalPoor.Value, String.IsNullOrEmpty(data.TotalPoor.ToString()) ? "-" : data.TotalPoor.ToString());
                worksheet.Replace(range.PercentagGood.Value, String.IsNullOrEmpty(data.PercentageGood) ? "-" : data.PercentageGood);
                worksheet.Replace(range.PercentagPoor.Value, String.IsNullOrEmpty(data.PercentagePoor) ? "-" : data.PercentagePoor);
                worksheet.Replace(range.Pic.Value, String.IsNullOrEmpty(ProvidedBy) ? "-" : ProvidedBy);
                if (range.FeedbackDate != null)
                    worksheet.Replace("ValFeedbackDate", String.IsNullOrEmpty(feedbackDate.ToString("dd MMMM yyyy")) ? "-" : feedbackDate.ToString("dd MMMM yyyy"));


                //range.Signature.Value = string.Empty;
                //string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imageFolderPath, imageFileName);
                //ExcelPicture picture = worksheet.Pictures.Add(range.Signature.Row, range.Signature.Column, imagePath);
                //picture.Width = 100;
                //picture.Height = 100;

                //tambah page details baru
                CreateReportDetails(workbook, reportDataList);

                // Save the workbook
                workbook.SaveToFile(filePath.ToString() + ".xls", ExcelVersion.Version97to2003);
                fileExcel = filePath.ToString() + ".xls";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }

            return fileExcel;
        }

        private static void CreateReportDetails(Workbook workbook, List<ReportSLAModel> reportDataList)
        {
            Worksheet worksheet = workbook.Worksheets.Add("Report Details");

            var pageSetup = worksheet.PageSetup;
            pageSetup.PaperSize = workbook.Worksheets[0].PageSetup.PaperSize;
            //pageSetup.CenterHorizontally = true;
            pageSetup.LeftMargin = 0.4;
            pageSetup.RightMargin = 0.4;
            pageSetup.TopMargin = 0.4;
            pageSetup.BottomMargin = 0.4;
            //pageSetup.Zoom = 100;
            pageSetup.IsFitToPage = false;
            pageSetup.FitToPagesTall = 0;
            pageSetup.FitToPagesWide = 1;

            #region header
            worksheet.Range["A1"].Text = "LAMPIRAN - LAPORAN KINERJA REKANAN";
            worksheet.Range["A1:K1"].Merge();
            worksheet.Range["A1:K1"].Style.Font.IsBold = true;
            worksheet.Range["A1:K1"].Style.Font.Size = 16;

            worksheet.Range["A3"].Text = "No";
            worksheet.Range["B3"].Text = "PO Number";
            worksheet.Range["C3"].Text = "PR Number";
            worksheet.Range["D3"].Text = "Vendor";
            worksheet.Range["E3"].Text = "Description";
            worksheet.Range["F3"].Text = "PO Sent To Vendor";
            worksheet.Range["G3"].Text = "QTY";
            worksheet.Range["H3"].Text = "Original Del Date/\nPromise Date";
            worksheet.Range["I3"].Text = "Kolom ATA";
            worksheet.Range["J3"].Text = "PO Status";
            worksheet.Range["K3"].Text = "Delivery\nAging";
            worksheet.Range["L3"].Text = "Delivery\nPerformance Vendor";

            //var headerStyle = worksheet.Rows[3].Style;
            //headerStyle.Font.IsBold = true;
            //headerStyle.WrapText = true;
            //headerStyle.Font.Size = 10;
            //headerStyle.IncludeBorder = true;
            //headerStyle.Color = Color.LightGray;
            //headerStyle.FillPattern = ExcelPatternType.Solid;
            //headerStyle.Borders.Color = Color.White;

            var header = worksheet.Range[$"A3:L3"];
            header.Style.Font.IsBold = true;
            header.Style.WrapText = true;
            header.Style.HorizontalAlignment = HorizontalAlignType.Center;
            header.Style.VerticalAlignment = VerticalAlignType.Center;           
            #endregion

            #region body
            int row = 4, no = 1;
            foreach (var report in reportDataList)
            {
                worksheet.Range[$"A{row}"].Text = no.ToString();               
                worksheet.Range[$"B{row}"].Text = report.PO_Number ?? "-";
                worksheet.Range[$"C{row}"].Text = report.PR_Number ?? "-";
                worksheet.Range[$"D{row}"].Text = report.VendorName ?? "-";

                worksheet.Range[$"E{row}"].Text = report.ItemDescription ?? "-";
                worksheet.Range[$"E{row}"].Style.WrapText = true;

                worksheet.Range[$"F{row}"].Text = report.PO_Date?.ToString("yyyy-MM-dd") ?? "-";
                worksheet.Range[$"G{row}"].Text = report.QtyPO ?? "-";
                worksheet.Range[$"H{row}"].Text = report.PromiseDate ?? "-";
                worksheet.Range[$"I{row}"].Text = report.ATA ?? "-";

                worksheet.Range[$"J{row}"].Text = report.PO_Status ?? "-";
                worksheet.Range[$"J{row}"].Style.WrapText = true;

                worksheet.Range[$"K{row}"].Text = report.SLA ?? "-";
                worksheet.Range[$"L{row}"].Text = report.PerformanceVendor ?? "-";

                row++; no++;
            }


            var cells = worksheet.Range[$"A3:L{row - 1}"];
            cells.Style.IncludeBorder = true;
            cells.BorderAround(LineStyleType.Medium, ExcelColors.Black);
            cells.BorderInside(LineStyleType.Medium, ExcelColors.Black);
            cells.Style.Font.Size = 14;
            cells.Style.FillPattern = ExcelPatternType.Solid;
            cells.Style.Color = Color.White;
            cells.Style.HorizontalAlignment = HorizontalAlignType.Center;
            cells.Style.VerticalAlignment = VerticalAlignType.Center;

            worksheet.Range[$"A4:A{row - 1}"].Style.HorizontalAlignment = HorizontalAlignType.Left;
            worksheet.Range[$"E4:E{row - 1}"].Style.HorizontalAlignment = HorizontalAlignType.Left;

            //worksheet.Range[$"E4:E{row - 1}"].ColumnWidth = worksheet.PageSetup.PageWidth * 0.3;

            //worksheet.Range[$"A1:D{row - 1}"].AutoFitColumns();
            //worksheet.Range[$"F1:L{row - 1}"].AutoFitColumns();

            //worksheet.AllocatedRange.AutoFitRows();
            worksheet.AllocatedRange.AutoFitColumns();
            #endregion
        }

        public static string ConvertExcelToPDF(string userLogin, ParamSentPerformanceModel data, string fileExcel, string filePath, string fileName, string periodFrom, string periodTo, List<ReportSLAModel> reportDataList)
        {

            Workbook workbook = new Workbook();
            workbook.LoadFromFile(fileExcel, ExcelVersion.Version97to2003);
            //workbook.LoadFromFile(fileExcel);
            Worksheet worksheet = workbook.Worksheets[0];
            VendorLetterRange cellrange = new VendorLetterRange();
            string filePDF = string.Empty;
            string filePathExcel = string.Empty;
            var _logImport = new Data.Domain.LogImport();

            try
            {
                //find the word will be replaced
                cellrange = TempFindReplaced(worksheet);

                //Write to Excel
                filePathExcel = TempFileReplacedWordandSave(userLogin, data, workbook, worksheet, cellrange, filePath, periodFrom, periodTo, reportDataList);

                //Convert
                filePDF = ConvertFileToPDF(filePathExcel, filePath, fileName);
            }
            catch (Exception ex)
            {
                filePDF = "";
                //if couldn't find the word,give a message
                //ImportFreight.setException(_logImport, ex.Message, fileName, "_ExceltoPDF", "Export PDF");
                throw new Exception(ex.Message);
            }

            return filePDF;
        }

        public static VendorLetterRange TempFindReplaced(Worksheet worksheet)
        {
            var _logImport = new Data.Domain.LogImport();
            VendorLetterRange cellrange = new VendorLetterRange();

            try
            {
                cellrange.Period = worksheet.FindString("ValPeriode", false, false);
                cellrange.SubmitDate = worksheet.FindString("ValSubmitDate", false, false);
                cellrange.LetterNumber = worksheet.FindString("ValLetterNumber", false, false);
                cellrange.SentTo = worksheet.FindString("ValVendorName", false, false);
                cellrange.SentFrom = worksheet.FindString("ValFrom", false, false);
                cellrange.SentCopy = worksheet.FindString("ValCc", false, false);
                cellrange.Note = worksheet.FindString("ValNote", false, false);
                cellrange.TotalPoItem = worksheet.FindString("ValTotalItem", false, false);
                cellrange.TotalGood = worksheet.FindString("ValTotalGood", false, false);
                cellrange.TotalPoor = worksheet.FindString("ValTotalPoor", false, false);
                cellrange.PercentagGood = worksheet.FindString("ValPercentagGood", false, false);
                cellrange.PercentagPoor = worksheet.FindString("ValPercentagPoor", false, false);
                cellrange.PercentagPoor = worksheet.FindString("ValPercentagPoor", false, false);
                cellrange.PercentagPoor = worksheet.FindString("ValPercentagPoor", false, false);
                cellrange.Pic = worksheet.FindString("ValPic", false, false);
                cellrange.FeedbackDate = worksheet.FindString("ValFeedbackDate", false, false);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return cellrange;
        }

        public static string TempFileReplacedWordandSave(string userId, ParamSentPerformanceModel data, Workbook workbook, Worksheet worksheet,
            VendorLetterRange range, string filePath, string periodFrom, string periodTo, List<ReportSLAModel> reportDataList)
        {
            string SentCopy = "";
            string username = Service.POST.Global.GetExistUserId(userId);
            string rolename = Service.POST.Global.GetRoleName(userId);
            var spvUserPuret = Service.POST.Report.getSvpUserPuret(userId);
            var _periodFrom = DateTime.ParseExact(periodFrom, Global.dateformatParam, null);
            var _periodTo = DateTime.ParseExact(periodTo, Global.dateformatParam, null);
            var period = _periodFrom.ToString("MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));

            // Access the page setup of the worksheet
            PageSetup pageSetup = worksheet.PageSetup;

            // Set the margins to zero (or adjust as needed)
            pageSetup.LeftMargin = 0;
            pageSetup.RightMargin = 0;
            pageSetup.TopMargin = 0;
            pageSetup.BottomMargin = 0;
            pageSetup.CenterHorizontally = true;

            string fileExcel = string.Empty;
            var _logImport = new Data.Domain.LogImport();
            DateTime currentDate = DateTime.Now;
            var feedbackDate = currentDate.AddDays(3);



            if (rolename == "POSTBRANCH")
            {
                SentCopy = spvUserPuret;
            }
            else
            {
                SentCopy = "SCCP Head – Hendi Gunadi,Sourcing Manager – Nia Miranianti,Dodik A";
            }

            var LetterNumber = "-"; //"POST/TU/LET/SCCP/SNP/00007/2023-11-06";
            var SubmitDate = "Jakarta, " + currentDate.ToString("dd-MMMM-yyyy");
            var sentFrom = "Supplier & Procurement Manager PT Trakindo Utama – Yussy Yusuf";
            var Note = "Kinerja Rekanan Periode " + period;
            var ProvidedBy = "Dokumen ini disiapkan oleh : " + username;

            var PercentageGood = (data.TotalGood + data.TotalMeet) == 0 ? "0.00" : Decimal.Round((((decimal)data.TotalGood + (decimal)data.TotalMeet) / data.TotalPerformance) * 100, 2).ToString();
            var PercentagePoor = data.TotalPoor == 0 ? "0.00" : Decimal.Round(((decimal)data.TotalPoor / data.TotalPerformance) * 100, 2).ToString();

            try
            {
                worksheet.Replace(range.Period.Value, String.IsNullOrEmpty(period) ? "-" : period);
                worksheet.Replace(range.SubmitDate.Value, String.IsNullOrEmpty(SubmitDate) ? "-" : SubmitDate);
                worksheet.Replace(range.LetterNumber.Value, String.IsNullOrEmpty(LetterNumber) ? "-" : LetterNumber);
                worksheet.Replace(range.SentTo.Value, String.IsNullOrEmpty(data.VendorName) ? "-" : data.VendorName);
                worksheet.Replace(range.SentFrom.Value, String.IsNullOrEmpty(sentFrom) ? "-" : sentFrom);
                worksheet.Replace(range.SentCopy.Value, String.IsNullOrEmpty(SentCopy) ? "-" : SentCopy);
                worksheet.Replace(range.Note.Value, String.IsNullOrEmpty(Note) ? "-" : Note);
                worksheet.Replace(range.TotalPoItem.Value, String.IsNullOrEmpty(data.TotalPerformance.ToString()) ? "-" : data.TotalPerformance.ToString());
                worksheet.Replace(range.TotalGood.Value, String.IsNullOrEmpty((data.TotalGood + data.TotalMeet).ToString()) ? "-" : (data.TotalGood + data.TotalMeet).ToString());
                worksheet.Replace(range.TotalPoor.Value, String.IsNullOrEmpty(data.TotalPoor.ToString()) ? "-" : data.TotalPoor.ToString());
                worksheet.Replace(range.PercentagGood.Value, String.IsNullOrEmpty(PercentageGood) ? "-" : PercentageGood);
                worksheet.Replace(range.PercentagPoor.Value, String.IsNullOrEmpty(PercentagePoor) ? "-" : PercentagePoor);
                worksheet.Replace(range.Pic.Value, String.IsNullOrEmpty(ProvidedBy) ? "-" : ProvidedBy);
                if (range.FeedbackDate != null)
                    worksheet.Replace("ValFeedbackDate", String.IsNullOrEmpty(feedbackDate.ToString("dd MMMM yyyy")) ? "-" : feedbackDate.ToString("dd MMMM yyyy"));

                //tambah page details baru
                CreateReportDetails(workbook, reportDataList);

                workbook.SaveToFile(filePath.ToString() + ".xls", ExcelVersion.Version97to2003);
                fileExcel = filePath.ToString() + ".xls";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }

            return fileExcel;

        }

        public static string ConvertFileToPDF(string filePathExcel, string filePath, string fileName)
        {
            string filepdf = string.Empty;
            var _logImport = new Data.Domain.LogImport();
            try
            {
                // load Excel file
                Workbook workbook = new Workbook();
                //workbook.LoadFromFile(filePathExcel);
                workbook.LoadFromFile(filePathExcel, ExcelVersion.Version97to2003);

                // Save and preview PDF
                workbook.SaveToFile(filePath + ".pdf", FileFormat.PDF);

                //Delete file excel
                if (System.IO.File.Exists(filePathExcel))
                {
                    System.IO.File.Delete(filePathExcel);
                }

                return filepdf = fileName + ".pdf";
            }
            catch (Exception ex)
            {
                return filepdf = "";
                throw new Exception(ex.Message);
            }
        }

        public class VendorLetterRange
        {
            public CellRange Period { get; set; }
            public CellRange SubmitDate { get; set; }
            public CellRange LetterNumber { get; set; }
            public CellRange SentTo { get; set; }
            public CellRange SentFrom { get; set; }
            public CellRange SentCopy { get; set; }
            public CellRange Note { get; set; }
            public CellRange TotalPoItem { get; set; }
            public CellRange TotalGood { get; set; }
            public CellRange TotalPoor { get; set; }
            public CellRange PercentagGood { get; set; }
            public CellRange PercentagPoor { get; set; }
            public CellRange Signature { get; set; }
            public CellRange Pic { get; set; }
            public CellRange PicPosition { get; set; }
            public CellRange FeedbackDate { get; set; }

        }
    }
}
