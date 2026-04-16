using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Helper.Service
{
    public class DownloadPartsMaping : Controller
    {
        private XSSFWorkbook workbook = new XSSFWorkbook();

        private ISheet sheet;

        public FileResult DownloadToExcel(int StartNum, int EndNum, int status, string HSDescription, string PartsName, string selPartsList_Ids, string selHSCodeList_Ids, string ManufacturingCode, string selOrderMethods, string OrderBy, bool IsNullHSCode)
        {
            //Create new Excel Sheet
            sheet = CreateSheet();

            //Create a header row
            CreateHeaderRow(sheet);

            //(Optional) freeze the header row so it is not scrolled
            sheet.CreateFreezePane(0, 1, 0, 1);

            var counttotal = App.Service.Imex.PartsMapping.SP_GetCountPerPage(0, 5, status, HSDescription, PartsName, selPartsList_Ids, selHSCodeList_Ids, ManufacturingCode, selOrderMethods, OrderBy, false).FirstOrDefault();

            var tbl = App.Service.Imex.PartsMapping.SP_GetListPerPage(0, counttotal, status, HSDescription, PartsName, selPartsList_Ids, selHSCodeList_Ids, ManufacturingCode, selOrderMethods, OrderBy, IsNullHSCode);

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
                row.CreateCell(3).SetCellValue(data.PartsName);
                row.CreateCell(4).SetCellValue(data.HSCode);
                //row.CreateCell(5).SetCellValue(data.Description_Bahasa);
                //row.CreateCell(5).SetCellValue(data.HSDescription);
                row.CreateCell(5).SetCellValue(data.PPNBM != null ? data.PPNBM.Value.ToString() : "");
                row.CreateCell(6).SetCellValue(data.Pref_Tarif != null ? data.Pref_Tarif.Value.ToString() : "");
                //row.CreateCell(8).SetCellValue(data.Description_Bahasa);
                row.CreateCell(7).SetCellValue(data.Add_Change != null ? data.Add_Change.Value.ToString() : "");
                //row.CreateCell(10).SetCellValue(data.OMCode);
                //row.CreateCell(11).SetCellValue(data.Status == 1 ? "Active" : "Deactive");
            }

            //Write the Workbook to a memory stream
            MemoryStream output = new MemoryStream();
            workbook.Write(output);

            //Return the result to the end user
            return File(output.ToArray(),   //The binary data of the XLS file
             "application/vnd.ms-excel",//MIME type of Excel files
             "PartsMaping.xlsx");    //Suggested file name in the "Save as" dialog which will be displayed to the end user
        }

        private ISheet CreateSheet()
        {
            var sheet = workbook.CreateSheet();

            //(Optional) set the width of the columns
            sheet.SetColumnWidth(0, 5 * 256);//No
            sheet.SetColumnWidth(1, 20 * 256);//Manufacturing
            sheet.SetColumnWidth(2, 20 * 256);//Parts Number
            sheet.SetColumnWidth(3, 30 * 256);//Description Bahasa
            sheet.SetColumnWidth(4, 20 * 256);//HS Code
            sheet.SetColumnWidth(5, 10 * 256);//PPNBM
            sheet.SetColumnWidth(6, 20 * 256);//Pref Tarif
            sheet.SetColumnWidth(7, 20 * 256);//Add Change

            return sheet;
        }

        private IRow CreateHeaderRow(ISheet sheet)
        {
            var headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("No");
            headerRow.CreateCell(1).SetCellValue("Manufacturing Code");
            headerRow.CreateCell(2).SetCellValue("Parts Number");
            headerRow.CreateCell(3).SetCellValue("Description Bahasa");
            headerRow.CreateCell(4).SetCellValue("HS Code");
            headerRow.CreateCell(5).SetCellValue("PPNBM");
            headerRow.CreateCell(6).SetCellValue("Pref Tarif");
            headerRow.CreateCell(7).SetCellValue("Add Change");

            return headerRow;
        }

        public FileResult DownloadInvoiceToExcel(DataTable dt)
        {
            //Create new Excel Sheet
            sheet = CreateSheet();

            //Create a header row
            CreateHeaderRowInvoice(sheet);

            //(Optional) freeze the header row so it is not scrolled
            sheet.CreateFreezePane(0, 1, 0, 1);

            int rowNumber = 1;

            //Populate the sheet with values from the grid data
            foreach (DataRow dtRow in dt.Rows)
            {
                //Create a new Row
                //TextBox1.Text = row["ImagePath"].ToString();
                var row = sheet.CreateRow(rowNumber++);

                //Set the Values for Cells
                row.CreateCell(0).SetCellValue(rowNumber - 1);
                row.CreateCell(1).SetCellValue(dtRow["InvoiceNo"].ToString());
                row.CreateCell(2).SetCellValue(dtRow["InvoiceDate"].ToString());
                row.CreateCell(3).SetCellValue(dtRow["JCode"].ToString());
                row.CreateCell(4).SetCellValue(dtRow["StoreNumber"].ToString());
                row.CreateCell(5).SetCellValue(dtRow["ShippingInstructionID"].ToString());
                row.CreateCell(6).SetCellValue(dtRow["TotalAmount"].ToString());
                row.CreateCell(7).SetCellValue(dtRow["TotalFOB"].ToString());
                row.CreateCell(8).SetCellValue(dtRow["IsHazardous"].ToString());
                row.CreateCell(9).SetCellValue(dtRow["ServiceCharges"].ToString());
                row.CreateCell(10).SetCellValue(dtRow["CoreDeposit"].ToString());
                row.CreateCell(11).SetCellValue(dtRow["OtherCharges"].ToString());
                row.CreateCell(12).SetCellValue(dtRow["FreightCharges"].ToString());
                row.CreateCell(13).SetCellValue(dtRow["ShippingIDASN"].ToString());
                row.CreateCell(14).SetCellValue(dtRow["AgreementType"].ToString());
                row.CreateCell(15).SetCellValue(dtRow["VettingRoute"].ToString());
                row.CreateCell(16).SetCellValue(dtRow["SurveyDate"].ToString());
                row.CreateCell(17).SetCellValue(dtRow["Status"].ToString());
                row.CreateCell(18).SetCellValue(dtRow["SOS"].ToString());
                row.CreateCell(19).SetCellValue(dtRow["HPLReceiptDate"].ToString());
                row.CreateCell(20).SetCellValue(dtRow["isDisplay"].ToString());
                row.CreateCell(21).SetCellValue(dtRow["DA"].ToString());
                row.CreateCell(22).SetCellValue(dtRow["CaseNo"].ToString());
                row.CreateCell(23).SetCellValue(dtRow["ShippingIDASN"].ToString());
                row.CreateCell(24).SetCellValue(dtRow["CaseType"].ToString());
                row.CreateCell(25).SetCellValue(dtRow["CaseDescription"].ToString());
                row.CreateCell(26).SetCellValue(dtRow["WeightKG"].ToString());
                row.CreateCell(27).SetCellValue(dtRow["LengthCM"].ToString());
                row.CreateCell(28).SetCellValue(dtRow["WideCM"].ToString());
                row.CreateCell(29).SetCellValue(dtRow["HeightCM"].ToString());
                row.CreateCell(30).SetCellValue(dtRow["RouteID"].ToString());
                row.CreateCell(31).SetCellValue(dtRow["PrimPSO"].ToString());
                row.CreateCell(32).SetCellValue(dtRow["PartsNumber"].ToString());
                row.CreateCell(33).SetCellValue(dtRow["COO"].ToString());
                row.CreateCell(34).SetCellValue(dtRow["COODescription"].ToString());
                row.CreateCell(35).SetCellValue(dtRow["InvoiceItemNo"].ToString());
                row.CreateCell(36).SetCellValue(dtRow["PartsDescriptionShort"].ToString());
                row.CreateCell(37).SetCellValue(dtRow["InvoiceItemQty"].ToString());
                row.CreateCell(38).SetCellValue(dtRow["CustomerReff"].ToString());
                row.CreateCell(39).SetCellValue(dtRow["PartGrossWeight"].ToString());
                row.CreateCell(40).SetCellValue(dtRow["ChargesDiscountAmount"].ToString());
                row.CreateCell(41).SetCellValue(dtRow["BECode"].ToString());
                row.CreateCell(42).SetCellValue(dtRow["OrderCLSCode"].ToString());
                row.CreateCell(43).SetCellValue(dtRow["Profile"].ToString());
                row.CreateCell(44).SetCellValue(dtRow["UnitPrice"].ToString());
                row.CreateCell(45).SetCellValue(dtRow["OMID"].ToString());
                row.CreateCell(46).SetCellValue(dtRow["ReturnToVendor"].ToString());
                row.CreateCell(47).SetCellValue(dtRow["HSID"].ToString());
                row.CreateCell(48).SetCellValue(dtRow["CommodityID"].ToString());
                row.CreateCell(49).SetCellValue(dtRow["PartsID"].ToString());
                row.CreateCell(50).SetCellValue(dtRow["Remark"].ToString());
                row.CreateCell(51).SetCellValue(dtRow["SOS"].ToString());
            }

            //Write the Workbook to a memory stream
            MemoryStream output = new MemoryStream();
            workbook.Write(output);

            //Return the result to the end user
            return File(output.ToArray(),   //The binary data of the XLS file
             "application/vnd.ms-excel",//MIME type of Excel files
             "ListCATInvoice.xlsx");    //Suggested file name in the "Save as" dialog which will be displayed to the end user
        }
        private IRow CreateHeaderRowInvoice(ISheet sheet)
        {
            var headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("No");
            headerRow.CreateCell(1).SetCellValue("Invoice No");
            headerRow.CreateCell(2).SetCellValue("Invoice Date");
            headerRow.CreateCell(3).SetCellValue("JCode");
            headerRow.CreateCell(4).SetCellValue("Store Number");
            headerRow.CreateCell(5).SetCellValue("Shipping Instruction ID");
            headerRow.CreateCell(6).SetCellValue("Total Amount");
            headerRow.CreateCell(7).SetCellValue("Total FOB");
            headerRow.CreateCell(8).SetCellValue("Is Hazardous");
            headerRow.CreateCell(9).SetCellValue("Service Charges");
            headerRow.CreateCell(10).SetCellValue("Core Deposit");
            headerRow.CreateCell(11).SetCellValue("Other Charges");
            headerRow.CreateCell(12).SetCellValue("Freight Charges");
            headerRow.CreateCell(13).SetCellValue("Shipping ID ASN");
            headerRow.CreateCell(14).SetCellValue("Agreement Type");
            headerRow.CreateCell(15).SetCellValue("Vetting Route");
            headerRow.CreateCell(16).SetCellValue("Survey Date");
            headerRow.CreateCell(17).SetCellValue("Status");
            headerRow.CreateCell(18).SetCellValue("SOS");
            headerRow.CreateCell(19).SetCellValue("HPL Receipt Date");
            headerRow.CreateCell(20).SetCellValue("is Display");
            headerRow.CreateCell(21).SetCellValue("DA");
            headerRow.CreateCell(22).SetCellValue("Case No");
            headerRow.CreateCell(23).SetCellValue("Shipping ID ASN");
            headerRow.CreateCell(24).SetCellValue("Case Type");
            headerRow.CreateCell(25).SetCellValue("Case Description");
            headerRow.CreateCell(26).SetCellValue("Weight KG");
            headerRow.CreateCell(27).SetCellValue("Length CM");
            headerRow.CreateCell(28).SetCellValue("Wide CM");
            headerRow.CreateCell(29).SetCellValue("Height CM");
            headerRow.CreateCell(30).SetCellValue("Route ID");
            headerRow.CreateCell(31).SetCellValue("Prim PSO");
            headerRow.CreateCell(32).SetCellValue("Parts Number");
            headerRow.CreateCell(33).SetCellValue("COO");
            headerRow.CreateCell(34).SetCellValue("COO Description");
            headerRow.CreateCell(35).SetCellValue("Invoice Item No");
            headerRow.CreateCell(36).SetCellValue("Parts Description Short");
            headerRow.CreateCell(37).SetCellValue("Invoice Item Qty");
            headerRow.CreateCell(38).SetCellValue("Customer Reff");
            headerRow.CreateCell(39).SetCellValue("Part Gross Weight");
            headerRow.CreateCell(40).SetCellValue("Charges Discount Amount");
            headerRow.CreateCell(41).SetCellValue("BE Code");
            headerRow.CreateCell(42).SetCellValue("Order CLS Code");
            headerRow.CreateCell(43).SetCellValue("Profile");
            headerRow.CreateCell(44).SetCellValue("Unit Price");
            headerRow.CreateCell(45).SetCellValue("OMID");
            headerRow.CreateCell(46).SetCellValue("Return To Vendor");
            headerRow.CreateCell(47).SetCellValue("HSID");
            headerRow.CreateCell(48).SetCellValue("CommodityID");
            headerRow.CreateCell(49).SetCellValue("PartsID");
            headerRow.CreateCell(50).SetCellValue("Remark");
            headerRow.CreateCell(51).SetCellValue("SOS");

            return headerRow;
        }
    }
}