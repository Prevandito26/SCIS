using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using App.Data.Domain.EMCS;
using Spire.Xls;
using System.IO;
using NPOI.XSSF.UserModel;
using DocumentFormat.OpenXml.Spreadsheet;
using NPOI.SS.UserModel;

namespace App.Service.EMCS
{

    /// <summary>
    /// Services Proses Shipment inbound.</summary>                
    public class SvcROutstandingCipl
    {
        public const string CacheName = "App.EMCS.SvcROutstandingCipl";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();
        public static ISheet sheet;
        public static XSSFWorkbook workbook = new XSSFWorkbook();

        public static List<SpROutstandingCipl> OutstandingCiplList(CiplListFilter filter)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var data = db.DbContext.Database.SqlQuery<SpROutstandingCipl>(@"[dbo].[SP_ROutstandingCipl]").ToList();
                return data;
            }
        }

        public static List<SpROutstandingCipl> GetOutstandingCiplList(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@StartDate", startDate));
                    parameterList.Add(new SqlParameter("@EndDate", endDate));

                    SqlParameter[] parameters = parameterList.ToArray();
                    // ReSharper disable once CoVariantArrayConversion
                    var data = db.DbContext.Database.SqlQuery<SpROutstandingCipl>("exec [dbo].[SP_ROutstandingCipl] @StartDate, @EndDate", parameters).ToList();

                    return data;

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static MemoryStream GetROutstandingCiplStream(List<SpROutstandingCipl> data, string fileExcel)
        {
            try
            {
                /*Workbook workbook = new Workbook();
                workbook.LoadFromFile(fileExcel);
                workbook.ConverterSetting.SheetFitToPage = true;

                MemoryStream output = new MemoryStream();

                #region tabularSheet
                Worksheet tabularSheet = workbook.Worksheets[0];
                int startRow = 3;
                for (int i = 0; i < data.Count; i++)
                {
                    tabularSheet.InsertRow(startRow + i);

                    tabularSheet.SetCellValue(startRow + i, 1, data[i].Cycle);
                    tabularSheet.SetCellValue(startRow + i, 2, data[i].PicName);
                    tabularSheet.SetCellValue(startRow + i, 3, data[i].Department);
                    tabularSheet.SetCellValue(startRow + i, 4, data[i].Branch);
                    tabularSheet.SetCellValue(startRow + i, 5, data[i].CiplNo);
                    tabularSheet.SetCellValue(startRow + i, 6, data[i].SubmitDate);
                }
                #endregion

                workbook.SaveToStream(output, FileFormat.Version97to2003);

                return output;*/

                workbook = new XSSFWorkbook();

                //Create new Excel Sheet
                sheet = CreateSheetOutstandingCipl();
                ////Create a header row
                CreateHeaderRowOutstandingCipl(sheet);
                //Populate the sheet with values from the grid data
                CreateSheetDataOutstandingCipl(data);

                workbook.SetSheetName(0, "Sheet1");

                //Write the Workbook to a memory stream
                MemoryStream output = new MemoryStream();
                workbook.Write(output);
                return output;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static ISheet CreateSheetOutstandingCipl()
        {

            var sheet = workbook.CreateSheet();

            //(Optional) set the width of the columns
            //sheet.SetColumnWidth(0, 20 * 400);//Cycle           
            sheet.SetColumnWidth(0, 20 * 400);//PIC Name
            sheet.SetColumnWidth(1, 20 * 400);//Department
            sheet.SetColumnWidth(2, 20 * 400);//Branch
            sheet.SetColumnWidth(3, 20 * 400);//CIPL No  
            sheet.SetColumnWidth(4, 20 * 400);//Status
            sheet.SetColumnWidth(5, 20 * 400);//Submit Date
            return sheet;
        }

        public static IRow CreateHeaderRowOutstandingCipl(ISheet sheet)
        {
            var headerRow = sheet.CreateRow(0);
            //headerRow.CreateCell(0).SetCellValue("Cycle");
            headerRow.CreateCell(0).SetCellValue("PIC Name");
            headerRow.CreateCell(1).SetCellValue("Department");
            headerRow.CreateCell(2).SetCellValue("Branch");
            headerRow.CreateCell(3).SetCellValue("CIPL No");
            headerRow.CreateCell(4).SetCellValue("Status");
            headerRow.CreateCell(5).SetCellValue("Submit Date");
            return headerRow;
        }

        public static void CreateSheetDataOutstandingCipl(List<SpROutstandingCipl> tbl)
        {

            int rowNumber = 1;

            foreach (var data in tbl)
            {

                //Create a new Row
                var row = sheet.CreateRow(rowNumber++);

                //Set the Values for Cells
                //row.CreateCell(0).SetCellValue(data.Cycle);
                row.CreateCell(0).SetCellValue(data.PicName);
                row.CreateCell(1).SetCellValue(data.Department);
                row.CreateCell(2).SetCellValue(data.Branch);
                row.CreateCell(3).SetCellValue(data.CiplNo);
                row.CreateCell(4).SetCellValue(data.Status);
                row.CreateCell(5).SetCellValue(data.SubmitDate);
            }
        }
    }
}
