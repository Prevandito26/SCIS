using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.Domain.IW;
using App.Data.DTO.SVT;
using App.Domain;
using App.Framework.Mvc;
using App.Service.SVT;
using App.Web.App_Start;
using App.Web.Models.SVT;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Windows.Interop;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {
        #region View
        public ActionResult ExportRawData()
        {
            if (!HasAccess(new string[] { "Administrator", "SVTSRM" })) return RedirectToAction("NoAccess");
            
            ViewBag.Title = "Export Raw Data";
            ViewBag.Vendor = new List<SelectListItem>();
            ViewBag.Plant = new List<SelectListItem>();

            return View();
        }
        #endregion

        #region Datatables
        public JsonResult ExportRawDatatable(DatatableRequestModel req)
        {
            List<string> VendorId = new List<string>();
            List<string> BusinessArea = new List<string>();
            DateTime StartDate = new DateTime();
            DateTime EndDate = new DateTime();

            if (req?.filters != null)
            {
                VendorId = req.filters?.FirstOrDefault(f => f.name == "Vendor")?.value?.Split(',')?.Select(s => s.Trim()).ToList() ?? new List<string>();
                BusinessArea = req.filters?.FirstOrDefault(f => f.name == "Plant")?.value?.Split(',')?.Select(s => s.Trim()).ToList() ?? new List<string>();

                StartDate = DateTime.ParseExact(req.filters.FirstOrDefault(f => f.name == "StartDate")?.value, "yyyy-MM-dd", null);
                EndDate = DateTime.ParseExact(req.filters.FirstOrDefault(f => f.name == "EndDate")?.value, "yyyy-MM-dd", null);
            }

            RespondModel<TransactionDetail> respond = new RespondModel<TransactionDetail>();
            var dataCount = Service.SVT.TransactionService.GetListCount(VendorId, StartDate, EndDate, BusinessArea);
            var filteredData = Service.SVT.TransactionService.GetList(req.start, req.length, VendorId, StartDate, EndDate, BusinessArea);
            respond.draw = req.draw;
            respond.recordsTotal = dataCount;
            respond.recordsFiltered = dataCount;
            respond.data = filteredData;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public JsonResult GetVendorsByName(string Name)
        {
            List<Vendors> Vendors = Service.SVT.TransactionService.GetVendorsByName(Name);
            var options = from value in Vendors
                          select new
                          {
                              text = value.Name,
                              id = value.VendorId,
                              Selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetVendors()
        {
            List<Vendors> Vendors = Service.SVT.TransactionService.GetVendors();
            IEnumerable<SelectListItem> options = from value in Vendors
                                                  select new SelectListItem
                                                  {
                                                      Text = value.Name,
                                                      Value = value.VendorId,
                                                      Selected = false,
                                                  };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllRegions()
        {
            List<BranchDTO> Regions = Service.SVT.BranchService.GetList();
            IEnumerable<SelectListItem> options = from value in Regions
                                                  select new SelectListItem
                                                  {
                                                      Text = $"{value.Name} - {"1" + value.BusinessArea.Substring(1)}",
                                                      Value = value.BusinessArea,
                                                      Selected = false,
                                                  };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPlantByName(string Name)
        {
            List<Branch> Vendors = Service.SVT.BranchService.GetBranchesByName(Name);
            var options = from value in Vendors
                          select new
                          {
                              text = value.BusinessArea + " - " +value.Name,
                              id = value.BusinessArea,
                              Selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExportToExcel(string VendorId, string BusinessArea, string StartDate, string EndDate)
        {
            // Initialize the MemoryStream
            using (var memoryStream = new MemoryStream())
            {
                // Create an Excel Document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
                {
                    // Create Workbook and Worksheet
                    var workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();
                    var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet(new SheetData());

                    // Add Sheets to the Workbook
                    Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                    Sheet sheet = new Sheet
                    {
                        Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Report"
                    };
                    sheets.Append(sheet);

                    // Get the SheetData (data to be written into the sheet)
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                    // Create the Header Row
                    DocumentFormat.OpenXml.Spreadsheet.Row headerRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                    headerRow.Append(
                        CreateCell("No"),
                        CreateCell("Vendor ID"),
                        CreateCell("Vendor Name"),
                        CreateCell("Company Code"),
                        CreateCell("Plant"),
                        CreateCell("Doc Number"),
                        CreateCell("Clearing Doc"),
                        CreateCell("Date"),
                        CreateCell("Text"),
                        CreateCell("Currency"),
                        CreateCell("Amount")
                    );
                    sheetData.Append(headerRow);

                    // Add Data Rows
                    var startDate = string.IsNullOrEmpty(StartDate) ? (DateTime?)null : DateTime.Parse(StartDate);
                    var endDate = string.IsNullOrEmpty(EndDate) ? (DateTime?)null : DateTime.Parse(EndDate);

                    List<string> ListVendor = new List<string>();
                    if(!string.IsNullOrEmpty(VendorId)) ListVendor = VendorId.Split(',').Select(s => s.Trim()).ToList();

                    List<string> ListBusinessArea = new List<string>();
                    if (!string.IsNullOrEmpty(BusinessArea)) ListBusinessArea = BusinessArea.Split(',').Select(s => s.Trim()).ToList();

                    var data = Service.SVT.TransactionService.GetList(null, null, ListVendor, startDate, endDate, ListBusinessArea);
                    int index = 1;

                    // Track column widths
                    int[] columnWidths = new int[11]; // Array to track the max length of each column

                    foreach (var item in data)
                    {
                        DocumentFormat.OpenXml.Spreadsheet.Row dataRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                        dataRow.Append(
                            CreateCell(index.ToString()),
                            CreateCell(item?.VendorId),
                            CreateCell(item?.Vendor?.Name),
                            CreateCell(item?.CompanyCode),
                            CreateCell(item?.BusinessArea.Replace("0", "1") + " - " + item?.Branch?.Name),
                            CreateCell(item?.DocumentNumber),
                            CreateCell(item?.ClearingDocument),
                            CreateCell(item?.Date.ToString("yyyy-MM-dd") ?? null),
                            CreateCell(item?.Text),
                            CreateCell(item?.Currency),
                            CreateCell(item?.Amount.ToString(), true)
                        );
                        sheetData.Append(dataRow);
                        index++;

                        // Update column widths based on data
                        UpdateColumnWidths(columnWidths, index.ToString(), item?.VendorId, item?.Vendor?.Name, item?.CompanyCode,
                            item?.BusinessArea.Replace("0", "1") + " - " + item?.Branch?.Name, item?.DocumentNumber,
                            item?.ClearingDocument, item?.Date.ToString("yyyy-MM-dd"), item?.Text, item?.Currency, item?.Amount.ToString());
                    }

                    // Apply borders to all cells
                    ApplyBordersToCells(workbookPart, sheetData);

                    // Apply column widths to the sheet
                    ApplyColumnWidths(worksheetPart, columnWidths);

                    // Save the document
                    workbookPart.Workbook.Save();
                }

                // Return the Excel file as a byte array
                return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportRawData.xlsx");
            }
        }

        private Cell CreateCell(string value, bool isNumber = false)
        {
            return new Cell
            {
                DataType = isNumber ? CellValues.Number : CellValues.String,
                CellValue = new CellValue(value),
                StyleIndex = isNumber ? 2U : 0U  // Apply number format for numeric values
            };
        }

        private void ApplyBordersToCells(WorkbookPart workbookPart, SheetData sheetData)
        {
            // Create the border definition
            var border = new Borders(new DocumentFormat.OpenXml.Spreadsheet.Border(
                new DocumentFormat.OpenXml.Spreadsheet.LeftBorder() { Style = BorderStyleValues.Thin },
                new DocumentFormat.OpenXml.Spreadsheet.RightBorder() { Style = BorderStyleValues.Thin },
                new DocumentFormat.OpenXml.Spreadsheet.TopBorder() { Style = BorderStyleValues.Thin },
                new DocumentFormat.OpenXml.Spreadsheet.BottomBorder() { Style = BorderStyleValues.Thin })
            );

            // Apply border style to each cell in the SheetData
            foreach (var row in sheetData.Elements<DocumentFormat.OpenXml.Spreadsheet.Row>())
            {
                foreach (var cell in row.Elements<Cell>())
                {
                    // Apply style to cell
                    cell.StyleIndex = 1;  // Set style index for border application
                }
            }

            // Create and attach Stylesheet (styles part) to WorkbookPart
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = new Stylesheet(
                new DocumentFormat.OpenXml.Spreadsheet.Fonts(new DocumentFormat.OpenXml.Spreadsheet.Font(new DocumentFormat.OpenXml.Spreadsheet.FontSize() { Val = 10 })),  // Add default font
                new Fills(new Fill(new PatternFill() { PatternType = PatternValues.None })),  // No background fill
                border,  // Add borders
                new CellFormats(new CellFormat() { BorderId = 0 })  // Apply border style to cell format
            );

            stylesPart.Stylesheet.Save();
        }

        private void UpdateColumnWidths(int[] columnWidths, params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] != null && values[i].Length > columnWidths[i])
                {
                    columnWidths[i] = values[i].Length;  // Update the column width with the max length found
                }
            }
        }

        private void ApplyColumnWidths(WorksheetPart worksheetPart, int[] columnWidths)
        {
            // Create the Columns element to specify column widths
            DocumentFormat.OpenXml.Spreadsheet.Columns columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();
            for (int i = 0; i < columnWidths.Length; i++)
            {
                if (columnWidths[i] > 0)
                {
                    columns.Append(new DocumentFormat.OpenXml.Spreadsheet.Column()
                    {
                        Min = (UInt32Value)(uint)(i + 1), // Cast to UInt32Value
                        Max = (UInt32Value)(uint)(i + 1), // Cast to UInt32Value
                        Width = (double)(columnWidths[i] + 2), // Column width should be a double, casting it
                        CustomWidth = true
                    });
                }
            }
            worksheetPart.Worksheet.InsertAt(columns, 0);  // Insert columns at the beginning of the worksheet
        }
    }
}