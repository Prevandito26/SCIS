using App.Data.DTO;
using System;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using File = System.IO.File;
using App.Service.POST;

namespace App.Service.MM
{
    public class ResponseExcel
    {
        public MemoryStream Data { get; set; }
        public string File { get; set; }
        public string Message { get; set; }
        public bool Error { get; set; }
        
    }

    public class ResponseGenerateExcel
    {
        public string Url { get; set; }
        public bool Error { get; set; }
        public string Message { get; set; }
    }
    public class ExcelHelper
    {
        public ResponseGenerateExcel ConvertToExcel(List<MMReportSPDTO> Data,string Requestor)
        {
            try
            {
                var GenReport = GenerateListExport(Data, Requestor);

                if(GenReport.Error==true)
                {
                    var Result = new ResponseGenerateExcel()
                    {
                        Url = null,
                        Error = true,
                        Message = GenReport.Message
                    };
                    return Result;
                }
                else
                {
                    string fileName = $"MMReport-{DateTime.Now:ddMMyyyy}.xlsx";
                    string filenameTemplate = Path.GetFileName("TemplateMMReportRequestor.xlsx");
                    string filePathTemplate = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/TemplateReport"), filenameTemplate);
                    var xFilename = DateTime.Now.Millisecond + GenReport.File;
                    string filecopyto = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/TemplateReport"), xFilename);

                    using (FileStream filex = new FileStream(filecopyto, FileMode.Create, System.IO.FileAccess.Write))
                    {
                        GenReport.Data.CopyTo(filex);
                    }
                     var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);

                    var URLS = x + "/TemplateReport/" + xFilename;
                    var Result = new ResponseGenerateExcel()
                    {
                        Url = URLS,
                        Error = false,
                        Message = "OK"
                    };
                    return Result;
                }
            }
            catch(Exception ex)
            {
                var Result = new ResponseGenerateExcel()
                {
                    Url=null,
                    Error=true,
                    Message=ex.Message
                };
                return Result;
            }
        }
        public ResponseExcel GenerateListExport(List<MMReportSPDTO> Data, string Requestor)
        {
            try
            {
                string fileName = $"MMReport-{DateTime.Now:ddMMyyyy}.xlsx";
                //string fileNameTemplate = "~/TemplateReport/TemplateMMReportRequestor.xlsx";
                string filenameTemplate = Path.GetFileName("TemplateMMReportRequestor.xlsx");
                string filePathTemplate = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/TemplateReport"), filenameTemplate);


                FileInfo newFile = null;
                newFile = new FileInfo(filePathTemplate);



                var stream = new MemoryStream();
                string handle = Guid.NewGuid().ToString();

                MemoryStream output = new MemoryStream();
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                using (ExcelPackage package = new ExcelPackage(newFile))
                {
                    var Worksheet1 = package.Workbook.Worksheets["Sheet1"];
                    ExcelWorksheet sheet = package.Workbook.Worksheets.Add("MM Report Requestor", Worksheet1);



                    sheet.Cells[$"B{1}"].Value = DateTime.Now.ToString("dd/MMMM/yyyy hh:mm:ss");
                    sheet.Cells[$"B{1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sheet.Cells[$"B{1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    sheet.Cells[$"B{1}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;



                    var row = 4;
                    var col = 1;


                    for (int x = 0; x < Data.Count(); x++)
                    {


                        foreach (var file in Data)
                        {
                            sheet.Cells[$"A{row}"].Value = Data[x].RequestNumber;
                            sheet.Cells[$"A{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"A{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"A{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;




                            sheet.Cells[$"B{row}"].Value = Data[x].RequestDate;
                            sheet.Cells[$"B{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"B{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"B{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"C{row}"].Value = Data[x].RequestorName;
                            sheet.Cells[$"C{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"C{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"D{row}"].Value = Data[x].StatusWorkflow;
                            sheet.Cells[$"D{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"D{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"E{row}"].Value = Data[x].MMNumber;
                            sheet.Cells[$"E{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"E{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"F{row}"].Value = Data[x].PurchasingGroup;
                            sheet.Cells[$"F{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"F{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"F{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;


                            sheet.Cells[$"G{row}"].Value = Data[x].MaterialGroup;
                            sheet.Cells[$"G{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"G{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"G{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"H{row}"].Value = Data[x].MaterialGroupDescription;
                            sheet.Cells[$"H{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"H{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            sheet.Cells[$"I{row}"].Value = Data[x].MaterialDescription;
                            sheet.Cells[$"I{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"I{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //J
                            sheet.Cells[$"J{row}"].Value = Data[x].UOM;
                            sheet.Cells[$"J{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"J{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //K
                            sheet.Cells[$"K{row}"].Value = Data[x].PlantCode;
                            sheet.Cells[$"K{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"K{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"K{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //L
                            sheet.Cells[$"L{row}"].Value = Data[x].ValuationClass;
                            sheet.Cells[$"L{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"L{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"L{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //M
                            sheet.Cells[$"M{row}"].Value = Data[x].MaterialCategory;
                            sheet.Cells[$"M{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"M{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"M{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //N
                            sheet.Cells[$"N{row}"].Value = Data[x].GL;
                            sheet.Cells[$"N{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"N{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"N{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            //O

                            sheet.Cells[$"O{row}"].Value = Data[x].GLDesc;
                            sheet.Cells[$"O{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            //sheet.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[$"O{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[$"O{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;


                        }
                        row++;

                        // ??
                        sheet.Workbook.Properties.Author = Requestor;
                        sheet.Workbook.Properties.Title = newFile.Name;
                        sheet.Workbook.Properties.Manager = newFile.Name;
                    }
                    package.Workbook.Worksheets.Delete("Sheet1");
                    package.Workbook.Worksheets.First().Select();

                    package.SaveAs(output);

                    output.Position = 0;

                }
                var DataOutput = new ResponseExcel()
                {
                    Data = output,
                    File = fileName,
                    Error=false,

                    Message = "OK"
                };
                return DataOutput;
            }
            catch (Exception ex)
            {
                var DataOutput = new ResponseExcel()
                {
                    Error = true,
                    Message = ex.Message
                };
                return DataOutput;
            }
        }
    }
}
