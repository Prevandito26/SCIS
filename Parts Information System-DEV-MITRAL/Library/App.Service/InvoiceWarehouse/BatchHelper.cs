using App.Data.Domain;
using App.Data.Domain.IW;
using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using AutoMapper;
using LinqKit;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace App.Service.InvoiceWarehouse
{
    public class BatchHelper : IBatchHelper
    {
        private readonly InvoiceWarehouseContext _context;
        public BatchHelper(InvoiceWarehouseContext context)
        {
            _context = context;
        }
        public List<BatchesDTO> GetBatches(InvoiceWarehouseFilterRequest param)
        {
            Expression<Func<Batches, bool>> whereCondition = s => s.IsActive == true;
            var dbResult = _context.Batches.Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalInvoice);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalInvoice);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition
            var result = Mapper.Map<List<BatchesDTO>>(dbResult.ToList());
            return result;
        }

        public List<DetailInvoiceListDTO> GetAllInvoices()
        {
            #region whereCondition
            var result = new List<DetailInvoiceListDTO>();
            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            whereCondition = whereCondition
            .And(s => (s.Status == 1 || s.Status == 3))
            .And(s => s.Files.Any(y => (y.FilesStatus == 10 || y.FilesStatus == 11) && s.Status != -1));
            #endregion whereCondition
            var dbResult = _context.Document.Where(whereCondition);
            result = Mapper.Map<List<DetailInvoiceListDTO>>(dbResult.ToList());
            return result;
        }

        public List<DetailInvoiceListDTO> GetDetailInvoiceList(InvoiceWarehouseFilterRequest param)
        {
            var result = new List<DetailInvoiceListDTO>();

            #region whereCondition
            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            whereCondition = whereCondition
            .And(s => s.BatchId == param.BatchID && (s.Status == 1 || s.Status == 3))
            .And(s => s.Files.Any(y => (y.FilesStatus == 10 || y.FilesStatus == 11) && s.Status != -1));
            #endregion whereCondition
            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);
            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmount);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmount);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition
            result = Mapper.Map<List<DetailInvoiceListDTO>>(dbResult.ToList());
            return result;
        }
        public string GetTitleById(GetInvoiceFinanceRequest param)
        {
            var result = string.Empty;
            if(param.TabStatus == "batch")
            {
                result = _context.Batches.Find(param.ID).Title;
            }
            else
            {
                result = _context.Document.Find(param.ID).DocumentNumber;
            }
            
            return result;
        }

        public IWorkbook GenerateSummaryGlAccount(GetInvoiceFinanceRequest param)
        {
            IWorkbook workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet("Summary GL Account");
            int numberRow = 2;
            var rowHeader = sheet.CreateRow(numberRow);

            XSSFCellStyle defaultStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            defaultStyle.BorderBottom = BorderStyle.Thin;
            defaultStyle.BorderTop = BorderStyle.Thin;
            defaultStyle.BorderLeft = BorderStyle.Thin;
            defaultStyle.BorderRight = BorderStyle.Thin;

            //header
            var font = workbook.CreateFont();
            font.IsBold = true;
            var style = workbook.CreateCellStyle();
            style.SetFont(font);

            ICell c1 = rowHeader.CreateCell(1);
            c1.SetCellValue("No");
            c1.CellStyle = defaultStyle;

            ICell c2 = rowHeader.CreateCell(2);
            c2.SetCellValue("ID Vendor");
            c2.CellStyle = defaultStyle;

            ICell c3 = rowHeader.CreateCell(3);
            c3.SetCellValue("Nomor Invoice");
            c3.CellStyle = defaultStyle;

            ICell c4 = rowHeader.CreateCell(4);
            c4.SetCellValue("No Contract");
            c4.CellStyle = defaultStyle;

            ICell c5 = rowHeader.CreateCell(5);
            c5.SetCellValue("Invoice Date");
            c5.CellStyle = defaultStyle;

            ICell c6 = rowHeader.CreateCell(6);
            c6.SetCellValue("Description Item");
            c6.CellStyle = defaultStyle;

            ICell c7 = rowHeader.CreateCell(7);
            c7.SetCellValue("IO Number");
            c7.CellStyle = defaultStyle;

            ICell c8 = rowHeader.CreateCell(8);
            c8.SetCellValue("GL Account");
            c8.CellStyle = defaultStyle;

            ICell c9 = rowHeader.CreateCell(9);
            c9.SetCellValue("Cost Center");
            c9.CellStyle = defaultStyle;

            ICell c10 = rowHeader.CreateCell(10);
            c10.SetCellValue("Amount");
            c10.CellStyle = defaultStyle;
            //end header

            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            whereCondition = param.TabStatus == "batch" ? whereCondition.And(s => s.BatchId == param.ID) : whereCondition.And(s => s.DocumentID == param.ID);
            var dataList = _context.Document.Where(whereCondition).Include(y => y.PricingDetail).ToList();

            if (dataList.Any())
            {
                foreach (var data in dataList)
                {
                    numberRow++;
                    foreach(var detailPrice in data.PricingDetail) {
                        var rowData = sheet.CreateRow(numberRow);
                        ICell d1 = rowData.CreateCell(1);
                        d1.SetCellValue(numberRow - 2);
                        d1.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(1);

                        ICell d2 = rowData.CreateCell(2);
                        d2.SetCellValue(data?.CreatedBy);
                        d2.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(2);

                        ICell d3 = rowData.CreateCell(3);
                        d3.SetCellValue(data?.InvoiceNumber);
                        d3.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(3);

                        ICell d4 = rowData.CreateCell(4);
                        d4.SetCellValue(data?.ContractNumber);
                        d4.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(4);

                        ICell d5 = rowData.CreateCell(5);
                        d5.SetCellValue(data?.InvoiceDate?.ToString("dd/MM/yyyy"));
                        d5.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(5);

                        ICell d6 = rowData.CreateCell(6);
                        d6.SetCellValue(detailPrice?.Description);
                        d6.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(6);

                        string txt = detailPrice?.IONumber;
                        int dashIndex = 0;
                        string resultSbstr = string.Empty;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d7 = rowData.CreateCell(7);
                        d7.SetCellValue(resultSbstr);
                        d7.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(7);

                        txt = detailPrice?.GLAccount;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d8 = rowData.CreateCell(8);
                        d8.SetCellValue(resultSbstr);
                        d8.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(8);

                        txt = detailPrice?.CostCenter;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d9 = rowData.CreateCell(9);
                        d9.SetCellValue(resultSbstr);
                        d9.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(9);

                        ICell d10 = rowData.CreateCell(10);
                        d10.SetCellValue(String.Format(new System.Globalization.CultureInfo("id-ID"), "{0:C}", detailPrice?.Amount));
                        d10.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(10);
                    }
                }
            }
            return workbook;
        }
    }
}
