using App.Data.Domain.EMCS;
using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web.Mvc;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController
    {
        public ActionResult ReportDashboard()
        {
            return View("Report/Dashboard");
        }

        public ActionResult ReportInvoiceList()
        {
            return View("Report/InvoiceList");
        }

        [HttpPost]
        public ActionResult GetDataDashboard(InvoiceWarehouseFilterRequest request)
        {
            try
            {
                var dbResult = _documentHelper.GetDocumentListForReport(request);
                var dataNumberOfInvoice = NumberOfInvoiceDashboard(dbResult);
                decimal totalNumberOfInvoice = dataNumberOfInvoice.Sum(x => x.Value);
                var dataNumberOfInvoiceThousands = NumberOfInvoiceDashboardThousand(dbResult);
                decimal totalNumberOfInvoiceThousands = dataNumberOfInvoiceThousands.Sum(x => x.Value);
                DashboardDataDto response = new DashboardDataDto
                {
                    NumberOfInvoice = dataNumberOfInvoice,
                    NumberOfInvoiceThousands = dataNumberOfInvoiceThousands,
                    LinesInvoiceCompleted = InvoiceCountCompleted(dbResult,GetEnumDescription(StatusDescriptionReport.Completed)),
                    LinesInvoiceSubmitToFinance = InvoiceCountCompleted(dbResult, GetEnumDescription(StatusDescriptionReport.SubmittedToFinance)),
                    PieInvoiceCompleted = InvoiceCompletedPie(dbResult),
                    TotalNumberOfInvoice = totalNumberOfInvoice,
                    TotalNumberOfInvoiceThousands = totalNumberOfInvoiceThousands
                };
                return Json(new { status = true, data = response });
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        private List<DashboardDataItemDto> InvoiceCompletedPie(List<DocumentDTO> datas)
        {
            return datas.Where(x => x?.Status == (int)DocStatus.Completed).GroupBy(c => c.TotalAmount)
                                       .OrderByDescending(group => group.Key)
                                       .SelectMany((group, index) => group.Select((company, innerIndex) =>
                                       new
                                       {
                                           CompanyName = (index < 4) ? company.CompanyName : "Other",
                                           TotalAmount = company.TotalAmount
                                       }))
                                       .GroupBy(c => c.CompanyName)
                                       .Select(group => new DashboardDataItemDto
                                       {
                                           Label = group.Key,
                                           Value = group.Sum(c => c.TotalAmount) ?? 0,
                                           ShortValue = GetShortenedNumber(group.Sum(c => c.TotalAmount) ?? 0,true)
                                       }).ToList();
        }

        private List<DashboardDataItemDto> InvoiceCountCompleted(List<DocumentDTO> datas,string status)
        {
            return datas.Where(x => x.StatusDescriptionReport == status)
                .GroupBy(x => new {
                    Month = x.InvoiceDate?.Month,
                    Year = x.InvoiceDate?.Year,
                    LabelGroup = x.InvoiceDate?.ToString("MMM yy")
                })
                .Select(y => new DashboardDataItemDto
                {
                    Year = y.Key.Year,
                    Month = y.Key.Month,
                    Value = y.Count(),
                    Label = y.Key.LabelGroup
                }).ToList();
        }

        private List<DashboardDataItemDto> NumberOfInvoiceDashboard(List<DocumentDTO> datas)
        {
            return new List<DashboardDataItemDto>()
            {
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.NeedVerification),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedVerification)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.NeedApproval),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedApproval)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.ActionNeededRevison),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededRevison)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.SubmittedToFinance),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.SubmittedToFinance)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.Completed),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Completed)))
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.Rejected),
                    Value = datas.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Rejected)))
                }
            };
        }

        private List<DashboardDataItemDto> NumberOfInvoiceDashboardThousand(List<DocumentDTO> datas)
        {
            return new List<DashboardDataItemDto>()
            {
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.NeedVerification),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedVerification))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.NeedApproval),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedApproval))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.ActionNeededRevison),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededRevison))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.SubmittedToFinance),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.SubmittedToFinance))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.Completed),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Completed))).Sum(y => y.TotalAmount) ?? 0
                },
                new DashboardDataItemDto()
                {
                    Label = GetEnumDescription(StatusDescriptionReport.Rejected),
                    Value = datas.Where(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Rejected))).Sum(y => y.TotalAmount) ?? 0
                }
            };
        }

        [HttpPost]
        public ActionResult GetDataReport(InvoiceWarehouseFilterRequest request)
        {
            try
            {
                var dbResult = _documentHelper.GetDocumentListForReport(request);
                var mapper = Mapper.Map<List<DocumentViewModel>>(dbResult);

                DashboardDocumentViewModel countData = new DashboardDocumentViewModel
                {
                    TotalNeedVerification = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedVerification))),
                    TotalWaitingForApproval = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedApproval))),
                    TotalWaitingForRevision = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededRevison))),
                    TotalActionNeeded = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy))),
                    TotalSubmittedToFinance = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.SubmittedToFinance))),
                    TotalCompleted = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Completed))),
                    TotalRejected = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Rejected))),
                    TotalInvoice = mapper.Count()
                };

                var list = JsonConvert.SerializeObject(new { data = mapper, other = countData }, Formatting.None);
                return Content(list, "application/json");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult GetCountDataReport(InvoiceWarehouseFilterRequest param)
        {
            var dbResult = _documentHelper.GetDocumentListForReport(param);
            var mapper = Mapper.Map<List<DocumentViewModel>>(dbResult);
            DashboardDocumentViewModel countData = new DashboardDocumentViewModel
            {
                TotalNeedVerification = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedVerification))),
                TotalWaitingForApproval = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.NeedApproval))),
                TotalWaitingForRevision = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededRevison))),
                TotalActionNeeded = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy))),
                TotalSubmittedToFinance = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.SubmittedToFinance))),
                TotalCompleted = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Completed))),
                TotalRejected = mapper.Count(x => x.StatusDescriptionReport.Equals(GetEnumDescription(StatusDescriptionReport.Rejected))),
                TotalInvoice = mapper.Count()
            };

            return Json(countData);
        }

        [HttpPost]
        public ActionResult DownloadErportExcelDocumentList(InvoiceWarehouseFilterRequest param)
        {
            var workbook = _documentHelper.GenerateExcelDocumentList(param,true);
            string excelFile = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                var fileBytes = stream.ToArray();
                var contentDisposition = new ContentDisposition
                {
                    FileName = "Document-List.xlsx",
                    Inline = false
                };

                Response.Headers.Add("Content-Disposition", contentDisposition.ToString());
                Response.Headers.Add("Content-Type", excelFile);
                stream.Close();
                return File(fileBytes, excelFile);
            }
        }
    }
}