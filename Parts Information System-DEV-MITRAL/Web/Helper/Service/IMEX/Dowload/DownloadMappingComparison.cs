using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace App.Web.Helper.Service
{
    public class DownloadMappingComparison : Controller
    {
        private XSSFWorkbook workbook = new XSSFWorkbook();

        private ISheet sheet;

        public FileResult DownloadToExcel(string DescriptionBahasa, string ManufacturingCode, string PartsNumber, string SCIS_HSCode, string SAP_HSCode, string SCIS_OM, string SAP_OM, bool DisplayUnmatch, string IsMappingSCIS, string IsActiveSAP, int startnum, int endnum)
        {
            //Create new Excel Sheet
            sheet = CreateSheet();

            //Create a header row
            CreateHeaderRow(sheet);

            //(Optional) freeze the header row so it is not scrolled
            //sheet.CreateFreezePane(0, 1, 0, 1);

            var tbl = App.Service.Imex.MappingComparisonBLL.GetMappingComparisonPerPage(DescriptionBahasa, ManufacturingCode, PartsNumber, SCIS_HSCode, SAP_HSCode, SCIS_OM, SAP_OM, DisplayUnmatch, IsMappingSCIS, IsActiveSAP, startnum, endnum);

            int rowNumber = 1;

            //Populate the sheet with values from the grid data
            foreach (var data in tbl)
            {
                //Create a new Row
                var row = sheet.CreateRow(rowNumber++);

                //Set the Values for Cells
                row.CreateCell(0).SetCellValue(rowNumber - 1);
                row.CreateCell(1).SetCellValue(data.ManufacturingCode);
                row.CreateCell(2).SetCellValue(data.PartsNumber);
                row.CreateCell(3).SetCellValue(data.DescriptionBahasa);
                row.CreateCell(4).SetCellValue(data.SCIS_HSCode);
                row.CreateCell(5).SetCellValue(data.SCIS_OM);
                row.CreateCell(6).SetCellValue(data.SAP_HSCode);
                row.CreateCell(7).SetCellValue(data.SAP_OM);
                row.CreateCell(8).SetCellValue(data.Keterangan);
            }

            //Write the Workbook to a memory stream
            MemoryStream output = new MemoryStream();
            workbook.Write(output);

            //Return the result to the end user
            return File(output.ToArray(),   //The binary data of the XLS file
             "application/vnd.ms-excel",//MIME type of Excel files
             "MappingComparison " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)+ ".xlsx");    //Suggested file name in the "Save as" dialog which will be displayed to the end user
        }

        private ISheet CreateSheet()
        {
            var sheet = workbook.CreateSheet();

            //(Optional) set the width of the columns
            sheet.SetColumnWidth(0, 5 * 256);//No
            sheet.SetColumnWidth(1, 20 * 256);//Manufacturing
            sheet.SetColumnWidth(2, 20 * 256);//Parts Number
            sheet.SetColumnWidth(3, 30 * 256);//Description Bahasa
            sheet.SetColumnWidth(4, 20 * 256);//SCIS HS Code
            sheet.SetColumnWidth(5, 20 * 256);//SCIS OM
            sheet.SetColumnWidth(6, 20 * 256);//SAP HS Code
            sheet.SetColumnWidth(7, 20 * 256);//SAP OM
            sheet.SetColumnWidth(8, 10 * 256);//Keterangan

            return sheet;
        }

        private IRow CreateHeaderRow(ISheet sheet)
        {
            var headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("No");
            headerRow.CreateCell(1).SetCellValue("Manufacturing Code");
            headerRow.CreateCell(2).SetCellValue("Parts Number");
            headerRow.CreateCell(3).SetCellValue("Description Bahasa");
            headerRow.CreateCell(4).SetCellValue("SCIS HS Code");
            headerRow.CreateCell(5).SetCellValue("SCIS OM");
            headerRow.CreateCell(6).SetCellValue("SAP HS Code");
            headerRow.CreateCell(7).SetCellValue("SAP OM");
            headerRow.CreateCell(8).SetCellValue("Keterangan");

            return headerRow;
        }
    }
}