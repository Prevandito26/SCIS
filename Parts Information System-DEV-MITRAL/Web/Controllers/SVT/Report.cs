using App.Data.Domain.EMCS;
using App.Data.Domain;
using App.Data.Domain.POST;
using App.Web.Models.SVT;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using App.Data.DTO.SVT;
using App.Framework.Mvc;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.IO;
using DocumentFormat.OpenXml;
using Org.BouncyCastle.Ocsp;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {

        #region View
        public ActionResult Report()
        {
            ViewBag.Title = "Report";
            List<Data.DTO.SVT.OptionDTO> Regions = Service.SVT.BranchService.GetAreaOptions();
            IEnumerable<SelectListItem> Area = from value in Regions
                                               group value by value.Value into g
                                               select new SelectListItem
                                               {
                                                   Text = g.Max(p => p.Text),
                                                   Value = g.Max(p => p.Value),
                                                   //Group = new SelectListGroup { Name = value.Type },
                                                   Selected = false,
                                               };
            List<SelectListItem> Region = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "-- All --", Selected = true, },
            };
            List<SelectListItem> Branch = new List<SelectListItem>()
            {
                new SelectListItem() { Text =  "-- All --", Value = "", Selected = true,},
            };
            List<SelectListItem> Category = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Trade", Selected = true, Value = "trade"},
                new SelectListItem() { Text = "Non-Trade", Selected = false, Value = "nonTrade"},
            };
            List<SelectListItem> Years = Enumerable.Range(2018, DateTime.Now.Year+1-2018)
                                        .OrderByDescending(year => year)
                                        .Select(year => new SelectListItem
                                      {
                                          Text = year.ToString(),
                                          Value = year.ToString(),
                                          Selected = year == DateTime.Now.Year
                                      })
                                      .ToList();

            ViewBag.Area = Area;
            ViewBag.Region = Region;
            ViewBag.Branch = Branch;
            ViewBag.Category = Category;
            ViewBag.Year = Years;
            return View();
        }

        public JsonResult AssessmentBranchDatatable(DatatableRequestModel req)
        {
            List<string> Branches = new List<string>();

            if (req?.filters != null)
            {
                var branchFilter = req.filters.FirstOrDefault(f => f.name == "Branch")?.value;
                if (!string.IsNullOrEmpty(branchFilter))
                {
                    Branches.Add(branchFilter);
                }
            }

            if(Branches.Count <= 0 && !HasAccess(new string[] { "SVTSRM", "SVTSRMLead"}))
            {
                Branches.AddRange(GetUserBranchCode());
            }

            var result = Service.SVT.AssessmentService.GetAssessmentsAndBranch(req.length, req.start, Branches, req.search.value ?? "strategic");
            var allresult = Service.SVT.AssessmentService.GetAssessmentsAndBranch(-1, -1, Branches, req.search.value ?? "strategic");

            RespondModel<Assessments> respond = new RespondModel<Assessments>();
            respond.draw = req.draw;
            respond.recordsTotal = allresult.Count;
            respond.recordsFiltered = allresult.Count;
            respond.data = result;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AssessmentSLADatatable(DatatableRequestModel req)
        {
            List<string> Branches = new List<string>();
            List<string> Years = new List<string>();

            if (req?.filters != null)
            {
                var branchFilters = req.filters
                    .Where(f => f.name == "Branch" && !string.IsNullOrWhiteSpace(f.value))
                    .Select(f => f.value.Trim());

                Branches.AddRange(branchFilters);

                var yearFilters = req.filters
                    .Where(f => f.name == "Year" && !string.IsNullOrWhiteSpace(f.value))
                    .Select(f => f.value.Trim());

                Years.AddRange(yearFilters);
            }

            var result = Service.SVT.AssessmentService.GetAssessmentsAndSLA(
                req?.start ?? 0,
                req?.length ?? 10,
                "strategic",
                Branches,
                Years
            );
            var all = Service.SVT.AssessmentService.GetAssessmentsAndSLA(null, null, "strategic");

            RespondModel<AssessmentSLADTO> respond = new RespondModel<AssessmentSLADTO>();
            respond.draw = req.draw;
            respond.recordsTotal = all.Count;
            respond.recordsFiltered = all.Count;
            respond.data = result;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Top10VendorDatatable(DatatableRequestModel req)
        {
            var result = Service.SVT.StrategicVendorService.GetTop10Vendor();

            RespondModel<Top10VendorDTO> respond = new RespondModel<Top10VendorDTO>();
            respond.draw = req.draw;
            respond.recordsTotal = result.Count;
            respond.recordsFiltered = result.Count;
            respond.data = result;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VendorNonActiveDatatable(DatatableRequestModel req)
        {
            var count = Service.SVT.StrategicVendorService.GetVendorNonActiveCount();
            var filteredResult = Service.SVT.StrategicVendorService.GetVendorNonActive(req.start, req.length);

            RespondModel<VendorNonActiveDTO> respond = new RespondModel<VendorNonActiveDTO>();
            respond.draw = req.draw;
            respond.recordsTotal = count;
            respond.recordsFiltered = count;
            respond.data = filteredResult;

            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult BranchUsageVendor(string VendorId)
        {
            ViewBag.VendorId = VendorId;
            return View();
        }

        [HttpPost]
        public JsonResult BranchUsageVendorDatatable(string VendorId, DatatableRequestModel req)
        {
            return Json(new { 
                Status = 0, Msg = VendorId, 
                data = new Branch[] { 
                    new Branch { BusinessArea = "0Z02", Name = "Central Service", Category = "A", Type = "branch" },
                    new Branch { BusinessArea = "4NW1", Name = "Nationwide", Category = "Nationwide", Type = "branch" },
                    new Branch { BusinessArea = "0A10", Name = "Jakarta", Category = "A", Type = "branch" }
                },
                draw = req.draw
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExportVendorNonActive()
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
                        CreateCell("Company Code"),
                        CreateCell("Name"),
                        CreateCell("Last Transaction Date")
                    );
                    sheetData.Append(headerRow);

                    // Add Data Rows

                    var data = Service.SVT.StrategicVendorService.GetVendorNonActive(null, null);
                    int index = 1;

                    // Track column widths
                    int[] columnWidths = new int[11]; // Array to track the max length of each column

                    foreach (var item in data)
                    {
                        DocumentFormat.OpenXml.Spreadsheet.Row dataRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                        dataRow.Append(
                            CreateCell(index.ToString()),
                            CreateCell(item?.VendorId),
                            CreateCell(item?.CompanyCode.ToString()),
                            CreateCell(item?.Name),
                            CreateCell(null)
                        );
                        sheetData.Append(dataRow);
                        index++;

                        // Update column widths based on data
                        UpdateColumnWidths(columnWidths, index.ToString(), item?.VendorId, item?.CompanyCode.ToString(), item?.Name, null);
                    }

                    // Apply borders to all cells
                    ApplyBordersToCells(workbookPart, sheetData);

                    // Apply column widths to the sheet
                    ApplyColumnWidths(worksheetPart, columnWidths);

                    // Save the document
                    workbookPart.Workbook.Save();
                }

                // Return the Excel file as a byte array
                return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "VendorNonActive.xlsx");
            }
        }
    }
}