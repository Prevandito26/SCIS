using App.Data;
using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.Domain.EMP;
using App.Data.Domain.IW;
using App.Data.Domain.IW.Request;
using App.Data.Domain.PR;
using App.Data.DTO.IW;
using App.Domain;
using App.Framework.Mvc.UI;
using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using ICSharpCode.SharpZipLib.Zip;
using LinqKit;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static App.Data.DTO.IW.EnumCustomHelper;
using App.Service.PR;


namespace App.Service.InvoiceWarehouse
{
    public class DocumentHelper : IDocumentHelper
    {
        private readonly InvoiceWarehouseContext _context;
        private readonly EmployeeMasterContext _employeeMasterContext;
        private readonly EfDbContext _efDbContext;
        private readonly Random _random;
        private readonly IBatchHelper _batchHelper;
        private readonly double ConstCurrentCurrencyUsdToIdr = (double)15655;
        private double _currentCurrencyUsdToIdr = 0;
        private readonly string baseUrl = ConfigurationManager.AppSettings["IWHosrUrl"];

        private readonly GetDataPR _serviceDataPR = new GetDataPR();

        public DocumentHelper(InvoiceWarehouseContext context, EmployeeMasterContext employeeMasterContext, EfDbContext efDbContext, Random random, IBatchHelper batchHelper)
        {
            _context = context;
            _employeeMasterContext = employeeMasterContext;
            _efDbContext = efDbContext;
            _random = random;
            _batchHelper = batchHelper;
            //var currency = Convert.ToDouble(GetCurrencyRate().UKURS.ToString().Replace(".","").Replace(",",""));
            var currency = Convert.ToDouble(GetCurrencyRate().UKURS) * 1000;
            _currentCurrencyUsdToIdr = currency == 0 ? ConstCurrentCurrencyUsdToIdr : currency;
        }

        public EmployeeMaster GetEmployeeMaster(string userId)
        {
            var employeeList = _employeeMasterContext.EmployeeMaster.FirstOrDefault(x => x.Email == userId);
            return employeeList;
        }

        public List<FileAssigneeDTO> GetFileAssignees(string userId)
        {
            var filesAssignee = _context.FileAssignee.Where(x => x.EmployeeId == userId).ToList();
            return Mapper.Map<List<FileAssigneeDTO>>(filesAssignee);
        }

        public List<DocumentDTO> GetDocumentListYardLeader(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            var filesAssignee = _context.FileAssignee.Where(x => x.EmployeeId == param.UserID).Select(x => x.FilesId).ToList();
            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            if (param.UserRole.Contains(UserRoles.IW_Yard_Leader.ToString()) && !param.IsCounter)
            {
                // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum

                int status = Convert.ToInt32(FileStatus.NeedApprovalYardLeader);
                if (param.TabStatus > 0 && (param.StatusIds == null))
                {
                    if (param.TabStatus == 1)
                    {
                        whereCondition = whereCondition.And(s => s.Files.Any(y => y.FilesStatus == status && filesAssignee.Contains(y.FilesId)) && s.Status != -1);
                    }
                }
                else
                    whereCondition = whereCondition.And(s => s.Files.Any(y =>
                    (y.FilesStatus == status && filesAssignee.Contains(y.FilesId)) && s.Status != -1));

                if (param?.StatusIds?.Any() ?? false)
                {
                    whereCondition = whereCondition.And(s => s.Files.Any(y =>
                        (param.StatusIds.Contains(1) && (y.FilesStatus == status && filesAssignee.Contains(y.FilesId))) && s.Status != -1 ||
                        (param.StatusIds.Contains(2) && (y.RevisedByEmployeeId == param.UserID)) && s.Status != -1 ||
                        (param.StatusIds.Contains(3) && (y.RejectedByEmployeeId == param.UserID)) && s.Status == -1));
                }
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentListWarehousePIC(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            int status = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            if (param.UserRole.Contains(UserRoles.IW_Warehouse_PIC.ToString()) && !param.IsCounter)
            {
                // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum
                if (param.TabStatus > 0 && (param.StatusIds == null))
                {
                    //whereCondition = whereCondition.And(s => s.Files.Any(y =>
                    //    (param.TabStatus == 1 && (y.FilesStatus == status)) ||
                    //    (param.TabStatus == 2 && (y.RevisedByEmployeeId == param.UserID)) ||
                    //    (param.TabStatus == 3 && (y.RejectedByEmployeeId == param.UserID))));

                    if (param.TabStatus == 1)
                    {
                        whereCondition = whereCondition.And(s => s.Files.Any(y => y.FilesStatus == status) && s.Status != -1);
                    }
                    if (param.TabStatus == 2)
                    {
                        whereCondition = whereCondition.And(s => s.Files.Any(y => y.RevisedByEmployeeId == param.UserID) && s.Status != -1);
                    }
                    //if (param.TabStatus == 3)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RejectedByEmployeeId == param.UserID) && s.Status == -1);
                    //}
                }
                else
                {
                    whereCondition = whereCondition.And(s => s.Files.Any(y =>
                    (y.FilesStatus == status && s.Status != -1) ||
                    (y.RevisedByEmployeeId == param.UserID && s.Status != -1)));
                    //||
                    //(y.RejectedByEmployeeId == param.UserID && s.Status == -1)));
                }

                if (param?.StatusIds?.Any() ?? false)
                {
                    status = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
                    whereCondition = whereCondition.And(s => s.Files.Any(y =>
                        (param.StatusIds.Contains(1) && (y.FilesStatus == status && s.Status != -1)) ||
                        (param.StatusIds.Contains(2) && (y.RevisedByEmployeeId == param.UserID && s.Status != -1)) ||
                        (param.StatusIds.Contains(3) && (y.RejectedByEmployeeId == param.UserID && s.Status == -1))));
                }
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentListWarehouseManager(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            if (param.UserRole.Contains(UserRoles.IW_Warehouse_Manager.ToString()) && !param.IsCounter)
            {
                // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum

                int status = Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager);
                if (param.TabStatus > 0 && (param.StatusIds == null))
                {
                    //whereCondition = whereCondition.And(s => s.Files.Any(y =>
                    //    (param.TabStatus == 1 && (y.FilesStatus == status)) ||
                    //    (param.TabStatus == 2 && (y.RevisedByEmployeeId == param.UserID)) ||
                    //    (param.TabStatus == 3 && (y.RejectedByEmployeeId == param.UserID))));

                    if (param.TabStatus == 1)
                    {
                        whereCondition = whereCondition.And(s => s.Files.Any() && s.Files.Where(z => (z.IsActive ?? false)).All(y => y.FilesStatus == status) && s.Status != -1);
                    }
                    //if (param.TabStatus == 2)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RevisedByEmployeeId == param.UserID) && s.Status != -1);
                    //}
                    //if (param.TabStatus == 3)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RejectedByEmployeeId == param.UserID) && s.Status == -1);
                    //}
                }
                else
                    whereCondition = whereCondition.And(s =>
                    (s.Files.Any() && s.Files.Where(z => (z.IsActive ?? false)).All(y => (y.FilesStatus == status) && s.Status != -1)));
                //||
                //s.Files.Any(y =>
                //(y.RevisedByEmployeeId == param.UserID) && s.Status != -1 ||
                //(y.RejectedByEmployeeId == param.UserID) && s.Status == -1));

                if (param?.StatusIds?.Any() ?? false)
                {
                    whereCondition = whereCondition.And(s =>
                        (param.StatusIds.Contains(1) && s.Files.Any() && s.Files.All(y => (y.FilesStatus == status && (y.IsActive ?? false)) && s.Status != -1)) ||
                        s.Files.Any(y =>
                        (param.StatusIds.Contains(2) && (y.RevisedByEmployeeId == param.UserID)) && s.Status != -1 ||
                        (param.StatusIds.Contains(3) && (y.RejectedByEmployeeId == param.UserID)) && s.Status == -1));
                }
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentListDivisionHead(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            if (param.UserRole.Contains(UserRoles.IW_Division_Head.ToString()) && !param.IsCounter)
            {
                // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum

                int status = Convert.ToInt32(FileStatus.NeedApprovalDivHead);
                if (param.TabStatus > 0 && (param.StatusIds == null))
                {
                    //whereCondition = whereCondition.And(s => s.Files.Any(y =>
                    //    (param.TabStatus == 1 && (y.FilesStatus == status && y.AssignedToEmployeeId == param.UserID)) ||
                    //    (param.TabStatus == 2 && (y.RevisedByEmployeeId == param.UserID)) ||
                    //    (param.TabStatus == 3 && (y.RejectedByEmployeeId == param.UserID))));

                    if (param.TabStatus == 1)
                    {
                        whereCondition = whereCondition.And(s => (s.Files.Any() && s.Files.Where(z => (z.IsActive ?? false)).All(y => (y.FilesStatus == status && y.AssignedToEmployeeId == param.UserID) && s.Status != -1)));
                    }
                    //if (param.TabStatus == 2)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RevisedByEmployeeId == param.UserID) && s.Status != -1);
                    //}
                    //if (param.TabStatus == 3)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RejectedByEmployeeId == param.UserID) && s.Status == -1);
                    //}
                }
                else
                    whereCondition = whereCondition.And(s =>
                    (s.Files.Any() && s.Files.Where(z => (z.IsActive ?? false)).All(y => (y.FilesStatus == status && y.AssignedToEmployeeId == param.UserID) && s.Status != -1)));

                //||
                //s.Files.Any(y =>
                //(y.RevisedByEmployeeId == param.UserID) && s.Status != -1 ||
                //(y.RejectedByEmployeeId == param.UserID) && s.Status == -1));

                if (param?.StatusIds?.Any() ?? false)
                {
                    whereCondition = whereCondition.And(s =>
                        (param.StatusIds.Contains(1) && s.Files.Any() && s.Files.All(y => (y.FilesStatus == status && (y.IsActive ?? false) && y.AssignedToEmployeeId == param.UserID) && s.Status != -1)) ||
                        s.Files.Any(y =>
                        (param.StatusIds.Contains(2) && (y.RevisedByEmployeeId == param.UserID)) && s.Status != -1 ||
                        (param.StatusIds.Contains(3) && (y.RejectedByEmployeeId == param.UserID)) && s.Status == -1));
                }
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentListChiefBod(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            if (param.UserRole.Contains(UserRoles.IW_Chief_BOD.ToString()) && !param.IsCounter)
            {
                // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum
                int status = Convert.ToInt32(FileStatus.NeedApprovalChief);
                if (param.TabStatus > 0 && (param.StatusIds == null))
                {
                    if (param.TabStatus == 1)
                    {
                        whereCondition = whereCondition.And(s => s.Files.Any() && s.Files.All(y => y.FilesStatus == status && y.AssignedToEmployeeId.ToLower() == param.UserID.ToLower()) && s.Status != -1);
                    }
                    //if (param.TabStatus == 2)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RevisedByEmployeeId == param.UserID) && s.Status != -1);
                    //}
                    //if (param.TabStatus == 3)
                    //{
                    //    whereCondition = whereCondition.And(s => s.Files.Any(y => y.RejectedByEmployeeId == param.UserID) && s.Status == -1);
                    //}
                }
                else
                    whereCondition = whereCondition.And(s =>
                    (s.Files.Any() && s.Files.All(y => (y.FilesStatus == status && (y.IsActive ?? false) && y.AssignedToEmployeeId.ToLower() == param.UserID.ToLower()) && s.Status != -1)));
                //||
                //    s.Files.Any(y =>
                //    (y.RevisedByEmployeeId == param.UserID) && s.Status != -1 ||
                //    (y.RejectedByEmployeeId == param.UserID) && s.Status == -1));

                if (param?.StatusIds?.Any() ?? false)
                {
                    whereCondition = whereCondition.And(s =>
                        (param.StatusIds.Contains(1) && s.Files.Any() && s.Files.All(y => (y.FilesStatus == status && (y.IsActive ?? false) && y.AssignedToEmployeeId.ToLower() == param.UserID.ToLower()) && s.Status != -1)) ||
                        s.Files.Any(y =>
                        (param.StatusIds.Contains(2) && (y.RevisedByEmployeeId == param.UserID)) && s.Status != -1 ||
                        (param.StatusIds.Contains(3) && (y.RejectedByEmployeeId == param.UserID)) && s.Status == -1));
                }
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentList(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            Expression<Func<Document, bool>> whereCondition = s => s.IsActive;
            if (param.Status != null)
            {
                whereCondition = whereCondition.And(s => s.Status == param.Status);
            }
            if (param?.StatusIds?.Any() ?? false)
            {
                whereCondition = whereCondition.And(s => param.StatusIds.Contains(s.Status));
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }
            whereCondition = whereCondition.And(s => s.CreatedBy == param.UserID);
            #endregion whereCondition

            var dbResult = _context.Document
                .Include(x => x.Files)
                .Include(x => x.PricingDetail).Where(whereCondition);

            #region SortByCondition

            if (param?.SortBy == EnumCustomHelper.SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == EnumCustomHelper.SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition
            var res = dbResult.ToList();
            documentsMapper = Mapper.Map<List<DocumentDTO>>(res);
            return documentsMapper;
        }

        public List<DocumentDTO> GetDocumentListForReport(InvoiceWarehouseFilterRequest param)
        {
            List<DocumentDTO> documentsMapper = new List<DocumentDTO>();

            #region whereCondition

            int status = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
            Expression<Func<Document, bool>> whereCondition = s => s.IsActive == true;
            List<int> statusFilesNeedApproval = new List<int>
            {
                (int)FileStatus.NeedApprovalYardLeader,
                (int)FileStatus.NeedApprovalWarehouseManager,
                (int)FileStatus.NeedApprovalDivHead,
                (int)FileStatus.NeedApprovalChief,
            };
            // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum
            if (param.TabStatus > 0 && (param.StatusIds == null))
            {
                whereCondition = whereCondition.And(s =>
                    (param.TabStatus == 1 && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.NeedVerificationWarehousePic)) ||
                    (param.TabStatus == 2 && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => statusFilesNeedApproval.Contains(y.FilesStatus))) ||
                    (param.TabStatus == 3 && s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededRevisionRequired)) ||
                    (param.TabStatus == 4 && s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy)) ||
                    (param.TabStatus == 5 && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.SubmittedToFinance)) ||
                    (param.TabStatus == 6 && s.Status == (int)DocStatus.Completed) ||
                    (param.TabStatus == 7 && s.Status == (int)DocStatus.Rejected));
            }
            else
            {
                whereCondition = whereCondition.And(s =>
                    s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.NeedVerificationWarehousePic) ||
                    s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => statusFilesNeedApproval.Contains(y.FilesStatus)) ||
                    s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededRevisionRequired) ||
                    s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy) ||
                    s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.SubmittedToFinance) ||
                    s.Status == (int)DocStatus.Completed ||
                    s.Status == (int)DocStatus.Rejected
                );
            }

            if (param?.StatusIds?.Any() ?? false)
            {
                whereCondition = whereCondition.And(s =>
                    (param.StatusIds.Contains(1) && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.NeedVerificationWarehousePic)) ||
                    (param.StatusIds.Contains(2) && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => statusFilesNeedApproval.Contains(y.FilesStatus))) ||
                    (param.StatusIds.Contains(3) && s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededRevisionRequired)) ||
                    (param.StatusIds.Contains(4) && s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy)) ||
                    (param.StatusIds.Contains(5) && s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.SubmittedToFinance)) ||
                    (param.StatusIds.Contains(6) && s.Status == (int)DocStatus.Completed) ||
                    (param.StatusIds.Contains(7) && s.Status == (int)DocStatus.Rejected));
            }
            if ((param?.RateId ?? 0) > 0)
            {
                var filterParameter = RateAmountFilterList.FirstOrDefault(x => x.Id == param.RateId);
                whereCondition = whereCondition.And(s => s.TotalAmountTax >= filterParameter.From && s.TotalAmountTax <= filterParameter.To);
            }
            if (!string.IsNullOrEmpty(param.InvoiceDateFrom) && !string.IsNullOrEmpty(param.InvoiceDateTo))
            {
                DateTime from = DateTime.ParseExact(param?.InvoiceDateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime to = DateTime.ParseExact(param?.InvoiceDateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                whereCondition = whereCondition.And(s => s.InvoiceDate >= from && s.InvoiceDate <= to);
            }

            #endregion whereCondition

            var dbResult = _context.Document.Include(x => x.Files).Where(whereCondition);
            var datxs = dbResult.ToList();
            #region SortByCondition

            if (param?.SortBy == SortBy.Lowest.ToString())
                dbResult = dbResult.OrderBy(x => x.TotalAmountTax);
            else if (param?.SortBy == SortBy.Status.ToString())
                dbResult = dbResult.OrderByDescending(x => x.Status);
            else if (param?.SortBy == SortBy.Highest.ToString())
                dbResult = dbResult.OrderByDescending(x => x.TotalAmountTax);
            else if (param?.SortBy == SortBy.Oldest.ToString())
                dbResult = dbResult.OrderBy(x => x.CreatedDate);
            else
                dbResult = dbResult.OrderByDescending(x => x.CreatedDate);

            #endregion SortByCondition

            documentsMapper = Mapper.Map<List<DocumentDTO>>(dbResult.ToList());
            return documentsMapper;
        }

        public DocumentDTO GetDocumentById(int DocumentID)
        {
            var dbResult = _context.Document
                .Include(x => x.Files)
                .Include(x => x.PricingDetail)
                .FirstOrDefault(x => x.DocumentID == DocumentID);
            return Mapper.Map<DocumentDTO>(dbResult);
        }

        public List<DocumentDTO> GetDocumentByInvoiceNumber(string number)
        {
            var dbResult = _context.Document.Where(x => x.InvoiceNumber == number && x.Status != (int)EnumCustomHelper.DocStatus.Rejected).ToList();
            return Mapper.Map<List<DocumentDTO>>(dbResult);
        }

        public List<DocumentDTO> GetDocumentByTaxFacture(string number)
        {
            var dbResult = _context.Document.Where(x => x.FakturPajakNumber == number && x.Status != (int)EnumCustomHelper.DocStatus.Rejected).ToList();
            return Mapper.Map<List<DocumentDTO>>(dbResult);
        }

        private int StatusSetter(string param)
        {
            switch (param)
            {
                case "submit":
                    return Convert.ToInt32(EnumCustomHelper.DocStatus.Inprogress);

                default: return Convert.ToInt32(EnumCustomHelper.DocStatus.Draft);
            }
        }

        public DocumentDTO InsertOrUpdate(InsertRequest param)
        {
            try
            {
                if (!string.IsNullOrEmpty(param.InvoiceNumber))
                {
                    if (param?.DocumentID > 0)
                        return UpdateDocumentWithChild(param);
                    else
                        return InsertDocumentWithChild(param);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private DocumentDTO InsertDocumentWithChild(InsertRequest param)
        {
            var document = Mapper.Map<Document>(param);
            var userLogin = SiteConfiguration.UserName;
            // TODO : DocumentHelper - insert to document
            document.Status = StatusSetter(param.InsertAs);
            document.UserId = userLogin;
            document.CreatedBy = userLogin;
            document.CreatedDate = DateTime.Now;
            document.CompanyName = param.UserName;
            document.DocumentNumber = GenerateDocumentNumber();
            document.TotalAmount = param.PricingDetails?.Sum(x => x.Amount);
            document.WhtTax = param.WhtTax;
            document.TotalAmountWhtTax = param.TotalAmountWhtTax;
            document.TaxValue = param.TaxValue;
            document.TotalAmountBaseTax = param.TotalAmountBaseTax;
            document.TotalAmountTax = param.TotalAmountTax;
            _context.Document.Add(document);

            // TODO : DocumentHelper - insert to document status history
            var documentStatusHistoryList = new List<DocumentStatusHistory>();
            var documentStatusHistoryDraft = new DocumentStatusHistory
            {
                EmployeeId = param.UserId,
                PositionName = UserRoles.IW_Vendor.ToString(),
                Status = Convert.ToInt32(EnumCustomHelper.DocStatus.Draft),
                CreatedBy = userLogin,
                CreatedDate = DateTime.Now
            };
            documentStatusHistoryList.Add(documentStatusHistoryDraft);
            if (param.InsertAs == "submit")
            {
                var documentStatusHistorySubmit = new DocumentStatusHistory
                {
                    EmployeeId = param.UserId,
                    PositionName = UserRoles.IW_Vendor.ToString(),
                    Status = Convert.ToInt32(EnumCustomHelper.DocStatus.Inprogress),
                    CreatedBy = userLogin,
                    CreatedDate = DateTime.Now
                };
                documentStatusHistoryList.Add(documentStatusHistorySubmit);
            }
            document.DocumentStatusHistory = documentStatusHistoryList;

            // TODO : DocumentHelper - insert to pricing detail
            var mappPricingDetail = Mapper.Map<List<PricingDetail>>(param.PricingDetails);
            if (mappPricingDetail != null)
            {
                foreach (var pricingdetail in mappPricingDetail)
                {
                    pricingdetail.CreatedBy = userLogin;
                    pricingdetail.CreatedDate = DateTime.Now;
                }
                document.PricingDetail = mappPricingDetail;
            }

            // TODO : DocumentHelper - insert to File
            var mapFiles = Mapper.Map<List<Files>>(param.FilesRequest);
            if (mapFiles != null)
            {
                foreach (var file in mapFiles)
                {
                    file.FilesStatus = Convert.ToInt32(EnumCustomHelper.FileStatus.Draft);
                    file.CreatedBy = userLogin;
                    file.CreatedDate = DateTime.Now;

                    // TODO : DocumentHelper - insert to document status history
                    var filesStatusHistoryList = new List<FilesStatusHistory>();
                    var FilesStatusHistoryDraft = new FilesStatusHistory
                    {
                        EmployeeId = param.UserId,
                        PositionName = UserRoles.IW_Vendor.ToString(),
                        Status = Convert.ToInt32(EnumCustomHelper.FileStatus.Submitted),
                        CreatedBy = userLogin,
                        CreatedDate = DateTime.Now
                    };
                    filesStatusHistoryList.Add(FilesStatusHistoryDraft);

                    if (param.InsertAs == "submit")
                    {
                        file.FilesStatus = Convert.ToInt32(EnumCustomHelper.FileStatus.NeedVerificationWarehousePic);
                        var filesStatusHistory = new FilesStatusHistory
                        {
                            EmployeeId = param.UserId,
                            PositionName = UserRoles.IW_Vendor.ToString(),
                            Status = Convert.ToInt32(EnumCustomHelper.FileStatus.WaitingForVerificationVendor),
                            CreatedBy = userLogin,
                            CreatedDate = DateTime.Now
                        };
                        filesStatusHistoryList.Add(filesStatusHistory);
                    }

                    file.FilesStatusHistory = filesStatusHistoryList;
                }
                document.Files = mapFiles;
            }
            _context.SaveChanges();
            var mapper = Mapper.Map<DocumentDTO>(document);
            if (param.InsertAs != "draft")
                SendEmailsInvoiceStatus(mapper); // uncomment for dev testing
            return mapper;
        }

        private DocumentDTO UpdateDocumentWithChild(InsertRequest param)
        {
            var document = Mapper.Map<Document>(param);
            var userLogin = SiteConfiguration.UserName;
            var oldDocument = _context.Document
                .Include(x => x.PricingDetail)
                .Include(x => x.Files)
                .FirstOrDefault(x => x.DocumentID == param.DocumentID);
            if (oldDocument == null) throw new Exception($"Document ID {param.DocumentID} not found!");
            // TODO : DocumentHelper - insert to document
            oldDocument.Status = StatusSetter(param.InsertAs);
            oldDocument.UserId = userLogin;
            oldDocument.UpdatedBy = userLogin;
            oldDocument.UpdatedDate = DateTime.Now;
            oldDocument.CompanyName = param.UserName;
            oldDocument.TotalAmount = param?.PricingDetails?.Sum(x => x.Amount);
            oldDocument.TransactionType = document?.TransactionType;
            oldDocument.InvoiceNumber = document?.InvoiceNumber;
            oldDocument.InvoiceDate = document?.InvoiceDate;
            oldDocument.ContractNumber = document?.ContractNumber;
            oldDocument.GLAccountld = document?.GLAccountld;
            oldDocument.CostCenterld = document?.CostCenterld;
            oldDocument.FakturPajakNumber = document?.FakturPajakNumber;

            oldDocument.WhtTax = document.WhtTax;
            oldDocument.TotalAmountWhtTax = document.TotalAmountWhtTax;
            oldDocument.TaxValue = document.TaxValue;
            oldDocument.TotalAmountBaseTax = document.TotalAmountBaseTax;
            oldDocument.TotalAmountTax = document.TotalAmountTax;

            // TODO : DocumentHelper - insert to document status history
            var documentStatusHistoryList = new List<DocumentStatusHistory>();
            var documentStatusHistoryDraft = new DocumentStatusHistory
            {
                EmployeeId = param.UserId,
                PositionName = UserRoles.IW_Vendor.ToString(),
                Status = Convert.ToInt32(EnumCustomHelper.DocStatus.Draft),
                CreatedBy = userLogin,
                CreatedDate = DateTime.Now
            };
            documentStatusHistoryList.Add(documentStatusHistoryDraft);
            if (param.InsertAs == "submit")
            {
                var documentStatusHistorySubmit = new DocumentStatusHistory
                {
                    EmployeeId = param.UserId,
                    PositionName = UserRoles.IW_Vendor.ToString(),
                    Status = Convert.ToInt32(EnumCustomHelper.DocStatus.Inprogress),
                    CreatedBy = userLogin,
                    CreatedDate = DateTime.Now
                };
                documentStatusHistoryList.Add(documentStatusHistorySubmit);
            }
            document.DocumentStatusHistory = documentStatusHistoryList;

            // TODO : DocumentHelper - insert to pricing detail
            if (param?.PricingDetails?.Any() ?? false)
            {
                var pricingDetailForDelete = _context.PricingDetail.Where(x => x.DocumentId == document.DocumentID).ToList();
                _context.PricingDetail.RemoveRange(pricingDetailForDelete);
            }

            var mappPricingDetail = Mapper.Map<List<PricingDetail>>(param.PricingDetails);
            if (mappPricingDetail != null)
            {
                foreach (var pricingdetail in mappPricingDetail)
                {
                    pricingdetail.CreatedBy = userLogin;
                    pricingdetail.CreatedDate = DateTime.Now;
                }
                oldDocument.PricingDetail = mappPricingDetail;
            }

            // TODO : DocumentHelper - insert to File
            var mapFiles = Mapper.Map<List<Files>>(param.FilesRequest);
            if (mapFiles != null)
            {
                foreach (var file in mapFiles)
                {
                    file.FilesStatus = Convert.ToInt32(EnumCustomHelper.FileStatus.Submitted);
                    file.CreatedBy = userLogin;
                    file.CreatedDate = DateTime.Now;

                    // TODO : DocumentHelper - insert to document status history
                    var filesStatusHistoryList = new List<FilesStatusHistory>();
                    var FilesStatusHistoryDraft = new FilesStatusHistory
                    {
                        EmployeeId = param.UserId,
                        PositionName = UserRoles.IW_Vendor.ToString(),
                        Status = Convert.ToInt32(EnumCustomHelper.FileStatus.Submitted),
                        CreatedBy = userLogin,
                        CreatedDate = DateTime.Now
                    };
                    filesStatusHistoryList.Add(FilesStatusHistoryDraft);

                    if (param.InsertAs == "submit")
                    {
                        file.FilesStatus = Convert.ToInt32(EnumCustomHelper.FileStatus.NeedVerificationWarehousePic);
                        var filesStatusHistory = new FilesStatusHistory
                        {
                            EmployeeId = param.UserId,
                            PositionName = param.EmployeePosition,
                            Status = Convert.ToInt32(EnumCustomHelper.FileStatus.WaitingForVerificationVendor),
                            CreatedBy = userLogin,
                            CreatedDate = DateTime.Now
                        };
                        filesStatusHistoryList.Add(filesStatusHistory);
                    }

                    file.FilesStatusHistory = filesStatusHistoryList;
                }

                //merged with old data
                var oldfileIds = mapFiles.Select(x => x.FilesId).ToList();
                var oldDataFille = _context.Files.Where(x => x.DocumentId == document.DocumentID && !oldfileIds.Contains(x.FilesId));
                if (oldDataFille.Any())
                {
                    //inactive old data
                    foreach (var oldData in oldDataFille)
                    {
                        oldData.IsActive = false;
                        oldData.UpdatedBy = userLogin;
                        oldData.UpdatedDate = DateTime.Now;
                    }
                    mapFiles.AddRange(oldDataFille);
                }

                oldDocument.Files = mapFiles;
            }
            _context.SaveChanges();

            var mapper = Mapper.Map<DocumentDTO>(oldDocument);
            //Log.Information("Data Submitted {DocumentNumber} (Status {Status})",
            //mapper.DocumentNumber, mapper.Status);

            SendEmailsInvoiceStatus(mapper);
            return mapper;
        }

        private void SendEmailsInvoiceStatus(DocumentDTO document)
        {

            //string baseUrl = "http://devapps.trakindo.co.id:250/";
            var userWarehousePIC = GetListUserByRoleName(UserRoles.IW_Warehouse_PIC.ToString())?.Where(x => !string.IsNullOrEmpty(x.Email));
            var emailConfigApproved = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_APPROVED"));
            if (document.Status == (int)DocStatus.Inprogress)
            {
                if (document.Files.All(x => x.FilesStatus == (int)FileStatus.NeedVerificationWarehousePic))
                {
                    var userdata = GetUserByid(document?.CreatedBy);
                    string email = userdata?.Email;
                    var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_NEW"));

                    if (!string.IsNullOrEmpty(email) && emailConfig != null)
                    {
                        List<string> usersEmail = new List<string>
                        {
                            email
                        };
                        string body = emailConfig.Body;
                        //body = body.Replace("{{TO}}", userdata?.FullName);
                        //body = body.Replace("{{LINK}}", baseUrl);
                        //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                        //CR on 8 Jul 2024, by Hergy ICTDEV
                        //change template email 
                        decimal amount = document?.TotalAmount ?? 0;
                        decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                        decimal amountWithTax = document?.TotalAmountTax ?? 0;
                        string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                        string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                        string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                        body = body.Replace("{{User}}", userdata?.FullName);
                        body = body.Replace("{{URL_SCIS}}", baseUrl);
                        body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                        body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                        body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                        body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                        body = body.Replace("{{Total_Amount}}", formattedAmount);
                        body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                        body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                        string subject = emailConfig?.Subject;
                        subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);  

                        //SendEmailIW(usersEmail, subject, body);
                        SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                    }
                    string jsonParam = Newtonsoft.Json.JsonConvert.SerializeObject(userWarehousePIC, Newtonsoft.Json.Formatting.Indented);
                    //temporary commented for testing: 
                    if (userWarehousePIC.Any() && emailConfig != null)
                    {
                        foreach (var item in userWarehousePIC)
                        {
                            List<string> usersEmail = new List<string>
                            {
                                item?.Email
                            };
                            string body = emailConfig.Body;
                            //body = body.Replace("{{TO}}", item?.FullName);
                            //body = body.Replace("{{LINK}}", baseUrl);
                            //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                            //CR on 8 Jul 2024, by Hergy ICTDEV
                            //change template email 
                            decimal amount = document?.TotalAmount ?? 0;
                            decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                            decimal amountWithTax = document?.TotalAmountTax ?? 0;
                            string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                            string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                            string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                            body = body.Replace("{{User}}", userdata?.FullName);
                            body = body.Replace("{{URL_SCIS}}", baseUrl);
                            body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                            body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                            body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                            body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                            body = body.Replace("{{Total_Amount}}", formattedAmount);
                            body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                            body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                            string subject = emailConfig?.Subject;
                            subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                            //SendEmailIW(usersEmail, subject, body);
                            SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                        }
                    }
                }
                else if (document.Files.All(x => x.FilesStatus == (int)FileStatus.NeedApprovalWarehouseManager))
                    PrepareEmailApproved(emailConfigApproved, document, baseUrl, UserRoles.IW_Warehouse_PIC.ToString(), "Yard Leader");
                else if (document.Files.All(x => x.FilesStatus == (int)FileStatus.NeedApprovalDivHead))
                    PrepareEmailApproved(emailConfigApproved, document, baseUrl, UserRoles.IW_Yard_Leader.ToString(), "Warehouse Manager");

                var emailConfigNeedApproval = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_NEED_APPROVAL"));
                if (document.Files.Any(x => x.FilesStatus == (int)FileStatus.NeedApprovalYardLeader))
                    PrepareEmailtoApprover(emailConfigNeedApproval, document, baseUrl, UserRoles.IW_Yard_Leader.ToString());

                if (document.Files.Any(x => x.FilesStatus == (int)FileStatus.NeedApprovalWarehouseManager))
                    PrepareEmailtoApprover(emailConfigNeedApproval, document, baseUrl, UserRoles.IW_Warehouse_Manager.ToString());

                if (document.Files.Any(x => x.FilesStatus == (int)FileStatus.NeedApprovalDivHead))
                    PrepareEmailtoApprover(emailConfigNeedApproval, document, baseUrl, UserRoles.IW_Division_Head.ToString());

                if (document.Files.Any(x => x.FilesStatus == (int)FileStatus.NeedApprovalChief))
                    PrepareEmailtoApprover(emailConfigNeedApproval, document, baseUrl, UserRoles.IW_Chief_BOD.ToString());
            }
            else if (document.Status == (int)DocStatus.ActionNeeded && document.Files.All(x => x.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy))
            {
                var userdata = GetUserByid(document?.CreatedBy);
                string email = userdata?.Email;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_NEED_HARDCOPY"));

                if (!string.IsNullOrEmpty(email) && emailConfig != null)
                {
                    List<string> usersEmail = new List<string>
                    {
                        email
                    };
                    string body = emailConfig.Body;
                    //body = body.Replace("{{TO}}", userdata?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);
                    //body = body.Replace("{{LINK}}", baseUrl);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{Vendor}}", userdata?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfig?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                    //SendEmailIW(usersEmail, subject, body);
                    SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                }

                var filesId = _context.Files.Where(x => x.DocumentId == document.DocumentID).Select(x => x.FilesId).ToList();
                List<int> allowedStatus = new List<int>
                {
                    6,7
                };
                var lastStatusHistory = _context.FilesStatusHistory.Where(x => x.Status != (int)FileStatus.ActionNeededWaitingHardCopy && filesId.Contains(x.FilesId ?? 0))
                    .OrderByDescending(x => x.CreatedDate)
                    .ThenByDescending(x => x.Status)
                    .Skip(0)
                    .Take(1)
                    .ToList();
                if (lastStatusHistory.Any(x => allowedStatus.Contains(x.Status ?? 0)))
                {
                    var selectedData = lastStatusHistory.FirstOrDefault();
                    if (selectedData.Status == (int)FileStatus.NeedApprovalDivHead)
                        PrepareEmailApproved(emailConfigApproved, document, baseUrl, UserRoles.IW_Warehouse_Manager.ToString(), "Div Head");
                    else
                        PrepareEmailApproved(emailConfigApproved, document, baseUrl, UserRoles.IW_Warehouse_Manager.ToString(), "Chief/BOD");
                }
            }
            else if (document.Status == (int)DocStatus.Rejected)
            {
                var userdata = GetUserByid(document?.CreatedBy);
                string email = userdata?.Email;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_REJECTED"));

                if (!string.IsNullOrEmpty(email) && emailConfig != null)
                {
                    List<string> usersEmail = new List<string>
                    {
                        email
                    };
                    string body = emailConfig.Body;
                    //body = body.Replace("{{TO}}", userdata?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{LINK}}", baseUrl);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{Vendor}}", userdata?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfig?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                    //SendEmailIW(usersEmail, subject, body);
                    SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                }

                var userWarehousePICEmails = userWarehousePIC.ToList();
                var emailConfigPIC = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_REJECTED_PIC"));

                //temporary commented for testing
                if (userWarehousePICEmails.Any() && emailConfigPIC != null)
                {
                    foreach (var item in userWarehousePICEmails)
                    {
                        List<string> usersEmailPic = new List<string>
                        {
                            item?.Email
                        };
                        string body = emailConfigPIC.Body;
                        //body = body.Replace("{{TO}}", item?.FullName);
                        //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                        //body = body.Replace("{{LINK}}", baseUrl);
                        //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                        //CR on 8 Jul 2024, by Hergy ICTDEV
                        //change template email 
                        decimal amount = document?.TotalAmount ?? 0;
                        decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                        decimal amountWithTax = document?.TotalAmountTax ?? 0;
                        string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                        string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                        string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                        body = body.Replace("{{Vendor}}", userdata?.FullName);
                        body = body.Replace("{{URL_SCIS}}", baseUrl);
                        body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                        body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                        body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                        body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                        body = body.Replace("{{Total_Amount}}", formattedAmount);
                        body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                        body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                        string subject = emailConfigPIC?.Subject;
                        subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                        //SendEmailIW(usersEmailPic, subject, body);
                        SendEmailIW(emailConfigPIC.Code, document.DocumentID, usersEmailPic, subject, body);
                    }
                }
            }
            else if (document.Status == (int)DocStatus.Completed)
            {
                var userdata = GetUserByid(document?.CreatedBy);
                string email = userdata?.Email;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_COMPLETED"));

                if (!string.IsNullOrEmpty(email) && emailConfig != null)
                {
                    List<string> usersEmail = new List<string>
                    {
                        email
                    };
                    string body = emailConfig.Body;
                    //body = body.Replace("{{TO}}", userdata?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{LINK}}", baseUrl);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{Vendor}}", userdata?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfig?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                    //SendEmailIW(usersEmail, subject, body);
                    SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);

                }
            }

            if (document.Status == (int)DocStatus.ActionNeeded && document.Files.Any(x => x.FilesStatus == (int)FileStatus.ActionNeededRevisionRequired))
            {
                var userdata = GetUserByid(document?.CreatedBy);
                string email = userdata?.Email;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_NEED_REVISION"));

                if (!string.IsNullOrEmpty(email) && emailConfig != null)
                {
                    List<string> usersEmail = new List<string>
                    {
                        email
                    };
                    string body = emailConfig.Body;
                    //body = body.Replace("{{TO}}", userdata?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{LINK}}", baseUrl);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{Vendor}}", userdata?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfig?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                    //SendEmailIW(usersEmail, emailConfig?.Subject, body);
                    SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                }
            }

            //new for resubmit dokumen
            if (document.Files.All(x => x.FilesStatus == (int)FileStatus.Resubmitted))
            {
                var userdata = GetUserByid(document?.CreatedBy);
                string email = userdata?.Email;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_NEW"));

                if (!string.IsNullOrEmpty(email) && emailConfig != null)
                {
                    List<string> usersEmail = new List<string>
                        {
                            email
                        };
                    string body = emailConfig.Body;
                    //body = body.Replace("{{TO}}", userdata?.FullName);
                    //body = body.Replace("{{LINK}}", baseUrl);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{User}}", userdata?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfig?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                    //SendEmailIW(usersEmail, subject, body);
                    SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                }

                //temporary commented for testing
                if (userWarehousePIC.Any() && emailConfig != null)
                {
                    foreach (var item in userWarehousePIC)
                    {
                        List<string> usersEmail = new List<string>
                            {
                                item?.Email
                            };
                        string body = emailConfig.Body;
                        //body = body.Replace("{{TO}}", item?.FullName);
                        //body = body.Replace("{{LINK}}", baseUrl);
                        //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);

                        //CR on 8 Jul 2024, by Hergy ICTDEV
                        //change template email 
                        decimal amount = document?.TotalAmount ?? 0;
                        decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                        decimal amountWithTax = document?.TotalAmountTax ?? 0;
                        string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                        string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                        string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                        body = body.Replace("{{User}}", userdata?.FullName);
                        body = body.Replace("{{URL_SCIS}}", baseUrl);
                        body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                        body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                        body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                        body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                        body = body.Replace("{{Total_Amount}}", formattedAmount);
                        body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                        body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                        string subject = emailConfig?.Subject;
                        subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);

                        //SendEmailIW(usersEmail, subject, body);
                        SendEmailIW(emailConfig.Code, document.DocumentID, usersEmail, subject, body);
                    }
                }
            }
        }

        private void PrepareEmailtoApprover(EmailAutomation emailConfigNeedApproval, DocumentDTO document, string baseUrl, string roleName)
        {
            var userdatas = GetListUserByRoleName(roleName);
            if (userdatas.Any() && emailConfigNeedApproval != null)
            {
                foreach (var user in userdatas)
                {
                    string body = emailConfigNeedApproval.Body;
                    //body = body.Replace("{{TO}}", user?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);
                    //body = body.Replace("{{LINK}}", baseUrl);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{User}}", user?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfigNeedApproval?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);
                    if (!string.IsNullOrEmpty(user?.Email))
                    {
                        List<string> emails = new List<string>() { user?.Email };
                        //SendEmailIW(emails, subject, body);
                        SendEmailIW(emailConfigNeedApproval.Code, document.DocumentID, emails, subject, body);
                    }
                }
            }
        }

        private void PrepareEmailApproved(EmailAutomation emailConfigApproved, DocumentDTO document, string baseUrl, string roleName, string roleBefore)
        {
            var userdatas = GetListUserByRoleName(roleName);
            if (userdatas.Any() && emailConfigApproved != null)
            {
                foreach (var user in userdatas)
                {
                    string body = emailConfigApproved.Body;
                    //body = body.Replace("{{TO}}", user?.FullName);
                    //body = body.Replace("{{DOCUMENT_NUMBER}}", document?.InvoiceNumber);
                    //body = body.Replace("{{No-Invoice}}", document?.InvoiceNumber);
                    //body = body.Replace("{{ROLE_BEFORE}}", roleBefore);
                    //body = body.Replace("{{LINK}}", baseUrl);

                    //CR on 8 Jul 2024, by Hergy ICTDEV
                    //change template email 
                    decimal amount = document?.TotalAmount ?? 0;
                    decimal amountNoTax = document?.TotalAmountWhtTax ?? 0;
                    decimal amountWithTax = document?.TotalAmountTax ?? 0;
                    string formattedAmount = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amount);
                    string formattedAmountNoTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountNoTax);
                    string formattedAmountWithTax = String.Format(new System.Globalization.CultureInfo("id-ID"), "Rp. {0:N0}", amountWithTax);

                    body = body.Replace("{{User}}", user?.FullName);
                    body = body.Replace("{{URL_SCIS}}", baseUrl);
                    body = body.Replace("{{Document_Number}}", document?.DocumentNumber);
                    body = body.Replace("{{Vendor_Name}}", document?.CompanyName);
                    body = body.Replace("{{Invoice_Number}}", document?.InvoiceNumber);
                    body = body.Replace("{{Faktur_Pajak}}", document?.FakturPajakNumber);
                    body = body.Replace("{{Total_Amount}}", formattedAmount);
                    body = body.Replace("{{Total_Amount_Before_Tax}}", formattedAmountNoTax);
                    body = body.Replace("{{Total_Amount_Tax}}", formattedAmountWithTax);

                    string subject = emailConfigApproved?.Subject;
                    subject = subject.Replace("{{Document_Number}}", document?.DocumentNumber);
                    if (!string.IsNullOrEmpty(user?.Email))
                    {
                        List<string> emails = new List<string>() { user?.Email };
                        //SendEmailIW(emails, subject, body);
                        SendEmailIW(emailConfigApproved.Code, document.DocumentID, emails, subject, body);
                    }
                }
            }
        }

        public bool SendEmailInfoBacth(string userId, int bacthId)
        {
            try
            {
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_FINANCE"));
                var userdatas = GetListUserByRoleName(UserRoles.IW_Finance.ToString());
                var bacthData = _context.Batches.FirstOrDefault(X => X.BatchID.Equals(bacthId));
                //string baseUrl = "http://devapps.trakindo.co.id:250/";
                if (userdatas.Any() && emailConfig != null)
                {
                    var workbook = _batchHelper.GenerateSummaryGlAccount(new GetInvoiceFinanceRequest { ID = bacthId, TabStatus = "batch" });
                    byte[] excelBytes;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        workbook.Write(memoryStream);
                        excelBytes = memoryStream.ToArray();
                    }

                    using (MemoryStream excelstream = new MemoryStream(excelBytes))
                    {
                        string body = emailConfig.Body;
                        body = body.Replace("{{DATE_BATCH}}", bacthData?.SubmittedDate?.ToString("dd/MM/yyyy"));
                        body = body.Replace("{{LINK}}", baseUrl);

                        string subject = emailConfig?.Subject;
                        //subject = subject.Replace("{{DATE}}", DateTime.Now.ToString("dd/MM/yyyy"));

                        //CR on 8 Jul 2024, by Hergy ICTDEV
                        //change template email 
                        subject = subject.Replace("{{DATE_BATCH}}", bacthData?.SubmittedDate?.ToString("dd/MM/yyyy"));
                        Attachment attachment = new Attachment(excelstream, $"GL_Batch {bacthData?.SubmittedDate?.ToString("ddMMyyyy")}.xlsx");
                        List<string> emails = userdatas?.Where(x => !string.IsNullOrEmpty(x?.Email)).Select(x => x.Email).ToList();
                        //SendEmailIW(emails, subject, body, attachment);
                        SendEmailIW(emailConfig.Code, 0, emails, subject, body);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateStatusDocument(int documentId, bool status)
        {
            try
            {
                var findData = _context.Document.Find(documentId);
                findData.IsActive = status;
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static List<RateAmountFilterDTO> RateAmountFilterList = new List<RateAmountFilterDTO>
        {
            new RateAmountFilterDTO { From = 0, To = 5000000, Id = 1},
            new RateAmountFilterDTO { From = 5000000, To = 20000000, Id = 2},
            new RateAmountFilterDTO { From = 20000000, To = 100000000, Id = 3},
            new RateAmountFilterDTO { From = 100000000, To = 500000000, Id = 4},
            new RateAmountFilterDTO { From = 500000001, To = 999999999999999999, Id = 5}
        };

        private static List<RateAmountFilterDTO> InvoiceAmountAuthRules = new List<RateAmountFilterDTO>
        {
            new RateAmountFilterDTO { From = 0, To = 100, Id = 1},
            new RateAmountFilterDTO { From = 100, To = 200, Id = 2},
            new RateAmountFilterDTO { From = 200, To = 201, Id = 3}
        };

        public IWorkbook GenerateExcelDocumentList(InvoiceWarehouseFilterRequest param, bool isReport = false)
        {
            IWorkbook workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet("DOCUMENT LIST");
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
            c1.SetCellValue("STATUS");
            c1.CellStyle = defaultStyle;

            ICell c2 = rowHeader.CreateCell(2);
            c2.SetCellValue("SUBMITTED DATE");
            c2.CellStyle = defaultStyle;

            ICell c3 = rowHeader.CreateCell(3);
            c3.SetCellValue("CONTRACT NO.");
            c3.CellStyle = defaultStyle;

            ICell c4 = rowHeader.CreateCell(4);
            c4.SetCellValue("DESCRIPTION");
            c4.CellStyle = defaultStyle;

            ICell c5 = rowHeader.CreateCell(5);
            c5.SetCellValue("INVOICE NO.");
            c5.CellStyle = defaultStyle;

            ICell c6 = rowHeader.CreateCell(6);
            c6.SetCellValue("INVOICE DATE");
            c6.CellStyle = defaultStyle;

            ICell c7 = rowHeader.CreateCell(7);
            c7.SetCellValue("TOTAL AMOUNT");
            c7.CellStyle = defaultStyle;
            //end header
            var dataList = new List<DocumentDTO>();
            if (isReport)
                dataList = GetDocumentListForReport(param);
            else
                dataList = GetDocumentList(param);
            if (dataList.Any())
            {
                foreach (var data in dataList)
                {
                    numberRow++;

                    var rowData = sheet.CreateRow(numberRow);
                    ICell d1 = rowData.CreateCell(1);
                    d1.SetCellValue(data?.StatusDescription);
                    d1.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(1);

                    ICell d2 = rowData.CreateCell(2);
                    d2.SetCellValue(data?.CreatedDate?.ToString("dd/MM/yyyy"));
                    d2.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(2);

                    ICell d3 = rowData.CreateCell(3);
                    d3.SetCellValue(data?.ContractNumber);
                    d3.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(3);

                    ICell d4 = rowData.CreateCell(4);
                    d4.SetCellValue(data?.Description);
                    d4.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(4);

                    ICell d5 = rowData.CreateCell(5);
                    d5.SetCellValue(data?.InvoiceNumber);
                    d5.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(5);

                    ICell d6 = rowData.CreateCell(6);
                    d6.SetCellValue(data?.InvoiceDate?.ToString("dd/MM/yyyy"));
                    d6.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(6);

                    ICell d7 = rowData.CreateCell(7);
                    d7.SetCellValue(data?.TotalAmountTax.ToString());
                    d7.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(7);
                }
            }

            return workbook;
        }

        public IWorkbook GenerateReportExcelDocumentList(InvoiceWarehouseFilterRequest param)
        {
            IWorkbook workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet("DOCUMENT LIST");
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
            c1.SetCellValue("STATUS");
            c1.CellStyle = defaultStyle;

            ICell c2 = rowHeader.CreateCell(2);
            c2.SetCellValue("SUBMITTED DATE");
            c2.CellStyle = defaultStyle;

            ICell c3 = rowHeader.CreateCell(3);
            c3.SetCellValue("CONTRACT NO.");
            c3.CellStyle = defaultStyle;

            ICell c4 = rowHeader.CreateCell(4);
            c4.SetCellValue("INVOICE NO.");
            c4.CellStyle = defaultStyle;

            ICell c5 = rowHeader.CreateCell(5);
            c5.SetCellValue("INVOICE DATE");
            c5.CellStyle = defaultStyle;

            ICell c6 = rowHeader.CreateCell(6);
            c6.SetCellValue("TOTAL AMOUNT");
            c6.CellStyle = defaultStyle;
            //end header

            var dataList = GetDocumentList(param);
            if (dataList.Any())
            {
                foreach (var data in dataList)
                {
                    numberRow++;

                    var rowData = sheet.CreateRow(numberRow);
                    ICell d1 = rowData.CreateCell(1);
                    d1.SetCellValue(data?.StatusDescription);
                    d1.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(1);

                    ICell d2 = rowData.CreateCell(2);
                    d2.SetCellValue(data?.CreatedDate?.ToString("dd/MM/yyyy"));
                    d2.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(2);

                    ICell d3 = rowData.CreateCell(3);
                    d3.SetCellValue(data?.ContractNumber);
                    d3.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(3);

                    ICell d4 = rowData.CreateCell(4);
                    d4.SetCellValue(data?.InvoiceNumber);
                    d4.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(4);

                    ICell d5 = rowData.CreateCell(5);
                    d5.SetCellValue(data?.InvoiceDate?.ToString("dd/MM/yyyy"));
                    d5.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(5);

                    ICell d6 = rowData.CreateCell(6);
                    d6.SetCellValue(data?.TotalAmountTax.ToString());
                    d6.CellStyle = defaultStyle;
                    sheet.AutoSizeColumn(6);
                }
            }

            return workbook;
        }

        public bool UpdateFileStatusPartial(UpdateFileStatusPartialRequest param)
        {
            try
            {
                var findData = _context.Files.Find(param.FilesId);
                findData.FilesStatus = Convert.ToInt32(FileStatus.ActionNeededRevisionRequired);
                findData.RevisedByEmployeeId = param.UserId;
                findData.RevisedReason = param.RevisedReason;
                findData.UpdatedBy = param.UserId;
                findData.UpdatedDate = DateTime.Now;
                var fileStatusHistory = new FilesStatusHistory()
                {
                    EmployeeId = param.UserId,
                    PositionName = UserRoles.IW_Warehouse_PIC.ToString(),
                    Status = Convert.ToInt32(FileStatus.ActionNeededRevisionRequired),
                    Description = "Revise - " + param.RevisedReason,
                    UpdatedBy = param.UserId,
                    UpdatedDate = DateTime.Now
                };

                findData.FilesStatusHistory.Add(fileStatusHistory);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private int GenerateDocumentStatus(List<Files> files)
        {
            var result = Convert.ToInt32(DocStatus.Draft);
            if (files.Select(x => x.FilesStatus).Contains(Convert.ToInt32(FileStatus.Rejected)))
            {
                return Convert.ToInt32(DocStatus.Rejected);
            }
            if (files.Select(x => x.FilesStatus).Contains(Convert.ToInt32(FileStatus.ActionNeededRevisionRequired)) || files.Select(x => x.FilesStatus).Contains(Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy)))
            {
                return Convert.ToInt32(DocStatus.ActionNeeded);
            }
            int[] itemsInprogres = new int[] { 1, 2, 3, 4, 5, 6, 7, 10 };
            if (files.Select(x => x.FilesStatus).Intersect(itemsInprogres).Any())
            {
                return Convert.ToInt32(DocStatus.Inprogress);
            }

            if (files.Select(x => x.FilesStatus).Contains(Convert.ToInt32(FileStatus.PaymentCompleted)))
            {
                return Convert.ToInt32(DocStatus.ActionNeeded);
            }
            return result;
        }

        private class ValidateAuthLimitSetting
        {
            public int FilesStatus { get; set; }
            public string EmployeeId { get; set; }
        }

        private ValidateAuthLimitSetting ValidateAuthLimitSettingGenerator(List<AuthorizationLimitSettings> authorizationLimitSettings, decimal totalAmountInUsd, string userRole)
        {
            var result = new ValidateAuthLimitSetting()
            {
                FilesStatus = 9,
                EmployeeId = null,
            };

            foreach (var item in authorizationLimitSettings)
            {
                if (item.StartAmount == null && item.EndAmount != null)
                {
                    if (totalAmountInUsd <= item.EndAmount) // type 3
                    {
                        // jika ada limit auth maka masuk ke 7
                        result.FilesStatus = Convert.ToInt32(FileStatus.NeedApprovalDivHead);
                        result.EmployeeId = authorizationLimitSettings.Where(x => x.Type == 3).Select(x => x.EmployeeId).FirstOrDefault();// item.EmployeeId;

                        if (userRole == UserRoles.IW_Division_Head.ToString())
                        {
                            result.FilesStatus = Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy);
                            result.EmployeeId = null;
                        }
                        break;
                    }
                }

                if (item.StartAmount != null && item.EndAmount != null)
                {
                    if ((totalAmountInUsd > item.StartAmount && totalAmountInUsd <= item.EndAmount)) // type 1
                    {
                        // jika ada limit auth maka masuk ke 7
                        result.FilesStatus = Convert.ToInt32(FileStatus.NeedApprovalChief);
                        result.EmployeeId = authorizationLimitSettings.Where(x => x.Type == 1).Select(x => x.EmployeeId).FirstOrDefault();

                        if (userRole == UserRoles.IW_Chief_BOD.ToString())
                        {
                            result.FilesStatus = Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy);
                            result.EmployeeId = null;
                        }
                        break;
                    }
                }

                if (item.StartAmount != null && item.EndAmount == null)
                {
                    if (totalAmountInUsd > item.StartAmount) // type 2
                    {
                        // jika ada limit auth maka masuk ke 7
                        result.FilesStatus = Convert.ToInt32(FileStatus.NeedApprovalChief);
                        result.EmployeeId = authorizationLimitSettings.Where(x => x.Type == 2).Select(x => x.EmployeeId).FirstOrDefault();

                        if (userRole == UserRoles.IW_Chief_BOD.ToString())
                        {
                            result.FilesStatus = Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy);
                            result.EmployeeId = null;
                        }
                        break;
                    }
                }
            }

            return result;
        }

        private int GenerateFilesStatus(int filesStatus, string userRole, List<AuthorizationLimitSettings> authorizationLimitSettings, decimal totalAmountInUsd)
        {
            var status = 0;
            if (filesStatus == Convert.ToInt32(FileStatus.ActionNeededRevisionRequired))
            {
                status = Convert.ToInt32(FileStatus.ActionNeededRevisionRequired);
            }
            if (filesStatus == Convert.ToInt32(FileStatus.Rejected))
            {
                status = Convert.ToInt32(FileStatus.Rejected);
            }

            if (filesStatus == Convert.ToInt32(FileStatus.NeedApprovalYardLeader))
            {
                status = Convert.ToInt32(FileStatus.NeedApprovalYardLeader);
            }

            if (filesStatus == Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager))
            {
                if (userRole == UserRoles.IW_Warehouse_PIC.ToString() || userRole == UserRoles.IW_Yard_Leader.ToString())
                {
                    status = Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager);
                }
                if (userRole == UserRoles.IW_Warehouse_Manager.ToString() || userRole == UserRoles.IW_Division_Head.ToString())
                {
                    //status = Convert.ToInt32(FileStatus.NeedApprovalDivHead);
                    status = ValidateAuthLimitSettingGenerator(authorizationLimitSettings, totalAmountInUsd, userRole).FilesStatus;
                }

                if (userRole == UserRoles.IW_Chief_BOD.ToString())
                {
                    status = Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy);
                }
            }

            return status;
        }

        private bool ValidateCriteria(Files files, string userrole, string userid)
        {
            // method ini untuk mengecek apakah file tersebut baru di inset pertama kali atau sudah direvisi berulang kali.
            // untuk yard leader, jika file revisi di assign kembali ke yard leader harus oleh orang yang sama
            if (userrole == UserRoles.IW_Warehouse_PIC.ToString())
            {
                // first time modify by IW_Warehouse_PIC
                if (files.FilesStatus == Convert.ToInt32(FileStatus.NeedVerificationWarehousePic))
                {
                    return true;
                }
                return false;
            }

            if (userrole == UserRoles.IW_Yard_Leader.ToString())
            {
                // first time modify by yard leader or next time after revise by vendor
                if (files.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalYardLeader))
                {
                    if (files.AssignedToEmployeeId.Contains(userid))
                    {
                        return true;
                    }
                }

                // second time by yard leader
                if (files.FilesStatus > Convert.ToInt32(FileStatus.NeedApprovalYardLeader) && files.FilesStatus < Convert.ToInt32(FileStatus.ActionNeededRevisionRequired))
                {
                    if (files.AssignedToEmployeeId.Contains(userid) && files.UpdatedByEmployeeId == userid)
                    {
                        return true;
                    }
                }

                return false;
            }

            if (userrole == UserRoles.IW_Warehouse_Manager.ToString())
            {
                // first time modify by yard leader or next time after revise by vendor
                if (files.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalWarehouseManager))
                {
                    return true;
                }
                return false;
            }

            return true;
        }

        public bool ApproveStatusAll(UpdateFileStatusAllRequest param)
        {
            try
            {
                var CurrentCurrencyUsdToIdr = (decimal)GetCurrencyRate().UKURS * 1000;
                //var CurrentCurrencyUsdToIdr = Convert.ToDecimal(GetCurrencyRate().UKURS.ToString().Replace(".", "").Replace(",", ""));
                var userRole = FilterUserRole(param.UserRole);
                foreach (var item in param.DocumentIDs)
                {
                    // yang di update hanya status document, status files, documenthistory, files history
                    var oldDoc = _context.Document.Where(x => x.DocumentID == item.Id)
                        .Include(x => x.Files)
                        .Include(x => x.DocumentStatusHistory)
                        .FirstOrDefault();
                    var totalAmountInUsd = Math.Round(Convert.ToDecimal(oldDoc?.TotalAmountTax / CurrentCurrencyUsdToIdr));
                    var authorizationLimitSettings = _context.AuthorizationLimitSettings.OrderBy(x => x.StartAmount).ToList();

                    var oldFiles = _context.Files
                        .Where(x => x.DocumentId == item.Id)
                        .Include(x => x.FileAssignee)
                        .Include(x => x.FilesStatusHistory).ToList();

                    foreach (var oldFile in oldFiles)
                    {
                        var filesStatusApprove = (int)FileStatus.NeedApprovalWarehouseManager;
                        oldFile.FilesStatus = GenerateFilesStatus(filesStatusApprove, userRole, authorizationLimitSettings, totalAmountInUsd);
                        oldFile.UpdatedByEmployeeId = param.UserId;

                        // 2024-05-20 : remove role IW_Warehouse_PIC & IW_Yard_Leader filters when user role warehouse manager is available
                        if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalDivHead) &&
                            (userRole == UserRoles.IW_Warehouse_Manager.ToString()
                            || userRole == UserRoles.IW_Warehouse_PIC.ToString()
                            || userRole == UserRoles.IW_Yard_Leader.ToString()))
                        {
                            if (userRole == UserRoles.IW_Warehouse_Manager.ToString())
                            {
                                //oldFile.AssignedToEmployeeId = SuperiorRole.DivHead.GetDescription();
                                var validateAuthLimitSettingGenerator = ValidateAuthLimitSettingGenerator(authorizationLimitSettings, totalAmountInUsd, userRole);
                                oldFile.AssignedToEmployeeId = validateAuthLimitSettingGenerator.EmployeeId;
                            }
                        }

                        if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalChief))
                        {
                            var validateAuthLimitSettingGenerator = ValidateAuthLimitSettingGenerator(authorizationLimitSettings, totalAmountInUsd, userRole);
                            oldFile.AssignedToEmployeeId = validateAuthLimitSettingGenerator.EmployeeId;
                        }

                        if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy))
                            oldFile.AssignedToEmployeeId = null;
                        oldFile.UpdatedBy = param.UserId;
                        oldFile.UpdatedDate = DateTime.Now;

                        // TODO : files history
                        var newFileStatushistory = new FilesStatusHistory();
                        newFileStatushistory.EmployeeId = param.UserId;
                        newFileStatushistory.FilesId = oldFile.FilesId;
                        newFileStatushistory.PositionName = userRole;
                        newFileStatushistory.CreatedBy = param.UserId;
                        newFileStatushistory.CreatedDate = DateTime.Now;
                        newFileStatushistory.Status = oldFile.FilesStatus;
                        oldFile.FilesStatusHistory.Add(newFileStatushistory);
                    }
                    oldDoc.Status = GenerateDocumentStatus(oldFiles);
                    // TODO : Document history
                    var documentStatusHistoryList = new List<DocumentStatusHistory>();
                    var documentStatusHistory = new DocumentStatusHistory();
                    documentStatusHistory.EmployeeId = param.UserId;
                    documentStatusHistory.DocumentId = item.Id;
                    documentStatusHistory.PositionName = userRole;
                    documentStatusHistory.CreatedBy = param.UserId;
                    documentStatusHistory.CreatedDate = DateTime.Now;
                    documentStatusHistoryList.Add(documentStatusHistory);
                    documentStatusHistory.Status = GenerateDocumentStatus(oldFiles);

                    oldDoc.DocumentStatusHistory.AddRange(documentStatusHistoryList);
                    oldDoc.Files = oldFiles;

                    _context.SaveChanges();

                    var mapper = Mapper.Map<DocumentDTO>(oldDoc);
                    SendEmailsInvoiceStatus(mapper);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        } //?

        public static double ConvertIdrToUsd(double idrAmount, double usdRate)
        {
            // The conversion function is simply the IDR amount multiplied by the exchange rate
            double usdAmount = idrAmount / usdRate;
            return usdAmount;
        }

        public bool UpdateFileStatus(UpdateFileStatusAllRequest param)
        {
            try
            {
                //string jsonParam = Newtonsoft.Json.JsonConvert.SerializeObject(param, Newtonsoft.Json.Formatting.Indented);

                var validateUpdate = new List<bool>();
                var userRole = FilterUserRole(param.UserRole);
                var oldDoc = _context.Document.Where(x => x.DocumentID == param.DocumentID).Include(x => x.Files).Include(x => x.DocumentStatusHistory).FirstOrDefault();
                if (oldDoc == null) return false;
                double usdAmount = ConvertIdrToUsd((double)oldDoc.TotalAmountTax, (double)_currentCurrencyUsdToIdr);
                var totalAmountInUsd = Convert.ToDecimal(usdAmount);
                var oldFiles = _context.Files
                    .Where(x => x.DocumentId == param.DocumentID)
                    .Include(x => x.FileAssignee)
                    .Include(x => x.FilesStatusHistory).ToList();

                var updatedFiles = new List<Files>();
                var newFileStatushistoryList = new List<FilesStatusHistory>();
                var authorizationLimitSettings = _context.AuthorizationLimitSettings.OrderBy(x => x.StartAmount).ToList();
                #region files
                foreach (var oldFile in oldFiles)
                {
                    var validCriteria = false;

                    var paramFile = param.Files.Find(x => x.FilesId == oldFile.FilesId);


                    // avoid update existing data when param is null or not send by FE because it's not assigned to current user (case role yard_leader)
                    if (paramFile == null) continue;

                    validCriteria = ValidateCriteria(oldFile, userRole, param.UserId);
                    validateUpdate.Add(validCriteria);
                    if (!validCriteria) continue;

                    oldFile.FilesStatus = GenerateFilesStatus(paramFile.FilesStatus, userRole, authorizationLimitSettings, totalAmountInUsd);
                    oldFile.UpdatedByEmployeeId = param.UserId;
                    oldFile.RevisedByEmployeeId = paramFile.FilesStatus == Convert.ToInt32(FileStatus.ActionNeededRevisionRequired) ? param.UserId : null;
                    oldFile.RejectedByEmployeeId = paramFile.FilesStatus == Convert.ToInt32(FileStatus.Rejected) ? param.UserId : null;
                    oldFile.RevisedReason = paramFile.FilesStatus == Convert.ToInt32(FileStatus.ActionNeededRevisionRequired) ? paramFile.RevisedReason : null;
                    oldFile.RejectReason = paramFile.FilesStatus == Convert.ToInt32(FileStatus.Rejected) ? paramFile.RejectReason : null;

                    if (paramFile.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalDivHead))
                        if (userRole == UserRoles.IW_Warehouse_PIC.ToString())
                        {
                            oldFile.VerifyByWarehousePic_EmployeeID = param.UserId;
                        }
                    // 2024-05-20 : remove role IW_Warehouse_PIC & IW_Yard_Leader filters when user role warehouse manager is available
                    if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalDivHead) &&
                        (userRole == UserRoles.IW_Warehouse_Manager.ToString()
                        || userRole == UserRoles.IW_Warehouse_PIC.ToString()
                        || userRole == UserRoles.IW_Yard_Leader.ToString()))
                    {
                        var validateAuthLimitSettingGenerator = ValidateAuthLimitSettingGenerator(authorizationLimitSettings, totalAmountInUsd, userRole);
                        oldFile.AssignedToEmployeeId = validateAuthLimitSettingGenerator.EmployeeId;
                    }

                    if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.NeedApprovalChief))
                    {
                        var validateAuthLimitSettingGenerator = ValidateAuthLimitSettingGenerator(authorizationLimitSettings, totalAmountInUsd, userRole);
                        oldFile.AssignedToEmployeeId = validateAuthLimitSettingGenerator.EmployeeId;
                    }

                    if (oldFile.FilesStatus == Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy))
                        oldFile.AssignedToEmployeeId = null;
                    oldFile.UpdatedBy = param.UserId;
                    oldFile.UpdatedDate = DateTime.Now;

                    var newFileStatushistory = new FilesStatusHistory();
                    newFileStatushistory.EmployeeId = param.UserId;
                    newFileStatushistory.FilesId = paramFile.FilesId;
                    newFileStatushistory.PositionName = userRole;
                    newFileStatushistory.CreatedBy = param.UserId;
                    newFileStatushistory.CreatedDate = DateTime.Now;
                    newFileStatushistory.Status = oldFile.FilesStatus;
                    oldFile.FilesStatusHistory.Add(newFileStatushistory);

                    if (paramFile?.AssigntoYardLeaderIds?.Any() ?? false)
                    {
                        oldFile.AssignedToEmployeeId = string.Join(",", paramFile?.AssigntoYardLeaderIds);
                        foreach (var itemAssign in paramFile.AssigntoYardLeaderIds)
                        {
                            var dataFileAssign = new FileAssignee
                            {
                                EmployeeId = itemAssign,
                                FilesId = paramFile.FilesId,
                                PositionName = UserRoles.IW_Yard_Leader.ToString(),
                                CreatedDate = DateTime.Now,
                                CreatedBy = param.UserId,
                                IsActive = true
                            };

                            oldFile.FileAssignee.Add(dataFileAssign);
                        }
                    }
                }
                #endregion
                oldDoc.Status = GenerateDocumentStatus(oldFiles);

                #region Document history
                var documentStatusHistoryList = new List<DocumentStatusHistory>();
                var documentStatusHistory = new DocumentStatusHistory();
                documentStatusHistory.EmployeeId = param.UserId;
                documentStatusHistory.DocumentId = param.DocumentID;
                documentStatusHistory.PositionName = userRole;
                documentStatusHistory.CreatedBy = param.UserId;
                documentStatusHistory.CreatedDate = DateTime.Now;
                documentStatusHistoryList.Add(documentStatusHistory);
                documentStatusHistory.Status = GenerateDocumentStatus(oldFiles);

                oldDoc.DocumentStatusHistory.AddRange(documentStatusHistoryList);

                #endregion
                oldDoc.Files = oldFiles;
                oldDoc.Description = param?.Description ?? oldDoc.Description;
                oldDoc.CurrentAmountUsd = Convert.ToDecimal(_currentCurrencyUsdToIdr);
                oldDoc.CurrentTotalAmountTaxUsd = totalAmountInUsd;
                #region Pricing Details
                if (userRole == UserRoles.IW_Warehouse_PIC.ToString())
                {
                    var oldPricingDetails = _context.PricingDetail.Where(x => x.DocumentId == param.DocumentID).ToList();
                    foreach (var pricing in oldPricingDetails)
                    {
                        var pricingRequest = param.PricingDetail.Where(x => x.PricingDetailId == pricing.PricingDetailId).FirstOrDefault();
                        pricing.GLAccount = pricingRequest?.GLAccount;
                        pricing.CostCenter = pricingRequest?.CostCenter;
                        pricing.IONumber = pricingRequest?.IONumber;
                    }
                    oldDoc.PricingDetail = oldPricingDetails;
                }
                #endregion
                if (!validateUpdate.Contains(true))
                    return false;
                _context.SaveChanges();

                var mapper = Mapper.Map<DocumentDTO>(oldDoc);

                #region Centralized Approval 

                if (userRole == UserRoles.IW_Warehouse_PIC.ToString() &&
                    mapper.Files.All(x =>
                        (x.TypeDescription == "BAST" && (x.FilesStatus == 4 || x.FilesStatus == 5)) ||
                        (x.TypeDescription != "BAST" && x.FilesStatus == 5)))
                {
                    #region Centralized - call api genarating matrix
                    var tpopEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_TPOP_Endpoint"].ToString();
                    using (var httpClient = new HttpClient())
                    using (var form = new MultipartFormDataContent())
                    {
                        #region Prepare Payload Data
                        var payload = new TPOPCentralizedRequest
                        {
                            DocumentID = mapper.DocumentID,
                            UserId = mapper.UserId,
                            DocumentNumber = mapper.DocumentNumber,
                            TransactionType = mapper.TransactionType,
                            InvoiceNumber = mapper.InvoiceNumber,
                            InvoiceDate = mapper.InvoiceDate,
                            ContractNumber = mapper.ContractNumber,
                            GLAccountld = mapper.GLAccountld,
                            CostCenterld = mapper.CostCenterld,
                            IONumberId = mapper.IONumberId,
                            TotalAmount = mapper.TotalAmount,
                            TotalAmountTax = mapper.TotalAmountTax,
                            Status = mapper.Status,
                            StatusDescription = mapper.StatusDescription,
                            StatusDescriptionWarehousePIC = mapper.StatusDescriptionWarehousePIC,
                            StatusDescriptionReport = mapper.StatusDescriptionReport,
                            CreatedDate = mapper.CreatedDate,
                            CreatedBy = mapper.CreatedBy,
                            UpdatedDate = mapper.UpdatedDate,
                            UpdatedBy = mapper.UpdatedBy,
                            IsActive = mapper.IsActive,
                            FakturPajakNumber = mapper.FakturPajakNumber,
                            CompanyName = mapper.CompanyName,
                            TypeSendHardCopy = mapper.TypeSendHardCopy,
                            RecipientName = mapper.RecipientName,
                            AWBNumber = mapper.AWBNumber,
                            ExpeditionService = mapper.ExpeditionService,
                            DeliveryDate = mapper.DeliveryDate,
                            CourierName = mapper.CourierName,
                            BatchID = mapper.BatchID,
                            Description = mapper.Description,
                            ClearingNumber = mapper.ClearingNumber,
                            ClearingDate = mapper.ClearingDate,
                            TaxValue = mapper.TaxValue,
                            TotalAmountBaseTax = mapper.TotalAmountBaseTax,
                            WhtTax = mapper.WhtTax,
                            TotalAmountWhtTax = mapper.TotalAmountWhtTax,

                            DocumentStatusHistory = mapper.DocumentStatusHistory?.Select(x => new TPOPCentralizedDocumentStatusHistory
                            {
                                Id = x.DocumentStatusHistoryId,
                                DocumentID = x.DocumentId ?? 0,
                                Status = x.Status ?? 0,
                                StatusDescription = x.StatusDescription,
                                CreatedDate = x.CreatedDate,
                                CreatedBy = x.CreatedBy,
                                Comment = x.Description,
                                IsActive = x.IsActive
                            }).ToList(),

                            PricingDetail = mapper.PricingDetail?.Select(x => new TPOPCentralizedPricingDetail
                            {
                                Id = x.PricingDetailId,
                                DocumentID = x.DocumentId ?? 0,
                                ItemCode = "",
                                ItemDescription = x.Description,
                                Quantity = x.Qty,
                                UnitPrice = x.Rate,
                                TotalPrice = x.Amount,
                                TaxRate = null,
                                TaxAmount = null,
                                IsActive = x.IsActive
                            }).ToList(),


                            InvoiceFiles = mapper.Files?
                            .Where(x => x.TypeDescription == "Invoice")
                            .Select(x => new TPOPCentralizedFiles
                            {
                                ID = x.FilesId,
                                FileName = x.FilesName,
                                FileNameOri = x.FilesName,
                                FileCategory = x.TypeDescription,
                                FileType = x.TypeDescription,
                                Url = $"{tpopEndpoint}/api/tpop/CentralizedFile?id={x.FilesId}"
                            }).ToList(),

                            BASTFiles = mapper.Files?
                            .Where(x => x.TypeDescription == "BAST")
                            .Select(x => new TPOPCentralizedFiles
                            {
                                ID = x.FilesId,
                                FileName = x.FilesName,
                                FileNameOri = x.FilesName,
                                FileCategory = x.TypeDescription,
                                FileType = x.TypeDescription,
                                Url = $"{tpopEndpoint}/api/tpop/CentralizedFile?id={x.FilesId}"
                            }).ToList(),

                            OthersFiles = mapper.Files?
                            .Where(x => x.TypeDescription == "Others")
                            .Select(x => new TPOPCentralizedFiles
                            {
                                ID = x.FilesId,
                                FileName = x.FilesName,
                                FileNameOri = x.FilesName,
                                FileCategory = x.TypeDescription,
                                FileType = x.TypeDescription,
                                Url = $"{tpopEndpoint}/api/tpop/CentralizedFile?id={x.FilesId}"
                            }).ToList()
                        };

                        #region Logic Get Warehouse and yard leaders
                        var warehousePICXupj = string.Empty;
                        var warehousePIC = param.UserId;

                        // Get Warehouse PIC XUPJ
                        if (!string.IsNullOrEmpty(warehousePIC))
                        {
                            var warehousePICUserAccess = _efDbContext.UserAccesses
                                .Where(ua => ua.UserID == warehousePIC)
                                .Select(ua => new { ua.UserID, ua.Email })
                                .FirstOrDefault();

                            if (warehousePICUserAccess != null && !string.IsNullOrEmpty(warehousePICUserAccess.Email))
                            {
                                var warehousePICResult = _serviceDataPR.GetUserXupjByMultipleEmailsForCentralized(
                                       new List<string> { warehousePICUserAccess.UserID + "@trakindo.co.id" }
                                    );
                                if (!warehousePICResult.Error && warehousePICResult.Employee != null && warehousePICResult.Employee.Any())
                                {
                                    warehousePICXupj = warehousePICResult.Employee.First().Employee_Xupj;
                                }
                            }
                        }

                        // Get Yard Leaders XUPJ
                        var yardLeaderList = new List<YardLeaderItem>();
                        if (mapper.Files != null && mapper.Files.Any())
                        {
                            var bastFiles = mapper.Files.Where(f => f.TypeDescription == "BAST" &&
                                                                   f.FileAssignee != null &&
                                                                   f.FileAssignee.Any()).ToList();

                            if (bastFiles.Any())
                            {

                                var employeeIds = bastFiles
                                    .SelectMany(f => f.FileAssignee)
                                    .Where(a => !string.IsNullOrEmpty(a.EmployeeId))
                                    .Select(a => a.EmployeeId)
                                    .Distinct()
                                    .ToList();


                                var userAccessData = _efDbContext.UserAccesses
                                    .Where(ua => employeeIds.Contains(ua.UserID))
                                    .Select(ua => ua.UserID)
                                    .Distinct()
                                    .ToList();

                                if (userAccessData.Any())
                                {
                                    var emails = userAccessData.Select(userID => $"{userID}@trakindo.co.id").ToList();
                                    var yardLeaderResult = _serviceDataPR.GetUserXupjByMultipleEmailsForCentralized(emails);

                                    if (!yardLeaderResult.Error && yardLeaderResult.Employee != null)
                                    {
                                        yardLeaderList = yardLeaderResult.Employee
                                            .Select(emp => new YardLeaderItem
                                            {
                                                XUPJ = emp.Employee_Xupj
                                            })
                                            .Distinct()
                                            .ToList();
                                    }
                                }
                            }
                        }
                        #endregion

                        payload.__PARAM__ = new TPOPCentralizedRequestParam
                        {
                            WarehousePIC = warehousePICXupj,
                            YardLeader = yardLeaderList
                        };

                        var appId = System.Configuration.ConfigurationManager.AppSettings["Centralized_TPOP_AppId"].ToString();
                        var docNumber = oldDoc.DocumentNumber;
                        var getCreator = GetUserByid(oldDoc.CreatedBy);

                        var requestor = new
                        {
                            UserId = getCreator.UserID,
                            UserName = getCreator.FullName,
                            UserEmail = getCreator.Email
                        };
                        var requestorJson = JsonConvert.SerializeObject(requestor);
                        var fieldData = JsonConvert.SerializeObject(payload);
                        var action = "submit";
                        var comment = "Submit";
                        var deviceSource = "Web";
                        #endregion

                        #region Prepare HTTP Request
                        form.Add(new StringContent(appId), "AppId");
                        form.Add(new StringContent(docNumber), "DocumentNumber");
                        form.Add(new StringContent(requestorJson), "Requestor");
                        form.Add(new StringContent(fieldData, Encoding.UTF8, "application/json"), "FieldData");
                        form.Add(new StringContent(action), "Action");
                        form.Add(new StringContent(comment), "Comment");
                        form.Add(new StringContent(deviceSource), "DeviceSource");
                        var centralizedUrl = System.Configuration.ConfigurationManager.AppSettings["Centralized_Endpoint"].ToString();

                        var bearerToken = "DEV.MODE"; //for dev;
                        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
                        #endregion

                        #region Send Request to Centralized API
                        try
                        {
                            var response = httpClient.PostAsync($"{centralizedUrl}/api/MyRequest", form).Result;
                            var responseBody = response.Content.ReadAsStringAsync().Result;
                            //Log.Information("TPOP - API Request | User: {User} | Endpoint: {Endpoint} | Method: {Method} | Payload: {Payload}",
                            //requestorJson,
                            //$"{centralizedUrl}/api/MyRequest",
                            //"POST",
                            //fieldData);
                        }
                        catch (Exception e)
                        {
                            //Log.Error(
                            //    e,
                            //    "TPOP - API Error | User: {User} | Endpoint: {Endpoint} | Method: {Method} | Payload: {@Payload}",
                            //    requestorJson,
                            //    $"{centralizedUrl}/api/MyRequest",
                            //    "POST",
                            //    fieldData
                            //);
                            throw new Exception("Failed to create request", e);

                        }
                        #endregion
                    }
                    #endregion                    
                }
                #region Centralized - checking
                var IsCentralized_apiData = Task.Run(async () =>
                await IsCentralized(oldDoc.DocumentNumber)
                ).Result;
                #endregion
                #endregion


                //Send Email logic: if from centralized 
                //Log.Information("TPOP - checking logic email | IsCentralized_apiData: {IsCentralized_apiData} | File Status: {Status}",
                //           IsCentralized_apiData.ToString(), mapper.Status );
                if (!IsCentralized_apiData)
                {
                    SendEmailsInvoiceStatus(mapper);
                }
                else if (IsCentralized_apiData && mapper.Status == (int)DocStatus.Rejected && userRole == UserRoles.IW_Warehouse_PIC.ToString())
                {
                    SendEmailsInvoiceStatus(mapper);
                }
                else if (IsCentralized_apiData &&
                         (mapper.Status == (int)DocStatus.ActionNeeded || mapper.Status == (int)DocStatus.Completed) &&
                         userRole != UserRoles.IW_Yard_Leader.ToString() &&
                         userRole != UserRoles.IW_Warehouse_Manager.ToString())
                {
                    SendEmailsInvoiceStatus(mapper);
                }

                string jsonMapper = Newtonsoft.Json.JsonConvert.SerializeObject(mapper, Newtonsoft.Json.Formatting.Indented);
                //Log.Information("TPOP - checking final data mapper | data: {data}",
                //         jsonMapper);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DocumentDTO UpdateFilesRevisionNote(UpdateFileRevisionNote param)
        {
            try
            {
                if (param?.DocumentID > 0)
                {
                    var oldData = _context.Document
                        .Include("Files.FilesStatusHistory")
                        .Include(x => x.DocumentStatusHistory)
                        .FirstOrDefault(X => X.DocumentID == param.DocumentID);

                    var oldFiles = oldData?.Files;
                    if (param?.Files?.Any() ?? false)
                    {
                        foreach (var item in param?.Files)
                        {
                            var selectedData = oldFiles.FirstOrDefault(x => x.FilesId == item.FilesId);
                            selectedData.FilesName = item?.FilesName;
                            selectedData.FilesStatus = Convert.ToInt32(FileStatus.WaitingForVerificationVendor);
                            selectedData.RevisedByEmployeeId = param.UserId;
                            selectedData.UpdatedBy = param.UserId;
                            selectedData.UpdatedDate = DateTime.Now;

                            var fileStatusHistory = new FilesStatusHistory()
                            {
                                EmployeeId = param.UserId,
                                PositionName = UserRoles.IW_Vendor.ToString(),
                                Status = Convert.ToInt32(FileStatus.Resubmitted),
                                Description = "Revise - " + item?.RevisedReason,
                                UpdatedBy = param.UserId,
                                UpdatedDate = DateTime.Now
                            };

                            selectedData.FilesStatusHistory.Add(fileStatusHistory);

                            var fileStatusHistory1 = new FilesStatusHistory()
                            {
                                EmployeeId = param.UserId,
                                PositionName = UserRoles.IW_Vendor.ToString(),
                                Status = Convert.ToInt32(FileStatus.WaitingForVerificationVendor),
                                Description = "Revise - " + item?.RevisedReason,
                                UpdatedBy = param.UserId,
                                UpdatedDate = DateTime.Now
                            };

                            selectedData.FilesStatusHistory.Add(fileStatusHistory1);
                        }
                    }

                    List<int> actionNeededFileStatus = new List<int>()
                    {
                        Convert.ToInt32(FileStatus.ActionNeededRevisionRequired),
                        Convert.ToInt32(FileStatus.ActionNeededWaitingHardCopy)
                    };

                    bool isNeedAction = oldFiles.Any(x => actionNeededFileStatus.Contains(x.FilesStatus));
                    if (!isNeedAction)
                    {
                        oldData.Status = Convert.ToInt32(DocStatus.Inprogress);
                        oldData.UpdatedBy = param.UserId;
                        oldData.UpdatedDate = DateTime.Now;

                        var newItem = new DocumentStatusHistory();
                        newItem.EmployeeId = param.UserId;
                        newItem.DocumentId = param.DocumentID;
                        newItem.PositionName = UserRoles.IW_Vendor.ToString();
                        newItem.Status = Convert.ToInt32(DocStatus.Inprogress);
                        newItem.CreatedBy = param.UserId;
                        newItem.CreatedDate = DateTime.Now;
                        oldData.DocumentStatusHistory.Add(newItem);
                    }

                    _context.SaveChanges();
                    var mapper = Mapper.Map<DocumentDTO>(oldData);
                    return mapper;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<IWUserAccessDto> GetListUserByRoleName(string roleName)
        {
            List<IWUserAccessDto> userList = new List<IWUserAccessDto>();
            var roleId = _efDbContext.RoleAccesses.FirstOrDefault(x => x.RoleName.Equals(roleName))?.RoleID;
            if (roleId != null && roleId > 0)
            {
                var userIds = _efDbContext.UserAccess_Role.Where(x => x.RoleID == roleId)?.Select(x => x.UserID).ToList();
                var userListData = _efDbContext.UserAccesses.Where(x => userIds.Contains(x.UserID)).ToList();
                userList = Mapper.Map<List<IWUserAccessDto>>(userListData);
            }
            return userList;
        }

        public List<IWUserAccessDto> GetListUserByid(List<string> userIds)
        {
            List<IWUserAccessDto> userList = new List<IWUserAccessDto>();
            var userListData = _efDbContext.UserAccesses.Where(x => userIds.Contains(x.UserID)).ToList();
            userList = Mapper.Map<List<IWUserAccessDto>>(userListData);
            return userList;
        }

        public IWUserAccessDto GetUserByid(string userId)
        {
            IWUserAccessDto user = new IWUserAccessDto();
            var userListData = _efDbContext.UserAccesses.FirstOrDefault(x => x.UserID.Equals(userId));
            user = Mapper.Map<IWUserAccessDto>(userListData);
            return user;
        }

        public string FilterUserRole(string userRoles)
        {
            var userRole = string.Empty;
            if (userRoles.Contains(UserRoles.IW_Vendor.ToString()))
            {
                userRole = UserRoles.IW_Vendor.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Warehouse_PIC.ToString()))
            {
                userRole = UserRoles.IW_Warehouse_PIC.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Yard_Leader.ToString()))
            {
                userRole = UserRoles.IW_Yard_Leader.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Warehouse_Manager.ToString()))
            {
                userRole = UserRoles.IW_Warehouse_Manager.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Division_Head.ToString()))
            {
                userRole = UserRoles.IW_Division_Head.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Chief_BOD.ToString()))
            {
                userRole = UserRoles.IW_Chief_BOD.ToString();
            }
            if (userRoles.Contains(UserRoles.IW_Finance.ToString()))
            {
                userRole = UserRoles.IW_Finance.ToString();
            }
            return userRole;
        }

        private string GenerateDocumentNumber()
        {
            int year = DateTime.Now.Year;
            string month = DateTime.Now.Month.ToString("00");
            //string randomString = RandomString(4);
            string Number = "0";
            string LastMonthDB = _context.Document.Where(x => x.Status != (int)DocStatus.Rejected).OrderByDescending(x => x.CreatedDate).Take(1).Select(x => x.DocumentNumber).FirstOrDefault();
            string LastMonth = LastMonthDB.Substring(9, 2);
            string lastnumber = LastMonthDB.Substring(12, 4);

            int oldNumber = 0;

            bool isNumber = int.TryParse(lastnumber, out oldNumber);
            if (isNumber == false)
            {
                Number = "0001";
            }
            else
            {
                int intNumber = Convert.ToInt32(lastnumber);
                if (month == LastMonth)
                {
                    intNumber += 1;
                    if (intNumber > 9)
                    {
                        Number = "00" + intNumber;
                    }
                    else
                    {
                        Number = "000" + intNumber;
                    }
                }
                else
                {
                    Number = "0001";
                }
            }

            string docNumber = $"DOC/{year}/{month}/{Number}";
            bool isAlreadyExists = _context.Document.Any(x => x.DocumentNumber == docNumber && x.Status != (int)DocStatus.Rejected);
            if (isAlreadyExists)
                return GenerateDocumentNumber();
            else
                return docNumber?.ToUpper();
        }

        private string RandomString(int length)
        {
            const string pool = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var builder = new StringBuilder();

            for (var i = 0; i < length; i++)
            {
                var c = pool[_random.Next(0, pool.Length)];
                builder.Append(c);
            }

            return builder.ToString();
        }

        public DashboardDataDto GenerateDashboardData()
        {
            DashboardDataDto model = new DashboardDataDto();
            var data = _context.Document
                .Include(x => x.Files)
                .Where(x => x.IsActive).ToList();

            List<DashboardDataItemDto> numberOfInvoice = new List<DashboardDataItemDto>();
            var draftData = new DashboardDataItemDto
            {
                Label = DocStatus.Draft.ToString(),
                Value = data.Count(x => x.Status == (int)DocStatus.Draft)
            };
            numberOfInvoice.Add(draftData);

            var submitResubmitedData = new DashboardDataItemDto
            {
                Label = FileStatus.Submitted.ToString(),
                Value = data.Count(x => x.Status == (int)DocStatus.Inprogress)
            };
            numberOfInvoice.Add(submitResubmitedData);

            int statusPic = Convert.ToInt32(FileStatus.NeedVerificationWarehousePic);
            var waitingForVerification = new DashboardDataItemDto
            {
                Label = "Waiting for Verification",
                Value = data.Count(s => s.Files.Any(y => y.FilesStatus == statusPic) && s.Status != -1)
            };
            numberOfInvoice.Add(waitingForVerification);

            var waitingForApproval = new DashboardDataItemDto
            {
                Label = "Waiting for Approval",
                Value = 0
            };
            numberOfInvoice.Add(waitingForApproval);

            var needVerification = new DashboardDataItemDto
            {
                Label = "Need Verification",
                Value = 0
            };
            numberOfInvoice.Add(needVerification);

            var needApproval = new DashboardDataItemDto
            {
                Label = "Need Approval",
                Value = 0
            };
            numberOfInvoice.Add(needApproval);

            var actionNeededRevisionRequired = new DashboardDataItemDto
            {
                Label = "Action Needed - Revision Required",
                Value = data.Count(s => s.Files.Any(y => y.FilesStatus == 8) && s.Status != -1)
            };
            numberOfInvoice.Add(actionNeededRevisionRequired);

            var actionNeededHardCopy = new DashboardDataItemDto
            {
                Label = "Action Needed - Waiting for Hard Copy",
                Value = data.Count(s => s.Files.Any(y => y.FilesStatus == 9) && s.Status != -1)
            };
            numberOfInvoice.Add(actionNeededHardCopy);

            var submitToFinance = new DashboardDataItemDto
            {
                Label = "Submitted to Finance",
                Value = data.Count(s => s.Files.Any(y => y.FilesStatus == 10) && s.Status != -1)
            };
            numberOfInvoice.Add(submitToFinance);

            var completed = new DashboardDataItemDto
            {
                Label = "Completed",
                Value = data.Count(s => s.Status == (int)DocStatus.Completed)
            };
            numberOfInvoice.Add(completed);

            var rejected = new DashboardDataItemDto
            {
                Label = "Completed",
                Value = data.Count(s => s.Status == (int)DocStatus.Rejected)
            };
            numberOfInvoice.Add(rejected);
            model.NumberOfInvoice = numberOfInvoice;

            //in thousand
            List<DashboardDataItemDto> numberOfInvoiceThousand = new List<DashboardDataItemDto>();
            var draftDataThousand = new DashboardDataItemDto
            {
                Label = DocStatus.Draft.ToString(),
                Value = data.Where(x => x.Status == (int)DocStatus.Draft).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(draftDataThousand);

            var submitResubmitedDataThousand = new DashboardDataItemDto
            {
                Label = FileStatus.Submitted.ToString(),
                Value = data.Where(x => x.Status == (int)DocStatus.Inprogress).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(submitResubmitedDataThousand);

            var waitingForVerificationThousand = new DashboardDataItemDto
            {
                Label = "Waiting for Verification",
                Value = data.Where(s => s.Files.Any(y => y.FilesStatus == statusPic) && s.Status != -1).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(waitingForVerificationThousand);

            var waitingForApprovalThousand = new DashboardDataItemDto
            {
                Label = "Waiting for Approval",
                Value = 0
            };
            numberOfInvoiceThousand.Add(waitingForApprovalThousand);

            var needVerificationThousand = new DashboardDataItemDto
            {
                Label = "Need Verification",
                Value = 0
            };
            numberOfInvoiceThousand.Add(needVerificationThousand);

            var needApprovalThousand = new DashboardDataItemDto
            {
                Label = "Need Approval",
                Value = 0
            };
            numberOfInvoiceThousand.Add(needApprovalThousand);

            var actionNeededRevisionRequiredThousand = new DashboardDataItemDto
            {
                Label = "Action Needed - Revision Required",
                Value = data.Where(s => s.Files.Any(y => y.FilesStatus == 8) && s.Status != -1).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(actionNeededRevisionRequiredThousand);

            var actionNeededHardCopyThousand = new DashboardDataItemDto
            {
                Label = "Action Needed - Waiting for Hard Copy",
                Value = data.Where(s => s.Files.Any(y => y.FilesStatus == 9) && s.Status != -1).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(actionNeededHardCopyThousand);

            var submitToFinanceThousand = new DashboardDataItemDto
            {
                Label = "Submitted to Finance",
                Value = data.Where(s => s.Files.Any(y => y.FilesStatus == 10) && s.Status != -1).Sum(x => x.TotalAmountTax ?? 0)
            };
            numberOfInvoiceThousand.Add(submitToFinanceThousand);

            var completedThousand = new DashboardDataItemDto
            {
                Label = DocStatus.Completed.ToString(),
                Value = data.Count(s => s.Status == (int)DocStatus.Completed)
            };
            numberOfInvoiceThousand.Add(completedThousand);

            var rejectedThousand = new DashboardDataItemDto
            {
                Label = DocStatus.Rejected.ToString(),
                Value = data.Count(s => s.Status == (int)DocStatus.Rejected)
            };
            numberOfInvoiceThousand.Add(rejectedThousand);
            model.NumberOfInvoiceThousands = numberOfInvoiceThousand;

            return model;
        }

        public List<int> SendHardCopy(List<SendHardCopyRequest> paramsRequest)
        {
            var documentIds = paramsRequest?.Select(x => x.DocumentID).ToList();
            var oldData = _context.Document.Where(x => documentIds.Contains(x.DocumentID));
            foreach (var data in oldData)
            {
                var selectedParam = paramsRequest.FirstOrDefault(x => x.DocumentID == data.DocumentID);
                data.TypeSendHardCopy = selectedParam?.TypeSendHardCopy;
                data.RecipientName = selectedParam?.RecipientName;
                data.AWBNumber = selectedParam?.AWBNumber;
                data.ExpeditionService = selectedParam?.ExpeditionService;
                data.DeliveryDate = selectedParam?.DeliveryDate;
                data.CourierName = selectedParam?.CourierName;
                data.UpdatedBy = selectedParam.UserId;
                data.UpdatedDate = DateTime.Now;
            }

            _context.SaveChanges();
            return documentIds;
        }

        public List<DisplayValueDto> GetListIONumbers(int limit, string searchTerm)
        {
            Expression<Func<IONumber, bool>> whereCondition = s => true;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                whereCondition = whereCondition.And(x => x.AUFNR.Contains(searchTerm) || x.Description.Contains(searchTerm));
            }
            var datas = _context.IONumbers.Where(whereCondition).Take(limit).Select(x => new DisplayValueDto
            {
                Display = x.Description,
                Value = x.AUFNR
            }).ToList();
            return datas;
        }

        public List<DisplayValueDto> GetListCostCenters(int limit, string searchTerm)
        {
            Expression<Func<CostCenter, bool>> whereCondition = s => true;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                whereCondition = whereCondition.And(x => x.CostCenterKey.Contains(searchTerm) || x.CCDesc.Contains(searchTerm));
            }

            var dbResult = _context.CostCenters.Where(whereCondition).Take(limit).Select(x => new DisplayValueDto
            {
                Display = x.CCDesc,
                Value = x.CostCenterKey
            }).ToList(); ;

            return dbResult;
        }

        public List<DisplayValueDto> GetListGlAccounts(int limit, string searchTerm)
        {
            Expression<Func<GlAccount, bool>> whereCondition = s => true;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                whereCondition = whereCondition.And(x => x.GLAccount.Contains(searchTerm) || x.GLDesc.Contains(searchTerm));
            }

            var dbResult = _context.GlAccounts.Where(whereCondition).Take(limit).Select(x => new DisplayValueDto
            {
                Display = x.GLDesc,
                Value = x.GLAccount
            }).ToList(); ;

            return dbResult;
        }

        public List<DocumentStatusHistoryDTO> GetHistoryDocumentByDocumentId(int documentId)
        {
            var datas = _context.DocumentStatusHistory.Where(x => x.DocumentId == documentId).OrderByDescending(x => x.CreatedDate).ToList();
            return Mapper.Map<List<DocumentStatusHistoryDTO>>(datas);
        }

        public List<FilesStatusHistoryDTO> GetHistoryFilesByDocumentId(int documentId)
        {

            #region centralized
            //Data Centralized           
            var document = _context.Document.Where(x => x.DocumentID == documentId).OrderBy(x => x.CreatedDate).FirstOrDefault();
            var apiData = Task.Run(async () =>
                await GetApprovalMatrixFromCentralized(document.DocumentNumber)
            ).Result;
            if (apiData != null && apiData.Any())
            {
                return apiData;
            }
            #endregion
            var filesId = _context.Files.Where(x => x.DocumentId == documentId && (x.IsActive ?? false)).Select(x => x.FilesId).ToList();
            var datas = _context.FilesStatusHistory.Where(x => filesId.Contains(x.FilesId ?? 0)).OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Status);
            var map = Mapper.Map<List<FilesStatusHistoryDTO>>(datas);
            var userIds = map.Where(x => !string.IsNullOrEmpty(x.EmployeeId)).Select(x => x.EmployeeId).ToList();
            var listUser = GetListUserByid(userIds);
            foreach (var item in map)
            {
                var selectedUser = listUser.FirstOrDefault(x => x.UserID.Equals(item?.EmployeeId))?.FullName;
                item.FullName = selectedUser;
            }
            return map;

        }

        public List<DocumentStatusHistoryDTO> GetLogHistory(int documentId)
        {
            var latestStatuses = _context.DocumentStatusHistory
                .Where(x => x.DocumentId == documentId && (x.IsActive ?? false))
                .GroupBy(x => new { x.EmployeeId, x.PositionName })
                .Select(g => g.OrderByDescending(x => x.CreatedDate).FirstOrDefault())
                .OrderBy(x => x.CreatedDate)
                .ToList();

            var result = Mapper.Map<List<DocumentStatusHistoryDTO>>(latestStatuses);


            var userIds = result.Where(x => !string.IsNullOrEmpty(x.EmployeeId))
                .Select(x => x.EmployeeId).Distinct().ToList();
            var users = GetListUserByid(userIds).ToDictionary(x => x.UserID, x => x.FullName);

            var requestorId = _context.DocumentStatusHistory
            .Where(x => x.DocumentId == documentId && (x.IsActive ?? false))
            .OrderBy(x => x.CreatedDate)
            .Select(x => x.EmployeeId)
            .FirstOrDefault();

            var hasResubmitted = _context.FilesStatusHistory
                .Any(fh => _context.Files.Any(f => f.DocumentId == documentId && f.FilesId == fh.FilesId)
                           && fh.Status == 2 && (fh.IsActive ?? false)); // Status 2 = Resubmitted


            foreach (var item in result)
            {
                item.FullName = users.ContainsKey(item.EmployeeId) ? users[item.EmployeeId] : null;
                item.StatusDescription = GetSimpleStatusDescription(item.EmployeeId, item.Status, hasResubmitted, requestorId);
            }

            return result;
        }
        private string GetSimpleStatusDescription(string employeeId, int? status, bool hasResubmitted, string requestorId)
        {

            if (employeeId == requestorId && status == 1)
            {
                return hasResubmitted ? "Resubmitted" : "Submitted";
            }


            switch (status)
            {
                case -1:
                    return "Rejected";
                case 0:
                    return "Draft";
                case 1:
                    return "Approved";
                case 2:
                    return "Approved";
                case 3:
                    return "Completed";
                default:
                    return "Unknown";
            }
        }
        public bool SendEmailIW(string code, long documentId, List<string> receipents, string subject, string body, Attachment attachment = null)
        {
            MailMessage mailMessage = new MailMessage();
            bool IsSend = false;
            var status = String.Empty;
            try
            {
                //var client = new SmtpClient(ConfigurationManager.AppSettings["SMTPAddress"])
                //{
                //    UseDefaultCredentials = bool.Parse(ConfigurationManager.AppSettings["SMTPAuthAnonymous"]),
                //    Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUserName"], ConfigurationManager.AppSettings["SMTPPassword"]),
                //    Port = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]),
                //    EnableSsl = bool.Parse(ConfigurationManager.AppSettings["SMTPSSL"])
                //};

                var smtpAddress = ConfigurationManager.AppSettings["SMTPAddress"];
                var smtpAuthAnonymous = ConfigurationManager.AppSettings["SMTPAuthAnonymous"];
                var smtpUserName = ConfigurationManager.AppSettings["SMTPUserName"];
                var smtpPassword = ConfigurationManager.AppSettings["SMTPPassword"];
                var smtpPort = ConfigurationManager.AppSettings["SMTPPort"];
                var smtpSSL = ConfigurationManager.AppSettings["SMTPSSL"];

                if (string.IsNullOrEmpty(smtpAddress))
                    throw new ArgumentNullException(nameof(smtpAddress), "SMTP Address cannot be null or empty.");
                if (string.IsNullOrEmpty(smtpAuthAnonymous))
                    throw new ArgumentNullException(nameof(smtpAuthAnonymous), "SMTP Auth Anonymous cannot be null or empty.");
                if (string.IsNullOrEmpty(smtpUserName))
                    throw new ArgumentNullException(nameof(smtpUserName), "SMTP UserName cannot be null or empty.");
                if (string.IsNullOrEmpty(smtpPassword))
                    throw new ArgumentNullException(nameof(smtpPassword), "SMTP Password cannot be null or empty.");
                if (string.IsNullOrEmpty(smtpPort))
                    throw new ArgumentNullException(nameof(smtpPort), "SMTP Port cannot be null or empty.");
                if (string.IsNullOrEmpty(smtpSSL))
                    throw new ArgumentNullException(nameof(smtpSSL), "SMTP SSL cannot be null or empty.");

                var client = new SmtpClient(smtpAddress)
                {
                    UseDefaultCredentials = bool.Parse(smtpAuthAnonymous),
                    Credentials = new NetworkCredential(smtpUserName, smtpPassword),
                    Port = Convert.ToInt32(smtpPort),
                    EnableSsl = bool.Parse(smtpSSL)
                };

                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["SMTPUserName"]);
                mailMessage.Body = body;
                mailMessage.Subject = subject;
                mailMessage.IsBodyHtml = true;
                if (attachment != null)
                    mailMessage.Attachments.Add(attachment);
                foreach (var receipent in receipents)
                    mailMessage.To.Add(receipent);
                            
                client.Send(mailMessage);
                IsSend = true;
                return true;
            }
            catch (SmtpException smtpEx)
            {
                // Log detailed SMTP exceptions
                Console.WriteLine($"SMTP Exception: {smtpEx.Message}");
                Console.WriteLine($"Status Code: {smtpEx.StatusCode}");
                status = smtpEx.Message;
                return false;
            }
            catch (Exception ex)
            {
                IsSend = false;
                return false;
            }
            finally
            {
                string recipientArray = String.Join(";", receipents);

                var DataLogEmail = new LogEmail()
                {
                    Code = code,
                    TrxId = documentId,
                    From = mailMessage.From.ToString(),
                    To = recipientArray,
                    CC = "",
                    Subject = subject,
                    Body = body,
                    Status = status,
                    IsSend = IsSend,
                    CreatedBy = "SYSTEM",
                    CreatedDate = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedDate = DateTime.Now
                };
                _context.LogEmail.Add(DataLogEmail);
                _context.SaveChanges();
            }
        }

        public byte[] DownloadMultipleFileAsZip(int documentId)
        {
            string pathTempFolder = System.Web.HttpContext.Current.Server.MapPath("~/Upload/IW/temp/");
            string pathfileFolder = System.Web.HttpContext.Current.Server.MapPath("~/Upload/IW/");
            var fileName = string.Format("{0}_InvoiceWarehouse.zip", DateTime.Today.Date.ToString("dd-MM-yyyy") + "_" + RandomString(25));
            string outputhPath = Path.Combine(pathTempFolder, fileName);
            var data = _context.Files.Where(x => x.DocumentId == documentId && x.IsActive == true);
            if (!data.Any()) return null;

            if (!Directory.Exists(pathTempFolder))
                Directory.CreateDirectory(pathTempFolder);

            using (ZipOutputStream s = new ZipOutputStream(File.Create(outputhPath)))
            {
                byte[] buffer = new byte[4096];

                foreach (var file in data)
                {
                    string filePath = Path.Combine(pathfileFolder, file?.FilesName);
                    if (File.Exists(filePath))
                    {
                        ZipEntry entry = new ZipEntry(file?.FilesName)
                        {
                            IsUnicodeText = true
                        };
                        s.PutNextEntry(entry);
                        WebClient wc = new WebClient();
                        using (Stream stream = wc.OpenRead(filePath))
                        {
                            int sourceBytes;
                            do
                            {
                                sourceBytes = stream.Read(buffer, 0, buffer.Length);
                                s.Write(buffer, 0, sourceBytes);
                            } while (sourceBytes > 0);
                        }
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();
            }

            byte[] finalResult = File.ReadAllBytes(outputhPath);
            if (File.Exists(outputhPath))
                File.Delete(outputhPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(string.Format("No Files found"));

            return finalResult;
        }

        public List<AuthorizationLimitSettingsDTO> GetAuthLimitList()
        {
            var authLimit = _context.AuthorizationLimitSettings.Where(x => x.IsActive).OrderBy(x => x.StartAmount).ToList();
            var userIds = authLimit.Select(x => x.EmployeeId).ToList();
            var userListData = _efDbContext.UserAccesses.Where(x => userIds.Contains(x.UserID)).ToList();
            var map = Mapper.Map<List<AuthorizationLimitSettingsDTO>>(authLimit);
            foreach (var item in map)
            {
                var fullName = userListData.Where(x => x.UserID.ToLower() == item.EmployeeId.ToLower()).Select(s => s.FullName).FirstOrDefault();
                item.EmployeeName = fullName;
            }
            return map;
        }

        public List<AuthLimitDTO> GetMasterAuthLimitList()
        {
            var result = new List<AuthLimitDTO>();
            var roles = _efDbContext.RoleAccesses.Where(x => x.RoleName.ToUpper() == UserRoles.IW_Division_Head.ToString() || x.RoleName == UserRoles.IW_Chief_BOD.ToString()).ToList();
            var roleIds = roles?.Select(x => x.RoleID).ToList();
            var userAccessRole = _efDbContext.UserAccess_Role.Where(x => roleIds.Contains(x.RoleID))?.ToList();
            var userIds = userAccessRole?.Select(x => x.UserID).ToList();
            var userListData = _efDbContext.UserAccesses.Where(x => userIds.Contains(x.UserID)).ToList();
            foreach (var item in userListData)
            {
                var roleid = userAccessRole.Where(x => x.UserID.ToLower() == item.UserID.ToLower()).Select(x => x.RoleID).FirstOrDefault();
                var authlimit = new AuthLimitDTO();
                authlimit.EmployeeId = item.UserID;
                authlimit.EmployeeName = item.FullName;
                authlimit.RoleId = roleid;
                authlimit.RoleName = roles.Where(x => x.RoleID == roleid).Select(x => x.RoleName).FirstOrDefault();
                authlimit.RoleDesc = roles.Where(x => x.RoleID == roleid).Select(x => x.Description).FirstOrDefault();
                result.Add(authlimit);
            }
            return result;
        }

        public CurrencyDTO GetCurrencyRate()
        {
            try
            {
                //var conversionQuery = "SELECT TOP 1 [GDATU],[UKURS] FROM EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                var conversionQuery = "SELECT TOP 1 [GDATU],[UKURS] FROM [TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                var conversionRateResult = _context.Database.SqlQuery<CurrencyDTO>(conversionQuery).FirstOrDefault();

                return conversionRateResult;
            }
            catch
            {
                return new CurrencyDTO();
            }
        }

        public int UpdateAuthLimit(AuthLimitRequest param)
        {
            var authLimit = _context.AuthorizationLimitSettings.ToList();
            var map = Mapper.Map<List<AuthorizationLimitSettings>>(param.Data);
            foreach (var item in authLimit)
            {
                item.StartAmount = map.Where(x => x.ID == item.ID).Select(x => x.StartAmount).FirstOrDefault();
                item.EndAmount = map.Where(x => x.ID == item.ID).Select(x => x.EndAmount).FirstOrDefault();
                item.UpdatedBy = param.UserId;
                item.UpdatedDate = DateTime.Now;
            }
            _context.SaveChanges();
            return 1;
        }

        public static void SendDBMail(string emailCode, long documentID, string from, string to, string cc, string subject, string body)
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.Domain.InvoiceWarehouseContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@EmailCode", emailCode == null ? "" : emailCode));
                    parameterList.Add(new SqlParameter("@ID", documentID));
                    parameterList.Add(new SqlParameter("@From", from == null ? "" : from));
                    parameterList.Add(new SqlParameter("@To", to == null ? "" : to));
                    parameterList.Add(new SqlParameter("@Cc", cc));
                    parameterList.Add(new SqlParameter("@Subject", subject));
                    parameterList.Add(new SqlParameter("@Body", body));
                    SqlParameter[] parameters = parameterList.ToArray();
                    db.DbContext.Database.ExecuteSqlCommand(@"exec [dbo].[SP_SendEmailDR] @EmailCode, @ID, @From, @To, @Cc, @Subject, Body", parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Centralized Approval
        public DocumentDTO GetDocumentByDocNumber(string DocumentNumber)
        {
            var dbResult = _context.Document
                .Include(x => x.Files)
                .Include(x => x.PricingDetail)
                .FirstOrDefault(x => x.DocumentNumber == DocumentNumber);
            return Mapper.Map<DocumentDTO>(dbResult);
        }
        public string GetFileName(int fileId)
        {
            var file = _context.Files.FirstOrDefault(x => x.FilesId == fileId);
            return file?.FilesName;
        }
        public async Task<List<DocumentStatusHistoryDTO>> GetApprovalLogFromCentralized(string documentNumber) // tuning soon
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
                    // Get Transaction_Id by document number
                    var documentUrl = $"{centralizedUrl}/api/MyDocument";
                    var documentFormData = new MultipartFormDataContent();
                    documentFormData.Add(new StringContent(documentNumber), "documentNumber");
                    var documentResponse = await httpClient.PostAsync(documentUrl, documentFormData);
                    if (!documentResponse.IsSuccessStatusCode)
                        return new List<DocumentStatusHistoryDTO>();

                    var documentJsonResponse = await documentResponse.Content.ReadAsStringAsync();
                    dynamic documentApiResponse = JsonConvert.DeserializeObject(documentJsonResponse);

                    if (documentApiResponse?.Data == null || documentApiResponse.Data.Count == 0)
                        return new List<DocumentStatusHistoryDTO>();

                    int transactionId = (int)documentApiResponse.Data[0].Transaction_Id;


                    var taskDetailUrl = $"{centralizedUrl}/api/MyTaskDetail";
                    var taskDetailFormData = new MultipartFormDataContent();
                    taskDetailFormData.Add(new StringContent(transactionId.ToString()), "transactionId");
                    var taskDetailResponse = await httpClient.PostAsync(taskDetailUrl, taskDetailFormData);
                    if (!taskDetailResponse.IsSuccessStatusCode)
                        return new List<DocumentStatusHistoryDTO>();

                    var taskDetailJsonResponse = await taskDetailResponse.Content.ReadAsStringAsync();
                    dynamic taskDetailApiResponse = JsonConvert.DeserializeObject(taskDetailJsonResponse);


                    if (taskDetailApiResponse?.DataHistory == null)
                        return new List<DocumentStatusHistoryDTO>();

                    return ((IEnumerable<dynamic>)taskDetailApiResponse.DataHistory).Select(x => new DocumentStatusHistoryDTO
                    {
                        DocumentStatusHistoryId = (int)x.Sequence,
                        EmployeeId = (string)x.Approver_User ?? "",
                        DocumentId = null,
                        PositionName = (string)x.Role_Name ?? "",
                        FullName = (string)x.Approver_Name ?? "",
                        Status = null,
                        StatusDescription = (string)x.Approval_Status ?? "",
                        Description = (string)x.Comment ?? "",
                        CreatedDate = (DateTime?)x.Created_Date,
                        CreatedBy = (string)x.Approver_User ?? "",
                        UpdatedDate = (DateTime?)x.Created_Date,
                        UpdatedBy = (string)x.Approver_User ?? "",
                        IsActive = true
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                return new List<DocumentStatusHistoryDTO>();
            }

        }

        public async Task<List<FilesStatusHistoryDTO>> GetApprovalMatrixFromCentralized(string documentNumber)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                    var taskDetailUrl = $"{centralizedUrl}/api/MyWorkflow";
                    var taskDetailFormData = new MultipartFormDataContent();
                    taskDetailFormData.Add(new StringContent(documentNumber), "documentNumber");
                    var taskDetailResponse = await httpClient.PostAsync(taskDetailUrl, taskDetailFormData);
                    if (!taskDetailResponse.IsSuccessStatusCode)
                        return new List<FilesStatusHistoryDTO>();

                    var taskDetailJsonResponse = await taskDetailResponse.Content.ReadAsStringAsync();
                    dynamic taskDetailApiResponse = JsonConvert.DeserializeObject(taskDetailJsonResponse);
                    if (taskDetailApiResponse?.Data == null)
                        return new List<FilesStatusHistoryDTO>();

                    var dataList = ((IEnumerable<dynamic>)taskDetailApiResponse.Data).ToList();


                    var approvalDates = new Dictionary<string, DateTime?>();

                    try
                    {
                        var logUrl = $"{centralizedUrl}/api/MyLog";
                        var logFormData = new MultipartFormDataContent();
                        logFormData.Add(new StringContent(documentNumber), "documentNumber");
                        var logResponse = await httpClient.PostAsync(logUrl, logFormData);

                        if (logResponse.IsSuccessStatusCode)
                        {
                            var logJsonResponse = await logResponse.Content.ReadAsStringAsync();
                            dynamic logApiResponse = JsonConvert.DeserializeObject(logJsonResponse);

                            if (logApiResponse?.Data != null)
                            {
                                var logDataList = ((IEnumerable<dynamic>)logApiResponse.Data).ToList();


                                foreach (var logItem in logDataList)
                                {
                                    try
                                    {
                                        string approverUser = logItem.Approver_User?.ToString() ?? "";
                                        string sequence = logItem.Sequence?.ToString() ?? "";
                                        string key = $"{approverUser}_{sequence}";

                                        DateTime? approvalDate = null;
                                        if (logItem.Created_Date != null)
                                        {
                                            string dateString = logItem.Created_Date.ToString();
                                            DateTime logParsedDate;
                                            if (DateTime.TryParse(dateString, out logParsedDate))
                                            {
                                                approvalDate = logParsedDate;
                                            }
                                        }

                                        approvalDates[key] = approvalDate;
                                    }
                                    catch
                                    {

                                        continue;
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {

                    }

                    // Process main data
                    var sequenceGroups = dataList.GroupBy(x => Convert.ToInt32(x.Sequence)).ToList();
                    var duplicateSequences = sequenceGroups.Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

                    return dataList.Select(x =>
                    {
                        try
                        {
                            string approverUser = x.Approver_User?.ToString() ?? "";
                            string sequence = x.Sequence?.ToString() ?? "";
                            string key = $"{approverUser}_{sequence}";

                            // CreatedDate logic
                            DateTime? createdDate = null;
                            string approvalStatus = x.Approval_Status?.ToString() ?? "";


                            if (!approvalStatus.Contains("Waiting") && !approvalStatus.Contains("Queue"))
                            {

                                if (approvalDates.ContainsKey(key) && approvalDates[key].HasValue)
                                {
                                    createdDate = approvalDates[key];
                                }
                                else if (x.Created_Date != null)
                                {
                                    string fallbackDateString = x.Created_Date.ToString();
                                    DateTime fallbackDate;
                                    if (DateTime.TryParse(fallbackDateString, out fallbackDate))
                                    {
                                        createdDate = fallbackDate;
                                    }
                                }
                            }


                            DateTime? updatedDate = null;
                            if (x.Created_Date != null)
                            {
                                string updatedDateString = x.Created_Date.ToString();
                                DateTime parsedUpdatedDate;
                                if (DateTime.TryParse(updatedDateString, out parsedUpdatedDate))
                                {
                                    updatedDate = parsedUpdatedDate;
                                }
                            }

                            return new FilesStatusHistoryDTO
                            {
                                FilesStatusHistoryId = Convert.ToInt32(x.Transaction_Id),
                                EmployeeId = approverUser,
                                DocumentId = null,
                                PositionName = duplicateSequences.Contains(Convert.ToInt32(x.Sequence))
                                 ? x.Role_Name?.ToString() ?? ""
                                 : x.Position_Approver?.ToString() ?? "",
                                FullName = x.Approver_Name?.ToString() ?? "",
                                Status = x.Approval_Status?.ToString() ?? "",
                                StatusDescription = x.Approval_Status?.ToString() ?? "",
                                Description = x.Role_Name?.ToString() ?? "",
                                CreatedDate = createdDate,
                                CreatedBy = approverUser,
                                UpdatedDate = updatedDate,
                                UpdatedBy = approverUser,
                                IsActive = true
                            };
                        }
                        catch
                        {

                            return new FilesStatusHistoryDTO
                            {
                                FilesStatusHistoryId = 0,
                                EmployeeId = "",
                                DocumentId = null,
                                PositionName = "",
                                FullName = "",
                                Status = "",
                                StatusDescription = "",
                                Description = "",
                                CreatedDate = null,
                                CreatedBy = "",
                                UpdatedDate = null,
                                UpdatedBy = "",
                                IsActive = true
                            };
                        }
                    }).Where(x => x.FilesStatusHistoryId > 0).ToList();
                }
            }
            catch (Exception ex)
            {
                return new List<FilesStatusHistoryDTO>();
            }
        }
        public IWUserAccessDto GetUserByEmail(string email)
        {
            IWUserAccessDto user = new IWUserAccessDto();
            var userListData = _efDbContext.UserAccesses.FirstOrDefault(x => x.Email.Equals(email));
            user = Mapper.Map<IWUserAccessDto>(userListData);
            return user;
        }
        public async Task<bool> IsCentralized(string documentNumber)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                    var documentUrl = $"{centralizedUrl}/api/MyDocument";
                    var documentFormData = new MultipartFormDataContent();
                    documentFormData.Add(new StringContent(documentNumber), "documentNumber");
                    var documentResponse = await httpClient.PostAsync(documentUrl, documentFormData);
                    if (!documentResponse.IsSuccessStatusCode)
                        return false;

                    var documentJsonResponse = await documentResponse.Content.ReadAsStringAsync();
                    dynamic documentApiResponse = JsonConvert.DeserializeObject(documentJsonResponse);

                    if (documentApiResponse?.Data == null || documentApiResponse.Data.Count == 0)
                        return false;

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
    }
}