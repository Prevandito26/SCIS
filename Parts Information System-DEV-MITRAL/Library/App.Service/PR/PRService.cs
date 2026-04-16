using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain;
using App.Data.Domain.ESM;
//using App.Data.Domain.POST;
//using App.Data.Domain.PR;
using App.Data.DTO.PR;
//using App.Framework;
//using App.Service.EMP;
using Newtonsoft.Json;
//using NPOI.POIFS.FileSystem;
//using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data;
//using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.EMMA;
using App.Data.Domain.PR;
using System.IO;
using System.Net;
using System.Security.Policy;
using NPOI.HPSF;

namespace App.Service.PR
{
    public class PRService : PRContext
    {
        HelperAPIPR APIHelperPR = new HelperAPIPR();
        EmailServicePR EmailServicesPR = new EmailServicePR();

        private PREmployeeMaster FindEndUser(string endUserIdentifier)
        {
            if (string.IsNullOrWhiteSpace(endUserIdentifier))
            {
                return null;
            }

            int employeeId;
            if (int.TryParse(endUserIdentifier, out employeeId))
            {
                return this.PREmployeeMaster.FirstOrDefault(e => e.Employee_Id == employeeId);
            }

            return this.PREmployeeMaster.FirstOrDefault(e => e.SAP_User_ID == endUserIdentifier);
        }

        public async Task<GeneralResponsesHelperAPI> CreatePR(RequestPR Entity)
        {
            try
            {
                #region Initial Setup and Variables

                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == Entity.prNumber);
                decimal getFinalTotalAmountUSD = 0;
                string _kurs_usd = "0";
                //routing centralized action
                string actionForAPICentralized = "submit"; // default for new PR or draft
                if (existingPrHeader != null && !string.IsNullOrEmpty(existingPrHeader.ApprovalStatus)
                    && !existingPrHeader.ApprovalStatus.ToLower().Contains("draft"))
                {
                    actionForAPICentralized = "modify";
                }

                if(existingPrHeader != null && existingPrHeader.ApprovalStatus == "Revised")
                {
                       actionForAPICentralized = "revise";
                }
                #endregion

                #region Create New PR Header
                var prHeader = new PRHeaderDB
                {
                    PrNumber = Entity.prNumber,
                    HeaderNote = Entity.headerNote,
                    PrType = Entity.prType,
                    PrNumberSAP = null,
                    CustomerDataActivity = Entity.CustomerDataActivity,
                    PlantID = Entity.PlantID,
                    IFRS16ContractNumber = Entity.IFRS16ContractNumber,
                    PRDescription = Entity.PRDescription,
                    PRPurpose = Entity.PRPurpose,
                    DeliveryAddress = Entity.DeliveryAddress,
                    TotalLine = Entity.TotalLine,
                    RequestDate = Convert.ToDateTime(Entity.RequestDate),
                    SNEmployee = Entity.SNEmployee,
                    RequestName = Entity.RequestName,
                    Email = Entity.Email,
                    DepartementBranch = Entity.DepartementBranch,
                    BusinessArea = Entity.BusinessArea,
                    NoteForInternal = Entity.NoteForInternal,
                    NoteForVendor = Entity.NoteForVendor,
                    UploadedFilename = Entity.UploadedFilename,
                    ApprovalStatus = "Waiting For Approval",
                    EUSNEmployee = Entity.EUSNEmployee ?? Entity.SNEmployee,
                    EURequestName = Entity.EURequestName ?? Entity.RequestName,
                    EUEmail = Entity.EUEmail ?? Entity.Email,
                    EUDepartementBranch = Entity.EUDepartementBranch ?? Entity.DepartementBranch,
                    EUBusinessArea = Entity.EUBusinessArea ?? Entity.BusinessArea,
                    GLAccount = Entity.GLAccount,
                    isReviseAmount = 0,
                    isModify = 0

                };
                #endregion

                if (existingPrHeader == null)
                {
                    #region Create New PR Process
                    this.PRHeaders.Add(prHeader);
                    this.SaveChanges();

                    decimal totalAmount = 0;

                    #region Create PR Items for New PR
                    foreach (var item in Entity.items)
                    {
                        var prItem = new PRItemDB
                        {
                            PRHeaderId = prHeader.Id,
                            AccountAssignment = item.accountAssignment,
                            ItemCategory = item.itemCategory,
                            PurchasingGroup = item.purchasingGroup,
                            PurchasingOrganization = item.purchasingOrganization,
                            MaterialNumber = item.material,
                            UOM = item.unitOfMeasure,
                            ShortText = item.shortText,
                            RTN = item.trackingNumber,
                            ActivityUnit = item.activityUnit,
                            DescriptionItem = item.descriptionItem,
                            ValuationClass = item.valuationClass,
                            MaterialGroup = item.materialGroup,
                            ServiceNumber = item.serviceNo,
                            SourceOfSupply = item.sourceOfSupply,
                            DeliveryDate = DateTime.ParseExact(item.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            Currency = item.currency,
                            UnitPrice = item.grossPrice.Replace(",", ""),
                            Quantity = item.quantity.Replace(",", ""),
                            TotalPrice = item.totalPrice.Replace(",", ""),
                            ADDRNUMBER = item.ADDRNUMBER,
                            PIR = item.PIR,
                            SCTenderCode = item.SCTenderCode, //tambah Tender Code
                            IsDeleted = item.IsDeleted,
                            ItemText = item.itemText,
                            ItemNote = item.itemNote, // Tambahan Desfara
                        };
                        if (!string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            totalAmount += decimal.Parse(prItem.TotalPrice);
                        }
                        this.PRItems.Add(prItem);
                        this.SaveChanges();

                        #region Create PR Item Distribution for New Items
                        foreach (var it in item.ItemDist)
                        {
                            var prItemDist = new PRItemDistDB
                            {
                                PRItemId = prItem.Id,
                                ItemNo = it.ItemNo,
                                ItemLine = it.ItemLine,
                                ItemSerialNo = it.ItemSerialNo,
                                GLAccountDist = it.GLAccountDist,
                                CostCenterDist = it.CostCenterDist,
                                ProfitCenter = it.ProfitCenter,
                                BusinessArea = it.BusinessArea,
                                COArea = it.COArea,
                                OrderDist = it.OrderDist,
                                WBSDist = it.WBSDist,
                                QtyDist = it.QtyDist,
                                FlagType = it.FlagType,
                            };
                            this.PRItemsDist.Add(prItemDist);
                            this.SaveChanges();
                        }
                        #endregion
                    }
                    #endregion

                    #region Currency Conversion and Total Amount Calculation for New PR
                    decimal conversionRate = 0;
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    string conversionQuery;

                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";

                    var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                    if (conversionRateResult != 0)
                    {
                        conversionRate = (decimal)conversionRateResult;
                        if (conversionRate < 100)
                        {
                            conversionRate *= 1000;
                        }
                        _kurs_usd = conversionRateResult.ToString() ?? "0";
                    }
                    getFinalTotalAmountUSD = Entity.items
                        .Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                        .Sum(item =>
                        {
                            decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                            if (item.currency == "IDR" && conversionRate != 0)
                            {
                                itemTotalPrice /= conversionRate; // Convert IDR to USD
                                itemTotalPrice = Math.Ceiling(itemTotalPrice);
                            }
                            return itemTotalPrice;
                        });

                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                        totalAmount,
                        prHeader.Id
                    );
                    #endregion
                    #endregion
                }
                else
                {
                    #region Update Existing PR Process
                    #region Update PR Header
                    decimal existingTotalAmount = decimal.Parse(existingPrHeader.TotalAmount ?? "0"); // Get existing total amount from database - Yafi

                    existingPrHeader.PrNumber = !string.IsNullOrEmpty(Entity.prNumber) ? Entity.prNumber : existingPrHeader.PrNumber;
                    existingPrHeader.HeaderNote = !string.IsNullOrEmpty(Entity.headerNote) ? Entity.headerNote : existingPrHeader.HeaderNote;
                    existingPrHeader.PrType = !string.IsNullOrEmpty(Entity.prType) ? Entity.prType : existingPrHeader.PrType;
                    existingPrHeader.CustomerDataActivity = !string.IsNullOrEmpty(Entity.CustomerDataActivity) ? Entity.CustomerDataActivity : existingPrHeader.CustomerDataActivity;
                    existingPrHeader.PlantID = !string.IsNullOrEmpty(Entity.PlantID) ? Entity.PlantID : existingPrHeader.PlantID;
                    existingPrHeader.IFRS16ContractNumber = !string.IsNullOrEmpty(Entity.IFRS16ContractNumber) ? Entity.IFRS16ContractNumber : existingPrHeader.IFRS16ContractNumber;
                    existingPrHeader.PRDescription = !string.IsNullOrEmpty(Entity.PRDescription) ? Entity.PRDescription : existingPrHeader.PRDescription;
                    existingPrHeader.PRPurpose = !string.IsNullOrEmpty(Entity.PRPurpose) ? Entity.PRPurpose : existingPrHeader.PRPurpose;
                    existingPrHeader.DeliveryAddress = !string.IsNullOrEmpty(Entity.DeliveryAddress) ? Entity.DeliveryAddress : existingPrHeader.DeliveryAddress;
                    existingPrHeader.TotalLine = !string.IsNullOrEmpty(Entity.TotalLine) ? Entity.TotalLine : existingPrHeader.TotalLine;
                    existingPrHeader.RequestDate = !string.IsNullOrEmpty(Entity.RequestDate) ? Convert.ToDateTime(Entity.RequestDate) : existingPrHeader.RequestDate;
                    existingPrHeader.SNEmployee = !string.IsNullOrEmpty(Entity.SNEmployee) ? Entity.SNEmployee : existingPrHeader.SNEmployee;
                    existingPrHeader.RequestName = !string.IsNullOrEmpty(Entity.RequestName) ? Entity.RequestName : existingPrHeader.RequestName;
                    existingPrHeader.Email = !string.IsNullOrEmpty(Entity.Email) ? Entity.Email : existingPrHeader.Email;
                    existingPrHeader.DepartementBranch = !string.IsNullOrEmpty(Entity.DepartementBranch) ? Entity.DepartementBranch : existingPrHeader.DepartementBranch;
                    existingPrHeader.BusinessArea = !string.IsNullOrEmpty(Entity.BusinessArea) ? Entity.BusinessArea : existingPrHeader.BusinessArea;
                    existingPrHeader.NoteForInternal = !string.IsNullOrEmpty(Entity.NoteForInternal) ? Entity.NoteForInternal : existingPrHeader.NoteForInternal;
                    existingPrHeader.NoteForVendor = !string.IsNullOrEmpty(Entity.NoteForVendor) ? Entity.NoteForVendor : existingPrHeader.NoteForVendor;
                    existingPrHeader.UploadedFilename = !string.IsNullOrEmpty(Entity.UploadedFilename) ? Entity.UploadedFilename : existingPrHeader.UploadedFilename;
                    existingPrHeader.EUSNEmployee = !string.IsNullOrEmpty(Entity.EUSNEmployee) ? Entity.EUSNEmployee : existingPrHeader.EUSNEmployee;
                    existingPrHeader.EURequestName = !string.IsNullOrEmpty(Entity.EURequestName) ? Entity.EURequestName : existingPrHeader.EURequestName;
                    existingPrHeader.EUEmail = !string.IsNullOrEmpty(Entity.EUEmail) ? Entity.EUEmail : existingPrHeader.EUEmail;
                    existingPrHeader.EUDepartementBranch = !string.IsNullOrEmpty(Entity.EUDepartementBranch) ? Entity.EUDepartementBranch : existingPrHeader.EUDepartementBranch;
                    existingPrHeader.EUBusinessArea = !string.IsNullOrEmpty(Entity.EUBusinessArea) ? Entity.EUBusinessArea : existingPrHeader.EUBusinessArea;
                    existingPrHeader.GLAccount = !string.IsNullOrEmpty(Entity.GLAccount) ? Entity.GLAccount : existingPrHeader.GLAccount;
                    existingPrHeader.ApprovalStatus = "Waiting For Approval";
                    this.SaveChanges();
                    #endregion

                    #region Update PR Items
                    decimal newTotalAmount = 0;
                    foreach (var updatedItem in Entity.items)
                    {
                        var existingPrItem = this.PRItems.FirstOrDefault(item => item.Id == updatedItem.idItems && item.PRHeaderId == existingPrHeader.Id);

                        if (existingPrItem != null)
                        {
                            #region Update Existing PR Item
                            existingPrItem.AccountAssignment = !string.IsNullOrEmpty(updatedItem.accountAssignment) ? updatedItem.accountAssignment : existingPrItem.AccountAssignment;
                            existingPrItem.ItemCategory = !string.IsNullOrEmpty(updatedItem.itemCategory) ? updatedItem.itemCategory : existingPrItem.ItemCategory;
                            existingPrItem.PurchasingGroup = !string.IsNullOrEmpty(updatedItem.purchasingGroup) ? updatedItem.purchasingGroup : existingPrItem.PurchasingGroup;
                            existingPrItem.PurchasingOrganization = !string.IsNullOrEmpty(updatedItem.purchasingOrganization) ? updatedItem.purchasingOrganization : existingPrItem.PurchasingOrganization;
                            existingPrItem.MaterialNumber = !string.IsNullOrEmpty(updatedItem.material) ? updatedItem.material : existingPrItem.MaterialNumber;
                            existingPrItem.UOM = !string.IsNullOrEmpty(updatedItem.unitOfMeasure) ? updatedItem.unitOfMeasure : existingPrItem.UOM;
                            existingPrItem.ShortText = !string.IsNullOrEmpty(updatedItem.shortText) ? updatedItem.shortText : existingPrItem.ShortText;
                            existingPrItem.RTN = !string.IsNullOrEmpty(updatedItem.trackingNumber) ? updatedItem.trackingNumber : existingPrItem.RTN;
                            existingPrItem.ActivityUnit = !string.IsNullOrEmpty(updatedItem.activityUnit) ? updatedItem.activityUnit : existingPrItem.ActivityUnit;
                            existingPrItem.DescriptionItem = !string.IsNullOrEmpty(updatedItem.descriptionItem) ? updatedItem.descriptionItem : existingPrItem.DescriptionItem;
                            existingPrItem.ValuationClass = !string.IsNullOrEmpty(updatedItem.valuationClass) ? updatedItem.valuationClass : existingPrItem.ValuationClass;
                            existingPrItem.MaterialGroup = !string.IsNullOrEmpty(updatedItem.materialGroup) ? updatedItem.materialGroup : existingPrItem.MaterialGroup;
                            existingPrItem.ServiceNumber = !string.IsNullOrEmpty(updatedItem.serviceNo) ? updatedItem.serviceNo : existingPrItem.ServiceNumber;
                            existingPrItem.SourceOfSupply = !string.IsNullOrEmpty(updatedItem.sourceOfSupply) ? updatedItem.sourceOfSupply : existingPrItem.SourceOfSupply;
                            existingPrItem.DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                            existingPrItem.Currency = !string.IsNullOrEmpty(updatedItem.currency) ? updatedItem.currency : existingPrItem.Currency;
                            existingPrItem.UnitPrice = !string.IsNullOrEmpty(updatedItem.grossPrice) ? updatedItem.grossPrice.Replace(",", "") : existingPrItem.UnitPrice;
                            existingPrItem.Quantity = !string.IsNullOrEmpty(updatedItem.quantity) ? updatedItem.quantity.Replace(",", "") : existingPrItem.Quantity;
                            existingPrItem.TotalPrice = !string.IsNullOrEmpty(updatedItem.totalPrice) ? updatedItem.totalPrice.Replace(",", "") : existingPrItem.TotalPrice;
                            existingPrItem.ADDRNUMBER = !string.IsNullOrEmpty(updatedItem.ADDRNUMBER) ? updatedItem.ADDRNUMBER : existingPrItem.ADDRNUMBER;
                            existingPrItem.PIR = !string.IsNullOrEmpty(updatedItem.PIR) ? updatedItem.PIR : existingPrItem.PIR;
                            existingPrItem.SCTenderCode = !string.IsNullOrEmpty(updatedItem.SCTenderCode) ? updatedItem.SCTenderCode : existingPrItem.SCTenderCode; //Tambah Tender Code
                            existingPrItem.IsDeleted = !string.IsNullOrEmpty(updatedItem.IsDeleted) ? updatedItem.IsDeleted : existingPrItem.IsDeleted;
                            existingPrItem.ItemText = !string.IsNullOrEmpty(updatedItem.itemText) ? updatedItem.itemText : existingPrItem.ItemText;
                            existingPrItem.ItemNote = !string.IsNullOrEmpty(updatedItem.itemNote) ? updatedItem.itemNote : existingPrItem.ItemNote;  // Tambahan Desfara
                            if (!string.Equals(existingPrItem.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                newTotalAmount += decimal.Parse(existingPrItem.TotalPrice);
                            }

                            #region Update PR Item Distribution for Existing Item
                            foreach (var it in updatedItem.ItemDist)
                            {
                                var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == existingPrItem.Id);
                                if (existingPrItemDist != null)
                                {
                                    existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                    existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                    existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                    existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                    existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                    existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                    existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                    existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                    existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                    existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                    existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                    existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                                }
                                else
                                {
                                    var prItemDist = new PRItemDistDB
                                    {
                                        PRItemId = existingPrItem.Id,
                                        ItemNo = it.ItemNo,
                                        ItemLine = it.ItemLine,
                                        ItemSerialNo = it.ItemSerialNo,
                                        GLAccountDist = it.GLAccountDist,
                                        CostCenterDist = it.CostCenterDist,
                                        ProfitCenter = it.ProfitCenter,
                                        BusinessArea = it.BusinessArea,
                                        COArea = it.COArea,
                                        OrderDist = it.OrderDist,
                                        WBSDist = it.WBSDist,
                                        QtyDist = it.QtyDist,
                                        FlagType = it.FlagType,
                                    };
                                    this.PRItemsDist.Add(prItemDist);
                                    this.SaveChanges();
                                    it.Id = prItemDist.Id;
                                    it.PRItemId = prItemDist.PRItemId;
                                }
                            }
                            var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                            var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == existingPrItem.Id).ToList();
                            var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                            foreach (var itemToDelete in itemDistToDelete)
                            {
                                this.Entry(itemToDelete).State = EntityState.Deleted;
                            }
                            #endregion
                            #endregion
                        }
                        else
                        {
                            #region Create New PR Item for Existing PR
                            var newItem = new PRItemDB
                            {
                                PRHeaderId = existingPrHeader.Id,
                                AccountAssignment = updatedItem.accountAssignment,
                                ItemCategory = updatedItem.itemCategory,
                                PurchasingGroup = updatedItem.purchasingGroup,
                                PurchasingOrganization = updatedItem.purchasingOrganization,
                                MaterialNumber = updatedItem.material,
                                UOM = updatedItem.unitOfMeasure,
                                ShortText = updatedItem.shortText,
                                RTN = updatedItem.trackingNumber,
                                ActivityUnit = updatedItem.activityUnit,
                                DescriptionItem = updatedItem.descriptionItem,
                                ValuationClass = updatedItem.valuationClass,
                                MaterialGroup = updatedItem.materialGroup,
                                ServiceNumber = updatedItem.serviceNo,
                                DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                                SourceOfSupply = updatedItem.sourceOfSupply,
                                Currency = updatedItem.currency,
                                UnitPrice = updatedItem.grossPrice.Replace(",", ""),
                                Quantity = updatedItem.quantity.Replace(",", ""),
                                TotalPrice = updatedItem.totalPrice.Replace(",", ""),
                                ADDRNUMBER = updatedItem.ADDRNUMBER,
                                PIR = updatedItem.PIR,
                                SCTenderCode = updatedItem.SCTenderCode, //Tambah Tender Code
                                IsDeleted = updatedItem.IsDeleted,
                                ItemText = updatedItem.itemText,
                                ItemNote = updatedItem.itemNote, // Tambahan Desfara
                            };
                            newTotalAmount += decimal.Parse(newItem.TotalPrice);

                            this.PRItems.Add(newItem);
                            this.SaveChanges();
                            updatedItem.idItems = newItem.Id;

                            #region Create PR Item Distribution for New Item
                            foreach (var it in updatedItem.ItemDist)
                            {
                                var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == newItem.Id);
                                if (existingPrItemDist != null)
                                {
                                    existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                    existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                    existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                    existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                    existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                    existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                    existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                    existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                    existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                    existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                    existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                    existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                                }
                                else
                                {
                                    var prItemDist = new PRItemDistDB
                                    {
                                        PRItemId = newItem.Id,
                                        ItemNo = it.ItemNo,
                                        ItemLine = it.ItemLine,
                                        ItemSerialNo = it.ItemSerialNo,
                                        GLAccountDist = it.GLAccountDist,
                                        CostCenterDist = it.CostCenterDist,
                                        ProfitCenter = it.ProfitCenter,
                                        BusinessArea = it.BusinessArea,
                                        COArea = it.COArea,
                                        OrderDist = it.OrderDist,
                                        WBSDist = it.WBSDist,
                                        QtyDist = it.QtyDist,
                                        FlagType = it.FlagType,
                                    };
                                    this.PRItemsDist.Add(prItemDist);
                                    this.SaveChanges();
                                    it.Id = prItemDist.Id;
                                    it.PRItemId = prItemDist.PRItemId;
                                }
                            }
                            var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                            var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == newItem.Id).ToList();
                            var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                            foreach (var itemToDelete in itemDistToDelete)
                            {
                                this.Entry(itemToDelete).State = EntityState.Deleted;
                            }
                            #endregion

                            this.SaveChanges();
                            #endregion
                        }
                    }
                    #endregion

                    #region Delete Removed Items
                    var allItemsInMemory = Entity.items.ToList();
                    var allItems = this.PRItems.Where(item => item.PRHeaderId == existingPrHeader.Id).ToList();
                    var itemsToDelete = allItems.Where(dbItem => !allItemsInMemory.Any(memItem => memItem.idItems == dbItem.Id)).ToList();

                    foreach (var itemToDelete in itemsToDelete)
                    {
                        this.Entry(itemToDelete).State = EntityState.Deleted;
                    }

                    this.SaveChanges();
                    #endregion

                    #region Currency Conversion and Total Amount Calculation for Updated PR
                    decimal conversionRate = 0;
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    string conversionQuery;

                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";

                    var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                    if (conversionRateResult != 0)
                    {
                        conversionRate = (decimal)conversionRateResult;
                        if (conversionRate < 100)
                        {
                            conversionRate *= 1000;
                        }
                        _kurs_usd = conversionRateResult.ToString() ?? "0";
                    }
                    getFinalTotalAmountUSD = Entity.items
                       .Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                       .Sum(item =>
                       {
                           decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                           if (item.currency == "IDR" && conversionRate != 0)
                           {
                               itemTotalPrice /= conversionRate; // Convert IDR to USD
                               itemTotalPrice = Math.Ceiling(itemTotalPrice);
                           }
                           return itemTotalPrice;
                       });

                    decimal totalAmount = Entity.items.Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase)).Sum(item => decimal.Parse(item.totalPrice.Replace(",", "")));
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                        totalAmount,
                        existingPrHeader.Id
                    );
                    #endregion

                    if(existingTotalAmount != newTotalAmount)
                    {
                        existingPrHeader.isReviseAmount = 1;
                        existingPrHeader.isModify = 0;
                    }
                    else
                    {
                        existingPrHeader.isReviseAmount = 0;
                        existingPrHeader.isModify = 0;
                    }
                    this.SaveChanges();
                    #endregion
                }

                #region EPR Approval Flow Logic (Past)
                //string sqlQuery = @"
                //        WITH SelectedLayer AS (
                //            SELECT TOP
                //                1 Layer 
                //            FROM
                //                PRLevelValue 
                //            WHERE
                //                Location = ( SELECT TOP 1 Location FROM [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval] WHERE PurchasingGroup = @purchasingGroup ) 
                //                AND MaxLimit >= @maxLimit 
                //            ORDER BY
                //                MaxLimit ASC 
                //            ) SELECT
                //            * 
                //        FROM
                //            (
                //            SELECT
                //                [EmployeeMaster].Employee_Name,
                //                [EmployeeMaster].Employee_Vendor,
                //                [EmployeeMaster].Email,
                //                [EmployeeMaster].[Level],
                //                '1' AS Layer,
                //                @purchasingGroup AS PurchasingGroup 
                //            FROM
                //                [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                //            WHERE
                //                [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) UNION ALL
                //            SELECT
                //                [EmployeeMaster].Employee_Name,
                //                [EmployeeMaster].Employee_Vendor,
                //                [EmployeeMaster].Email,
                //                [EmployeeMaster].[Level],
                //                [PRHierarkiApprovalDetail].Layer,
                //                [PRHierarkiApproval].PurchasingGroup 
                //            FROM
                //                [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval]
                //                JOIN [Proc_PR_MM_SM].[dbo].[PRHierarkiApprovalDetail] ON [PRHierarkiApprovalDetail].HierarkiID = [PRHierarkiApproval].ID
                //                JOIN [Proc_PR_MM_SM].[dbo].[PRLevelValue] ON [PRLevelValue].Layer= [PRHierarkiApprovalDetail].Layer 
                //                AND [PRLevelValue].Location= [PRHierarkiApproval].Location
                //                JOIN [Proc_PR_MM_SM].[dbo].[EmployeeMaster] ON [PRHierarkiApprovalDetail].Position_object_id = [EmployeeMaster].Position_object_id 
                //            WHERE
                //                [PRHierarkiApproval].PurchasingGroup = @purchasingGroup 
                //                AND [PRHierarkiApprovalDetail].Layer <= ( SELECT Layer FROM SelectedLayer ) 
                //                AND Email LIKE '%_@__%.__%'
                //            AND
                //            CASE
                //                    WHEN [EmployeeMaster].[Level] = '10' THEN
                //                    '9Z'
                //                    WHEN [EmployeeMaster].[Level] = '7A' THEN
                //                    '7C' ELSE [EmployeeMaster].[Level]
                //                END >= (
                //            SELECT
                //            CASE
                //                WHEN
                //                    [EmployeeMaster].[Level] = '10' THEN
                //                        '9Z' ELSE [EmployeeMaster].[Level] 
                //                    END 
                //                    FROM
                //                        [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                //                    WHERE
                //                        [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) 
                //                    ) 
                //                ) AS my_table 
                //            ORDER BY	
                //            Layer ASC,
                //            CASE			
                //                WHEN [Level] = '10' THEN
                //                '9Z'
                //                WHEN [Level] = '7A' THEN
                //                '7C' ELSE [Level] 
                //            END ASC;
                //    ";

                //decimal conversionRate = 0;
                //string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                //string conversionQuery;

                //if (environment == "Production") {
                //    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                //} else {
                //    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                //}

                //var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                //if (conversionRateResult != 0)
                //{
                //    conversionRate = (decimal)conversionRateResult;
                //    if (conversionRate < 100) 
                //    {
                //        conversionRate *= 1000;
                //    }
                //}

                //decimal maxLimit = Entity.items.Sum(item =>
                //{
                //    decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                //    if (item.currency == "IDR" && conversionRate != 0)
                //    {
                //        itemTotalPrice /= conversionRate; // Convert IDR to USD
                //        itemTotalPrice = Math.Ceiling(itemTotalPrice); // Round up to the nearest whole number (dollar)
                //    }
                //    return itemTotalPrice;
                //});

                //var purchasingGroupParameter = new SqlParameter("purchasingGroup", Entity.items.FirstOrDefault()?.purchasingGroup ?? string.Empty); 
                //var maxLimitParameter = new SqlParameter("maxLimit", maxLimit);
                //var employeeIdRequestorParameter = new SqlParameter("employeeEmailRequestor", Entity.EUEmail ?? Entity.Email);

                //var results = this.Database.SqlQuery<ApprovalHierarchyDTO>(sqlQuery, purchasingGroupParameter, maxLimitParameter, employeeIdRequestorParameter).ToList();

                //int stepCounter = 1;
                //string emailForStepOne = null;
                //foreach (var result in results)
                //{
                //    if (stepCounter == 1)
                //    {
                //        emailForStepOne = result.Email;
                //    }

                //    var logEntry = new PRApprovalLog
                //    {
                //        PRNumber = (existingPrHeader == null ? prHeader.PrNumber : existingPrHeader.PrNumber),
                //        Email = result.Email,
                //        Employee_Vendor = result.Employee_Vendor,
                //        Employee_Name = result.Employee_Name,
                //        StatusApproval = stepCounter == 1 ? "Waiting For Approval" : null,
                //        StepApproval = stepCounter
                //    };

                //    this.PRApprovalLogs.Add(logEntry);

                //    stepCounter++;
                //}
                //this.SaveChanges();
                #endregion

                #region EPR Email Send Logic to First Approver (Past)
                //var quantitySum = this.Database.SqlQuery<int>(
                //            "SELECT SUM(CAST(PRItem.Quantity AS INT)) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                //            Entity.prNumber
                //        ).FirstOrDefault();

                //var totalAmountSum = this.Database.SqlQuery<decimal>(
                //    "SELECT SUM(CAST(PRItem.TotalPrice AS DECIMAL(18,2))) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PRHeader.PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                //    Entity.prNumber
                //).FirstOrDefault();

                //var Email = EmailServicesPR.EmailSenderPR(emailForStepOne, "approval", $"e-PR# {Entity.prNumber} Need Your Approval", 
                //                null, Entity.prNumber, Entity.RequestName, Entity.PRPurpose,
                //                Entity.items[0].descriptionItem, quantitySum.ToString(), totalAmountSum.ToString(), null,
                //                null, null, null, null);
                #endregion

                #region Centralized Approval
                // Centralized/CreateTask               
                using (var httpClient = new HttpClient())
                using (var form = new MultipartFormDataContent())
                {
                    #region Prepare Payload Data
                    var payload = this.Database.SqlQuery<PRCentralizedRequest>($"select * from PRHeader where PrNumber = {Entity.prNumber}").FirstOrDefault();

                    var requestor = this.PREmployeeMaster.FirstOrDefault(e => e.Email == payload.Email);
                    var requestor_enduser = FindEndUser(payload.EUSNEmployee);
                    var updatedPrItems = this.Database.SqlQuery<PRCentralizedPRItem>($@"
                    select 
	                    ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(CostCenterDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY CostCenterDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as CostCenter,
                        ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(GLAccountDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY GLAccountDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as GLAccount,
	                    CAST(IIF(ServiceNumber is null, 1, 0) as bit) as IsMaterial,
	                    CAST(IIF(MaterialNumber is null, 1, 0) as bit) as IsService,
                        *
                    from PRItem 
                    where PRHeaderId = {payload.Id}").ToList();

                    updatedPrItems.ForEach(item =>
                    {
                        item.ItemDist = this.Database.SqlQuery<PRCentralizedItemDist>($"select * from PRItemDist where PRItemId = {item.Id}").ToList();
                    });

                    var endUserXupj = string.IsNullOrEmpty(payload.EUSNEmployee) ? null : requestor_enduser?.Employee_Xupj;

                    payload.Items = updatedPrItems;
                    payload.__PARAM__ = new PRCentralizedRequestParam
                    {
                        PurchasingGroup = updatedPrItems.FirstOrDefault().PurchasingGroup,
                        TotalAmount = getFinalTotalAmountUSD.ToString() ?? "0"
                        ,
                        ConversionRate = _kurs_usd
                        ,
                        EndUser = endUserXupj ?? requestor.Employee_Xupj,

                        IsModify = payload.IsModify,

                        IsReviseAmount = payload.IsReviseAmount
                    };

                    CentralizedValidateRequest(payload);

                    var appId = System.Configuration.ConfigurationManager.AppSettings["Centralized_EPR_AppId"].ToString(); ;
                    var docNumber = payload.PrNumber;
                    var requestorXupj = requestor.Employee_Xupj;
                    var fieldData = JsonConvert.SerializeObject(payload);
                    var action = actionForAPICentralized;
                    var comment = actionForAPICentralized;
                    var deviceSource = "Web";
                    #endregion

                    #region Prepare HTTP Request
                    form.Add(new StringContent(appId), "AppId");
                    form.Add(new StringContent(docNumber), "DocumentNumber");
                    form.Add(new StringContent(requestorXupj), "Requestor");
                    form.Add(new StringContent(fieldData, Encoding.UTF8, "application/json"), "FieldData");
                    form.Add(new StringContent(action), "Action");
                    form.Add(new StringContent(comment), "Comment");
                    form.Add(new StringContent(deviceSource), "DeviceSource");
                    #endregion
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
                    #region Send Request to Centralized API
                    try
                    {
                        var centralizedEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_Endpoint"].ToString();

                        var response = await httpClient.PostAsync($"{centralizedEndpoint}/api/MyRequest", form);
                        var responseBody = await response.Content.ReadAsStringAsync();
                    }
                    catch (Exception e)
                    {
                        throw new Exception("Failed to create request", e);
                    }
                    #endregion
                }
                #endregion


                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Success Create Request: " + Entity.prNumber + " !" + "centralizedEndpoint",
                    DataAPI = null,
                    Payload = null,
                };

            }
            catch (Exception ex)
            {

                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"

                };

            }
        }
  
        public async Task<GeneralResponsesHelperAPI> SaveAsDraftPR(RequestPR Entity)
        {
            try
            {
                #region Check Existing PR Header
                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == Entity.prNumber);
                string _kurs_usd = "0";
                decimal getFinalTotalAmountUSD = 0;
                #endregion

                if (existingPrHeader == null)
                {
                    #region Create New PR Header
                    var prHeader = new PRHeaderDB
                    {
                        PrNumber = Entity.prNumber,
                        HeaderNote = Entity.headerNote,
                        PrType = Entity.prType,
                        PrNumberSAP = null,
                        CustomerDataActivity = Entity.CustomerDataActivity,
                        PlantID = Entity.PlantID,
                        IFRS16ContractNumber = Entity.IFRS16ContractNumber,
                        PRDescription = Entity.PRDescription,
                        PRPurpose = Entity.PRPurpose,
                        DeliveryAddress = Entity.DeliveryAddress,
                        TotalLine = Entity.TotalLine,
                        RequestDate = Convert.ToDateTime(Entity.RequestDate),
                        SNEmployee = Entity.SNEmployee,
                        RequestName = Entity.RequestName,
                        Email = Entity.Email,
                        DepartementBranch = Entity.DepartementBranch,
                        BusinessArea = Entity.BusinessArea,
                        NoteForInternal = Entity.NoteForInternal,
                        NoteForVendor = Entity.NoteForVendor,
                        UploadedFilename = Entity.UploadedFilename,
                        EUSNEmployee = Entity.EUSNEmployee ?? Entity.SNEmployee,
                        EURequestName = Entity.EURequestName ?? Entity.RequestName,
                        EUEmail = Entity.EUEmail ?? Entity.Email,
                        EUDepartementBranch = Entity.EUDepartementBranch ?? Entity.DepartementBranch,
                        EUBusinessArea = Entity.EUBusinessArea ?? Entity.BusinessArea,
                        GLAccount = Entity.GLAccount,
                        ApprovalStatus = "Save as Draft"
                    };
                    this.PRHeaders.Add(prHeader);
                    this.SaveChanges();
                    #endregion

                    #region Create PR Items for New Header
                    decimal totalAmount = 0;

                    foreach (var item in Entity.items)
                    {
                        var prItem = new PRItemDB
                        {
                            PRHeaderId = prHeader.Id,
                            AccountAssignment = item.accountAssignment,
                            ItemCategory = item.itemCategory,
                            PurchasingGroup = item.purchasingGroup,
                            PurchasingOrganization = item.purchasingOrganization,
                            MaterialNumber = item.material,
                            UOM = item.unitOfMeasure,
                            ShortText = item.shortText,
                            RTN = item.trackingNumber,
                            ActivityUnit = item.activityUnit,
                            DescriptionItem = item.descriptionItem,
                            ValuationClass = item.valuationClass,
                            MaterialGroup = item.materialGroup,
                            ServiceNumber = item.serviceNo,
                            SourceOfSupply = item.sourceOfSupply,
                            DeliveryDate = DateTime.ParseExact(item.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            Currency = item.currency,
                            UnitPrice = item.grossPrice.Replace(",", ""),
                            Quantity = item.quantity.Replace(",", ""),
                            TotalPrice = item.totalPrice.Replace(",", ""),
                            ADDRNUMBER = item.ADDRNUMBER,
                            PIR = item.PIR,
                            SCTenderCode = item.SCTenderCode, //Tambah Tender Code
                            IsDeleted = item.IsDeleted,
                            ItemText = item.itemText,
                            ItemNote = item.itemNote, // Tambahan Desfara
                        };
                        if (!string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            totalAmount += decimal.Parse(prItem.TotalPrice);
                        }
                        this.PRItems.Add(prItem);
                        this.SaveChanges();

                        #region Create PR Item Distribution
                        foreach (var it in item.ItemDist)
                        {
                            var prItemDist = new PRItemDistDB
                            {
                                PRItemId = prItem.Id,
                                ItemNo = it.ItemNo,
                                ItemLine = it.ItemLine,
                                ItemSerialNo = it.ItemSerialNo,
                                GLAccountDist = it.GLAccountDist,
                                CostCenterDist = it.CostCenterDist,
                                ProfitCenter = it.ProfitCenter,
                                BusinessArea = it.BusinessArea,
                                COArea = it.COArea,
                                OrderDist = it.OrderDist,
                                WBSDist = it.WBSDist,
                                QtyDist = it.QtyDist,
                                FlagType = it.FlagType,
                            };
                            this.PRItemsDist.Add(prItemDist);
                            this.SaveChanges();
                        }
                        #endregion
                    }
                    #endregion

                    #region Currency Conversion and Total Amount Calculation  
                    decimal conversionRate = 0;
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    string conversionQuery;

                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";

                    var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                    if (conversionRateResult != 0)
                    {
                        conversionRate = (decimal)conversionRateResult;
                        if (conversionRate < 100)
                        {
                            conversionRate *= 1000;
                        }
                        _kurs_usd = conversionRateResult.ToString() ?? "0";
                    }
                    getFinalTotalAmountUSD = Entity.items
                        .Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                        .Sum(item =>
                        {
                            decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                            if (item.currency == "IDR" && conversionRate != 0)
                            {
                                itemTotalPrice /= conversionRate; // Convert IDR to USD
                                itemTotalPrice = Math.Ceiling(itemTotalPrice);
                            }
                            return itemTotalPrice;
                        });

                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                        totalAmount,
                        prHeader.Id
                    );
                    #endregion
                }
                else
                {
                    #region Update Existing PR Header
                    existingPrHeader.PrNumber = !string.IsNullOrEmpty(Entity.prNumber) ? Entity.prNumber : existingPrHeader.PrNumber;
                    existingPrHeader.HeaderNote = !string.IsNullOrEmpty(Entity.headerNote) ? Entity.headerNote : existingPrHeader.HeaderNote;
                    existingPrHeader.PrType = !string.IsNullOrEmpty(Entity.prType) ? Entity.prType : existingPrHeader.PrType;
                    existingPrHeader.CustomerDataActivity = !string.IsNullOrEmpty(Entity.CustomerDataActivity) ? Entity.CustomerDataActivity : existingPrHeader.CustomerDataActivity;
                    existingPrHeader.PlantID = !string.IsNullOrEmpty(Entity.PlantID) ? Entity.PlantID : existingPrHeader.PlantID;
                    existingPrHeader.IFRS16ContractNumber = !string.IsNullOrEmpty(Entity.IFRS16ContractNumber) ? Entity.IFRS16ContractNumber : existingPrHeader.IFRS16ContractNumber;
                    existingPrHeader.PRDescription = !string.IsNullOrEmpty(Entity.PRDescription) ? Entity.PRDescription : existingPrHeader.PRDescription;
                    existingPrHeader.PRPurpose = !string.IsNullOrEmpty(Entity.PRPurpose) ? Entity.PRPurpose : existingPrHeader.PRPurpose;
                    existingPrHeader.DeliveryAddress = !string.IsNullOrEmpty(Entity.DeliveryAddress) ? Entity.DeliveryAddress : existingPrHeader.DeliveryAddress;
                    existingPrHeader.TotalLine = !string.IsNullOrEmpty(Entity.TotalLine) ? Entity.TotalLine : existingPrHeader.TotalLine;
                    existingPrHeader.RequestDate = !string.IsNullOrEmpty(Entity.RequestDate) ? Convert.ToDateTime(Entity.RequestDate) : existingPrHeader.RequestDate;
                    existingPrHeader.SNEmployee = !string.IsNullOrEmpty(Entity.SNEmployee) ? Entity.SNEmployee : existingPrHeader.SNEmployee;
                    existingPrHeader.RequestName = !string.IsNullOrEmpty(Entity.RequestName) ? Entity.RequestName : existingPrHeader.RequestName;
                    existingPrHeader.Email = !string.IsNullOrEmpty(Entity.Email) ? Entity.Email : existingPrHeader.Email;
                    existingPrHeader.DepartementBranch = !string.IsNullOrEmpty(Entity.DepartementBranch) ? Entity.DepartementBranch : existingPrHeader.DepartementBranch;
                    existingPrHeader.BusinessArea = !string.IsNullOrEmpty(Entity.BusinessArea) ? Entity.BusinessArea : existingPrHeader.BusinessArea;
                    existingPrHeader.NoteForInternal = !string.IsNullOrEmpty(Entity.NoteForInternal) ? Entity.NoteForInternal : existingPrHeader.NoteForInternal;
                    existingPrHeader.NoteForVendor = !string.IsNullOrEmpty(Entity.NoteForVendor) ? Entity.NoteForVendor : existingPrHeader.NoteForVendor;
                    existingPrHeader.UploadedFilename = !string.IsNullOrEmpty(Entity.UploadedFilename) ? Entity.UploadedFilename : existingPrHeader.UploadedFilename;
                    existingPrHeader.EUSNEmployee = !string.IsNullOrEmpty(Entity.EUSNEmployee) ? Entity.EUSNEmployee : existingPrHeader.EUSNEmployee;
                    existingPrHeader.EURequestName = !string.IsNullOrEmpty(Entity.EURequestName) ? Entity.EURequestName : existingPrHeader.EURequestName;
                    existingPrHeader.EUEmail = !string.IsNullOrEmpty(Entity.EUEmail) ? Entity.EUEmail : existingPrHeader.EUEmail;
                    existingPrHeader.EUDepartementBranch = !string.IsNullOrEmpty(Entity.EUDepartementBranch) ? Entity.EUDepartementBranch : existingPrHeader.EUDepartementBranch;
                    existingPrHeader.EUBusinessArea = !string.IsNullOrEmpty(Entity.EUBusinessArea) ? Entity.EUBusinessArea : existingPrHeader.EUBusinessArea;
                    existingPrHeader.GLAccount = !string.IsNullOrEmpty(Entity.GLAccount) ? Entity.GLAccount : existingPrHeader.GLAccount;
                    existingPrHeader.ApprovalStatus = !string.IsNullOrEmpty(Entity.ApprovalStatus) ? Entity.ApprovalStatus : existingPrHeader.ApprovalStatus;

                    this.SaveChanges();
                    #endregion

                    #region Update PR Items for Existing Header
                    foreach (var updatedItem in Entity.items)
                    {
                        var existingPrItem = this.PRItems.FirstOrDefault(item => item.Id == updatedItem.idItems && item.PRHeaderId == existingPrHeader.Id);

                        if (existingPrItem != null)
                        {
                            #region Update Existing PR Item
                            existingPrItem.AccountAssignment = !string.IsNullOrEmpty(updatedItem.accountAssignment) ? updatedItem.accountAssignment : existingPrItem.AccountAssignment;
                            existingPrItem.ItemCategory = !string.IsNullOrEmpty(updatedItem.itemCategory) ? updatedItem.itemCategory : existingPrItem.ItemCategory;
                            existingPrItem.PurchasingGroup = !string.IsNullOrEmpty(updatedItem.purchasingGroup) ? updatedItem.purchasingGroup : existingPrItem.PurchasingGroup;
                            existingPrItem.PurchasingOrganization = !string.IsNullOrEmpty(updatedItem.purchasingOrganization) ? updatedItem.purchasingOrganization : existingPrItem.PurchasingOrganization;
                            existingPrItem.MaterialNumber = !string.IsNullOrEmpty(updatedItem.material) ? updatedItem.material : existingPrItem.MaterialNumber;
                            existingPrItem.UOM = !string.IsNullOrEmpty(updatedItem.unitOfMeasure) ? updatedItem.unitOfMeasure : existingPrItem.UOM;
                            existingPrItem.ShortText = !string.IsNullOrEmpty(updatedItem.shortText) ? updatedItem.shortText : existingPrItem.ShortText;
                            existingPrItem.RTN = !string.IsNullOrEmpty(updatedItem.trackingNumber) ? updatedItem.trackingNumber : existingPrItem.RTN;
                            existingPrItem.ActivityUnit = !string.IsNullOrEmpty(updatedItem.activityUnit) ? updatedItem.activityUnit : existingPrItem.ActivityUnit;
                            existingPrItem.DescriptionItem = !string.IsNullOrEmpty(updatedItem.descriptionItem) ? updatedItem.descriptionItem : existingPrItem.DescriptionItem;
                            existingPrItem.ValuationClass = !string.IsNullOrEmpty(updatedItem.valuationClass) ? updatedItem.valuationClass : existingPrItem.ValuationClass;
                            existingPrItem.MaterialGroup = !string.IsNullOrEmpty(updatedItem.materialGroup) ? updatedItem.materialGroup : existingPrItem.MaterialGroup;
                            existingPrItem.ServiceNumber = !string.IsNullOrEmpty(updatedItem.serviceNo) ? updatedItem.serviceNo : existingPrItem.ServiceNumber;
                            existingPrItem.SourceOfSupply = !string.IsNullOrEmpty(updatedItem.sourceOfSupply) ? updatedItem.sourceOfSupply : existingPrItem.SourceOfSupply;
                            existingPrItem.DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                            existingPrItem.Currency = !string.IsNullOrEmpty(updatedItem.currency) ? updatedItem.currency : existingPrItem.Currency;
                            existingPrItem.UnitPrice = !string.IsNullOrEmpty(updatedItem.grossPrice) ? updatedItem.grossPrice.Replace(",", "") : existingPrItem.UnitPrice;
                            existingPrItem.Quantity = !string.IsNullOrEmpty(updatedItem.quantity) ? updatedItem.quantity.Replace(",", "") : existingPrItem.Quantity;
                            existingPrItem.TotalPrice = !string.IsNullOrEmpty(updatedItem.totalPrice) ? updatedItem.totalPrice.Replace(",", "") : existingPrItem.TotalPrice;
                            existingPrItem.ADDRNUMBER = !string.IsNullOrEmpty(updatedItem.ADDRNUMBER) ? updatedItem.ADDRNUMBER : existingPrItem.ADDRNUMBER;
                            existingPrItem.PIR = !string.IsNullOrEmpty(updatedItem.PIR) ? updatedItem.PIR : existingPrItem.PIR;
                            existingPrItem.SCTenderCode = !string.IsNullOrEmpty(updatedItem.SCTenderCode) ? updatedItem.SCTenderCode : existingPrItem.SCTenderCode; //Tambah Tender Code
                            existingPrItem.IsDeleted = !string.IsNullOrEmpty(updatedItem.IsDeleted) ? updatedItem.IsDeleted : existingPrItem.IsDeleted;
                            existingPrItem.ItemText = !string.IsNullOrEmpty(updatedItem.itemText) ? updatedItem.itemText : existingPrItem.ItemText;
                            existingPrItem.ItemNote = !string.IsNullOrEmpty(updatedItem.itemNote) ? updatedItem.itemNote : existingPrItem.ItemNote;  // Tambahan Desfara
                            #endregion

                            #region Update/Create PR Item Distribution for Existing Item
                            foreach (var it in updatedItem.ItemDist)
                            {
                                var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == existingPrItem.Id);
                                if (existingPrItemDist != null)
                                {
                                    existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                    existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                    existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                    existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                    existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                    existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                    existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                    existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                    existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                    existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                    existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                    existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                                }
                                else
                                {
                                    var prItemDist = new PRItemDistDB
                                    {
                                        PRItemId = existingPrItem.Id,
                                        ItemNo = it.ItemNo,
                                        ItemLine = it.ItemLine,
                                        ItemSerialNo = it.ItemSerialNo,
                                        GLAccountDist = it.GLAccountDist,
                                        CostCenterDist = it.CostCenterDist,
                                        ProfitCenter = it.ProfitCenter,
                                        BusinessArea = it.BusinessArea,
                                        COArea = it.COArea,
                                        OrderDist = it.OrderDist,
                                        WBSDist = it.WBSDist,
                                        QtyDist = it.QtyDist,
                                        FlagType = it.FlagType,
                                    };
                                    this.PRItemsDist.Add(prItemDist);
                                    this.SaveChanges();
                                    it.Id = prItemDist.Id;
                                    it.PRItemId = prItemDist.PRItemId;
                                }
                            }

                            // Delete orphaned item distributions
                            var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                            var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == existingPrItem.Id).ToList();
                            var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                            foreach (var itemToDelete in itemDistToDelete)
                            {
                                this.Entry(itemToDelete).State = EntityState.Deleted;
                            }
                            #endregion
                        }
                        else
                        {
                            #region Create New PR Item for Existing Header
                            var newItem = new PRItemDB
                            {
                                PRHeaderId = existingPrHeader.Id,
                                AccountAssignment = updatedItem.accountAssignment,
                                ItemCategory = updatedItem.itemCategory,
                                PurchasingGroup = updatedItem.purchasingGroup,
                                PurchasingOrganization = updatedItem.purchasingOrganization,
                                MaterialNumber = updatedItem.material,
                                UOM = updatedItem.unitOfMeasure,
                                ShortText = updatedItem.shortText,
                                RTN = updatedItem.trackingNumber,
                                ActivityUnit = updatedItem.activityUnit,
                                DescriptionItem = updatedItem.descriptionItem,
                                ValuationClass = updatedItem.valuationClass,
                                MaterialGroup = updatedItem.materialGroup,
                                ServiceNumber = updatedItem.serviceNo,
                                DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                                SourceOfSupply = updatedItem.sourceOfSupply,
                                Currency = updatedItem.currency,
                                UnitPrice = updatedItem.grossPrice.Replace(",", ""),
                                Quantity = updatedItem.quantity.Replace(",", ""),
                                TotalPrice = updatedItem.totalPrice.Replace(",", ""),
                                ADDRNUMBER = updatedItem.ADDRNUMBER,
                                PIR = updatedItem.PIR,
                                SCTenderCode = updatedItem.SCTenderCode, //Tambah Tender Code
                                IsDeleted = updatedItem.IsDeleted,
                                ItemText = updatedItem.itemText,
                                ItemNote = updatedItem.itemNote, // Tambahan Desfara
                            };

                            this.PRItems.Add(newItem);
                            this.SaveChanges();
                            updatedItem.idItems = newItem.Id;
                            #endregion

                            #region Create PR Item Distribution for New Item
                            foreach (var it in updatedItem.ItemDist)
                            {
                                var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == newItem.Id);
                                if (existingPrItemDist != null)
                                {
                                    existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                    existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                    existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                    existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                    existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                    existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                    existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                    existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                    existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                    existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                    existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                    existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                                }
                                else
                                {
                                    var prItemDist = new PRItemDistDB
                                    {
                                        PRItemId = newItem.Id,
                                        ItemNo = it.ItemNo,
                                        ItemLine = it.ItemLine,
                                        ItemSerialNo = it.ItemSerialNo,
                                        GLAccountDist = it.GLAccountDist,
                                        CostCenterDist = it.CostCenterDist,
                                        ProfitCenter = it.ProfitCenter,
                                        BusinessArea = it.BusinessArea,
                                        COArea = it.COArea,
                                        OrderDist = it.OrderDist,
                                        WBSDist = it.WBSDist,
                                        QtyDist = it.QtyDist,
                                        FlagType = it.FlagType,
                                    };
                                    this.PRItemsDist.Add(prItemDist);
                                    this.SaveChanges();
                                    it.Id = prItemDist.Id;
                                    it.PRItemId = prItemDist.PRItemId;
                                }
                            }

                            // Delete orphaned item distributions for new item
                            var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                            var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == newItem.Id).ToList();
                            var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                            foreach (var itemToDelete in itemDistToDelete)
                            {
                                this.Entry(itemToDelete).State = EntityState.Deleted;
                            }

                            this.SaveChanges();
                            #endregion
                        }
                    }

                    // Delete orphaned items
                    var allItemsInMemory = Entity.items.ToList();
                    var allItems = this.PRItems.Where(item => item.PRHeaderId == existingPrHeader.Id).ToList();
                    var itemsToDelete = allItems.Where(dbItem => !allItemsInMemory.Any(memItem => memItem.idItems == dbItem.Id)).ToList();

                    foreach (var itemToDelete in itemsToDelete)
                    {
                        this.Entry(itemToDelete).State = EntityState.Deleted;
                    }

                    this.SaveChanges();
                    #endregion

                    #region Currency Conversion and Total Amount Calculation  
                    // Get conversion rate
                    decimal conversionRate = 0;
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    string conversionQuery;

                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";

                    var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                    if (conversionRateResult != 0)
                    {
                        conversionRate = (decimal)conversionRateResult;
                        if (conversionRate < 100)
                        {
                            conversionRate *= 1000;
                        }
                        _kurs_usd = conversionRateResult.ToString() ?? "0";
                    }
                    getFinalTotalAmountUSD = Entity.items
                       .Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                       .Sum(item =>
                       {
                           decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                           if (item.currency == "IDR" && conversionRate != 0)
                           {
                               itemTotalPrice /= conversionRate; // Convert IDR to USD
                               itemTotalPrice = Math.Ceiling(itemTotalPrice);
                           }
                           return itemTotalPrice;
                       });
                    decimal totalAmount = Entity.items.Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase)).Sum(item => decimal.Parse(item.totalPrice.Replace(",", "")));
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                        totalAmount,
                        existingPrHeader.Id
                    );
                    #endregion
                }

                #region Centralized Approval
                // Centralized/SaveAsDraft
                using (var httpClient = new HttpClient())
                using (var form = new MultipartFormDataContent())
                {
                    var payload = this.Database.SqlQuery<PRCentralizedRequest>($"select * from PRHeader where PrNumber = {Entity.prNumber}").FirstOrDefault();
                    //string email = payload.EUEmail ?? payload.Email;

                    var requestor = this.PREmployeeMaster.FirstOrDefault(e => e.Email == payload.Email);
                    var requestor_enduser = FindEndUser(payload.EUSNEmployee);
                    var endUserXupj = string.IsNullOrEmpty(payload.EUSNEmployee) ? null : requestor_enduser?.Employee_Xupj;


                    var updatedPrItems = this.Database.SqlQuery<PRCentralizedPRItem>($@"
                    select 
	                    ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(CostCenterDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY CostCenterDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as CostCenter,
                        ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(GLAccountDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY GLAccountDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as GLAccount,
                        CAST(IIF(ServiceNumber is null, 1, 0) as bit) as IsMaterial,
	                    CAST(IIF(MaterialNumber is null, 1, 0) as bit) as IsService,
                        *
                    from PRItem 
                    where PRHeaderId = {payload.Id}").ToList();

                    updatedPrItems.ForEach(item =>
                    {
                        item.ItemDist = this.Database.SqlQuery<PRCentralizedItemDist>($"select * from PRItemDist where PRItemId = {item.Id}").ToList();
                    });

                    payload.Items = updatedPrItems;
                    payload.__PARAM__ = new PRCentralizedRequestParam
                    {
                        PurchasingGroup = updatedPrItems.FirstOrDefault().PurchasingGroup,
                        TotalAmount = getFinalTotalAmountUSD.ToString() ?? "0"
                         ,
                        ConversionRate = _kurs_usd
                         ,
                        EndUser = endUserXupj ?? requestor.Employee_Xupj
                    };

                    CentralizedValidateRequest(payload);

                    var appId = System.Configuration.ConfigurationManager.AppSettings["Centralized_EPR_AppId"].ToString();
                    var docNumber = payload.PrNumber;
                    var requestorXupj = requestor.Employee_Xupj;
                    var fieldData = JsonConvert.SerializeObject(payload);
                    var action = "draft";
                    var comment = "Draft";
                    var deviceSource = "Web";

                    form.Add(new StringContent(appId), "AppId");
                    form.Add(new StringContent(docNumber), "DocumentNumber");
                    form.Add(new StringContent(requestorXupj), "Requestor");
                    form.Add(new StringContent(fieldData, Encoding.UTF8, "application/json"), "FieldData");
                    form.Add(new StringContent(action), "Action");
                    form.Add(new StringContent(comment), "Comment");
                    form.Add(new StringContent(deviceSource), "DeviceSource");

                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                    try
                    {
                        var centralizedEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_Endpoint"].ToString();
                        var response = await httpClient.PostAsync($"{centralizedEndpoint}/api/MyRequest", form);
                        var responseBody = await response.Content.ReadAsStringAsync();
                    }
                    catch (Exception e)
                    {
                        throw new Exception("Failed to create request", e);
                    }
                }
                #endregion


                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Success Save as Draft !",
                    DataAPI = null,
                    Payload = null,
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        //UPDATE 25 01 2026: update PR data only (no approval/email/SAP)
        public GeneralResponsesHelperAPI UpdatePRDB(RequestPR updatedEntity)
        {
            try
            {
                if (updatedEntity == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Updated entity is null."
                    };
                }

                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == updatedEntity.prNumber);
                if (existingPrHeader == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 404,
                        Reason = "PR not found."
                    };
                }

                existingPrHeader.HeaderNote = !string.IsNullOrEmpty(updatedEntity.headerNote) ? updatedEntity.headerNote : existingPrHeader.HeaderNote;
                existingPrHeader.PrType = !string.IsNullOrEmpty(updatedEntity.prType) ? updatedEntity.prType : existingPrHeader.PrType;
                existingPrHeader.CustomerDataActivity = !string.IsNullOrEmpty(updatedEntity.CustomerDataActivity) ? updatedEntity.CustomerDataActivity : existingPrHeader.CustomerDataActivity;
                existingPrHeader.PlantID = !string.IsNullOrEmpty(updatedEntity.PlantID) ? updatedEntity.PlantID : existingPrHeader.PlantID;
                existingPrHeader.IFRS16ContractNumber = !string.IsNullOrEmpty(updatedEntity.IFRS16ContractNumber) ? updatedEntity.IFRS16ContractNumber : existingPrHeader.IFRS16ContractNumber;
                existingPrHeader.PRDescription = !string.IsNullOrEmpty(updatedEntity.PRDescription) ? updatedEntity.PRDescription : existingPrHeader.PRDescription;
                existingPrHeader.PRPurpose = !string.IsNullOrEmpty(updatedEntity.PRPurpose) ? updatedEntity.PRPurpose : existingPrHeader.PRPurpose;
                existingPrHeader.DeliveryAddress = !string.IsNullOrEmpty(updatedEntity.DeliveryAddress) ? updatedEntity.DeliveryAddress : existingPrHeader.DeliveryAddress;
                existingPrHeader.TotalLine = !string.IsNullOrEmpty(updatedEntity.TotalLine) ? updatedEntity.TotalLine : existingPrHeader.TotalLine;
                existingPrHeader.RequestDate = Convert.ToDateTime(updatedEntity.RequestDate);
                existingPrHeader.SNEmployee = !string.IsNullOrEmpty(updatedEntity.SNEmployee) ? updatedEntity.SNEmployee : existingPrHeader.SNEmployee;
                existingPrHeader.RequestName = !string.IsNullOrEmpty(updatedEntity.RequestName) ? updatedEntity.RequestName : existingPrHeader.RequestName;
                existingPrHeader.Email = !string.IsNullOrEmpty(updatedEntity.Email) ? updatedEntity.Email : existingPrHeader.Email;
                existingPrHeader.DepartementBranch = !string.IsNullOrEmpty(updatedEntity.DepartementBranch) ? updatedEntity.DepartementBranch : existingPrHeader.DepartementBranch;
                existingPrHeader.BusinessArea = !string.IsNullOrEmpty(updatedEntity.BusinessArea) ? updatedEntity.BusinessArea : existingPrHeader.BusinessArea;
                existingPrHeader.NoteForInternal = !string.IsNullOrEmpty(updatedEntity.NoteForInternal) ? updatedEntity.NoteForInternal : existingPrHeader.NoteForInternal;
                existingPrHeader.NoteForVendor = !string.IsNullOrEmpty(updatedEntity.NoteForVendor) ? updatedEntity.NoteForVendor : existingPrHeader.NoteForVendor;
                existingPrHeader.UploadedFilename = !string.IsNullOrEmpty(updatedEntity.UploadedFilename) ? updatedEntity.UploadedFilename : existingPrHeader.UploadedFilename;
                existingPrHeader.EUSNEmployee = !string.IsNullOrEmpty(updatedEntity.EUSNEmployee) ? updatedEntity.EUSNEmployee : existingPrHeader.EUSNEmployee;
                existingPrHeader.EURequestName = !string.IsNullOrEmpty(updatedEntity.EURequestName) ? updatedEntity.EURequestName : existingPrHeader.EURequestName;
                existingPrHeader.EUEmail = !string.IsNullOrEmpty(updatedEntity.EUEmail) ? updatedEntity.EUEmail : existingPrHeader.EUEmail;
                existingPrHeader.EUDepartementBranch = !string.IsNullOrEmpty(updatedEntity.EUDepartementBranch) ? updatedEntity.EUDepartementBranch : existingPrHeader.EUDepartementBranch;
                existingPrHeader.EUBusinessArea = !string.IsNullOrEmpty(updatedEntity.EUBusinessArea) ? updatedEntity.EUBusinessArea : existingPrHeader.EUBusinessArea;
                existingPrHeader.GLAccount = !string.IsNullOrEmpty(updatedEntity.GLAccount) ? updatedEntity.GLAccount : existingPrHeader.GLAccount;

                this.SaveChanges();

                foreach (var updatedItem in updatedEntity.items)
                {
                    var existingPrItem = this.PRItems.FirstOrDefault(item => item.Id == updatedItem.idItems && item.PRHeaderId == existingPrHeader.Id);

                    if (existingPrItem != null)
                    {
                        existingPrItem.AccountAssignment = !string.IsNullOrEmpty(updatedItem.accountAssignment) ? updatedItem.accountAssignment : existingPrItem.AccountAssignment;
                        existingPrItem.ItemCategory = !string.IsNullOrEmpty(updatedItem.itemCategory) ? updatedItem.itemCategory : existingPrItem.ItemCategory;
                        existingPrItem.PurchasingGroup = !string.IsNullOrEmpty(updatedItem.purchasingGroup) ? updatedItem.purchasingGroup : existingPrItem.PurchasingGroup;
                        existingPrItem.PurchasingOrganization = !string.IsNullOrEmpty(updatedItem.purchasingOrganization) ? updatedItem.purchasingOrganization : existingPrItem.PurchasingOrganization;
                        existingPrItem.MaterialNumber = !string.IsNullOrEmpty(updatedItem.material) ? updatedItem.material : existingPrItem.MaterialNumber;
                        existingPrItem.UOM = !string.IsNullOrEmpty(updatedItem.unitOfMeasure) ? updatedItem.unitOfMeasure : existingPrItem.UOM;
                        existingPrItem.ShortText = !string.IsNullOrEmpty(updatedItem.shortText) ? updatedItem.shortText : existingPrItem.ShortText;
                        existingPrItem.RTN = !string.IsNullOrEmpty(updatedItem.trackingNumber) ? updatedItem.trackingNumber : existingPrItem.RTN;
                        existingPrItem.ActivityUnit = !string.IsNullOrEmpty(updatedItem.activityUnit) ? updatedItem.activityUnit : existingPrItem.ActivityUnit;
                        existingPrItem.DescriptionItem = !string.IsNullOrEmpty(updatedItem.descriptionItem) ? updatedItem.descriptionItem : existingPrItem.DescriptionItem;
                        existingPrItem.ValuationClass = !string.IsNullOrEmpty(updatedItem.valuationClass) ? updatedItem.valuationClass : existingPrItem.ValuationClass;
                        existingPrItem.MaterialGroup = !string.IsNullOrEmpty(updatedItem.materialGroup) ? updatedItem.materialGroup : existingPrItem.MaterialGroup;
                        existingPrItem.ServiceNumber = !string.IsNullOrEmpty(updatedItem.serviceNo) ? updatedItem.serviceNo : existingPrItem.ServiceNumber;
                        existingPrItem.SourceOfSupply = !string.IsNullOrEmpty(updatedItem.sourceOfSupply) ? updatedItem.sourceOfSupply : existingPrItem.SourceOfSupply;
                        existingPrItem.DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                        existingPrItem.Currency = !string.IsNullOrEmpty(updatedItem.currency) ? updatedItem.currency : existingPrItem.Currency;
                        existingPrItem.UnitPrice = !string.IsNullOrEmpty(updatedItem.grossPrice) ? updatedItem.grossPrice.Replace(",", "") : existingPrItem.UnitPrice;
                        existingPrItem.Quantity = !string.IsNullOrEmpty(updatedItem.quantity) ? updatedItem.quantity.Replace(",", "") : existingPrItem.Quantity;
                        existingPrItem.TotalPrice = !string.IsNullOrEmpty(updatedItem.totalPrice) ? updatedItem.totalPrice.Replace(",", "") : existingPrItem.TotalPrice;
                        existingPrItem.ADDRNUMBER = !string.IsNullOrEmpty(updatedItem.ADDRNUMBER) ? updatedItem.ADDRNUMBER : existingPrItem.ADDRNUMBER;
                        existingPrItem.PIR = !string.IsNullOrEmpty(updatedItem.PIR) ? updatedItem.PIR : existingPrItem.PIR;
                        existingPrItem.SCTenderCode = !string.IsNullOrEmpty(updatedItem.SCTenderCode) ? updatedItem.SCTenderCode : existingPrItem.SCTenderCode; //Tambah Tender Code
                        existingPrItem.IsDeleted = !string.IsNullOrEmpty(updatedItem.IsDeleted) ? updatedItem.IsDeleted : existingPrItem.IsDeleted;
                        existingPrItem.ItemText = !string.IsNullOrEmpty(updatedItem.itemText) ? updatedItem.itemText : existingPrItem.ItemText;
                        existingPrItem.ItemNote = !string.IsNullOrEmpty(updatedItem.itemNote) ? updatedItem.itemNote : existingPrItem.ItemNote;

                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == existingPrItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = existingPrItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == existingPrItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }
                    }
                    else
                    {
                        var newItem = new PRItemDB
                        {
                            PRHeaderId = existingPrHeader.Id,
                            AccountAssignment = updatedItem.accountAssignment,
                            ItemCategory = updatedItem.itemCategory,
                            PurchasingGroup = updatedItem.purchasingGroup,
                            PurchasingOrganization = updatedItem.purchasingOrganization,
                            MaterialNumber = updatedItem.material,
                            UOM = updatedItem.unitOfMeasure,
                            ShortText = updatedItem.shortText,
                            RTN = updatedItem.trackingNumber,
                            ActivityUnit = updatedItem.activityUnit,
                            DescriptionItem = updatedItem.descriptionItem,
                            ValuationClass = updatedItem.valuationClass,
                            MaterialGroup = updatedItem.materialGroup,
                            ServiceNumber = updatedItem.serviceNo,
                            DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            SourceOfSupply = updatedItem.sourceOfSupply,
                            Currency = updatedItem.currency,
                            UnitPrice = updatedItem.grossPrice.Replace(",", ""),
                            Quantity = updatedItem.quantity.Replace(",", ""),
                            TotalPrice = updatedItem.totalPrice.Replace(",", ""),
                            ADDRNUMBER = updatedItem.ADDRNUMBER,
                            PIR = updatedItem.PIR,
                            SCTenderCode = updatedItem.SCTenderCode, //Tambah Tender Code
                            IsDeleted = updatedItem.IsDeleted,
                            ItemText = updatedItem.itemText,
                            ItemNote = updatedItem.itemNote,
                        };

                        this.PRItems.Add(newItem);
                        this.SaveChanges();
                        updatedItem.idItems = newItem.Id;
                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == newItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = newItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == newItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }

                        this.SaveChanges();
                    }
                }

                var allItemsInMemory = updatedEntity.items.ToList();
                var allItems = this.PRItems.Where(item => item.PRHeaderId == existingPrHeader.Id).ToList();
                var itemsToDelete = allItems.Where(dbItem => !allItemsInMemory.Any(memItem => memItem.idItems == dbItem.Id)).ToList();

                foreach (var itemToDelete in itemsToDelete)
                {
                    this.Entry(itemToDelete).State = EntityState.Deleted;
                }

                this.SaveChanges();

                decimal totalAmount = updatedEntity.items.Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase)).Sum(item => decimal.Parse(item.totalPrice.Replace(",", "")));
                this.Database.ExecuteSqlCommand(
                    "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                    totalAmount,
                    existingPrHeader.Id
                );

                return new GeneralResponsesHelperAPI
                {
                    Code = 200,
                    Reason = "Successfully update Request: : " + updatedEntity.prNumber,
                    DataAPI = null,
                    Payload = null,
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }


        public GeneralResponsesHelperAPI UpdatePR(RequestPR updatedEntity)
        {
            try
            {
                if (updatedEntity == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Updated entity is null."
                    };
                }

                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == updatedEntity.prNumber);
                if (existingPrHeader == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 404,
                        Reason = "PR not found."
                    };
                }

                existingPrHeader.HeaderNote = !string.IsNullOrEmpty(updatedEntity.headerNote) ? updatedEntity.headerNote : existingPrHeader.HeaderNote;
                existingPrHeader.PrType = !string.IsNullOrEmpty(updatedEntity.prType) ? updatedEntity.prType : existingPrHeader.PrType;
                existingPrHeader.CustomerDataActivity = !string.IsNullOrEmpty(updatedEntity.CustomerDataActivity) ? updatedEntity.CustomerDataActivity : existingPrHeader.CustomerDataActivity;
                existingPrHeader.PlantID = !string.IsNullOrEmpty(updatedEntity.PlantID) ? updatedEntity.PlantID : existingPrHeader.PlantID;
                existingPrHeader.IFRS16ContractNumber = !string.IsNullOrEmpty(updatedEntity.IFRS16ContractNumber) ? updatedEntity.IFRS16ContractNumber : existingPrHeader.IFRS16ContractNumber;
                existingPrHeader.PRDescription = !string.IsNullOrEmpty(updatedEntity.PRDescription) ? updatedEntity.PRDescription : existingPrHeader.PRDescription;
                existingPrHeader.PRPurpose = !string.IsNullOrEmpty(updatedEntity.PRPurpose) ? updatedEntity.PRPurpose : existingPrHeader.PRPurpose;
                existingPrHeader.DeliveryAddress = !string.IsNullOrEmpty(updatedEntity.DeliveryAddress) ? updatedEntity.DeliveryAddress : existingPrHeader.DeliveryAddress;
                existingPrHeader.TotalLine = !string.IsNullOrEmpty(updatedEntity.TotalLine) ? updatedEntity.TotalLine : existingPrHeader.TotalLine;
                existingPrHeader.RequestDate = Convert.ToDateTime(updatedEntity.RequestDate);
                existingPrHeader.SNEmployee = !string.IsNullOrEmpty(updatedEntity.SNEmployee) ? updatedEntity.SNEmployee : existingPrHeader.SNEmployee;
                existingPrHeader.RequestName = !string.IsNullOrEmpty(updatedEntity.RequestName) ? updatedEntity.RequestName : existingPrHeader.RequestName;
                existingPrHeader.Email = !string.IsNullOrEmpty(updatedEntity.Email) ? updatedEntity.Email : existingPrHeader.Email;
                existingPrHeader.DepartementBranch = !string.IsNullOrEmpty(updatedEntity.DepartementBranch) ? updatedEntity.DepartementBranch : existingPrHeader.DepartementBranch;
                existingPrHeader.BusinessArea = !string.IsNullOrEmpty(updatedEntity.BusinessArea) ? updatedEntity.BusinessArea : existingPrHeader.BusinessArea;
                existingPrHeader.NoteForInternal = !string.IsNullOrEmpty(updatedEntity.NoteForInternal) ? updatedEntity.NoteForInternal : existingPrHeader.NoteForInternal;
                existingPrHeader.NoteForVendor = !string.IsNullOrEmpty(updatedEntity.NoteForVendor) ? updatedEntity.NoteForVendor : existingPrHeader.NoteForVendor;
                existingPrHeader.UploadedFilename = !string.IsNullOrEmpty(updatedEntity.UploadedFilename) ? updatedEntity.UploadedFilename : existingPrHeader.UploadedFilename;
                existingPrHeader.EUSNEmployee = !string.IsNullOrEmpty(updatedEntity.EUSNEmployee) ? updatedEntity.EUSNEmployee : existingPrHeader.EUSNEmployee;
                existingPrHeader.EURequestName = !string.IsNullOrEmpty(updatedEntity.EURequestName) ? updatedEntity.EURequestName : existingPrHeader.EURequestName;
                existingPrHeader.EUEmail = !string.IsNullOrEmpty(updatedEntity.EUEmail) ? updatedEntity.EUEmail : existingPrHeader.EUEmail;
                existingPrHeader.EUDepartementBranch = !string.IsNullOrEmpty(updatedEntity.EUDepartementBranch) ? updatedEntity.EUDepartementBranch : existingPrHeader.EUDepartementBranch;
                existingPrHeader.EUBusinessArea = !string.IsNullOrEmpty(updatedEntity.EUBusinessArea) ? updatedEntity.EUBusinessArea : existingPrHeader.EUBusinessArea;
                existingPrHeader.GLAccount = !string.IsNullOrEmpty(updatedEntity.GLAccount) ? updatedEntity.GLAccount : existingPrHeader.GLAccount;
                existingPrHeader.ApprovalStatus = "Waiting For Approval";

                this.SaveChanges();

                foreach (var updatedItem in updatedEntity.items)
                {
                    var existingPrItem = this.PRItems.FirstOrDefault(item => item.Id == updatedItem.idItems && item.PRHeaderId == existingPrHeader.Id);

                    if (existingPrItem != null)
                    {
                        existingPrItem.AccountAssignment = !string.IsNullOrEmpty(updatedItem.accountAssignment) ? updatedItem.accountAssignment : existingPrItem.AccountAssignment;
                        existingPrItem.ItemCategory = !string.IsNullOrEmpty(updatedItem.itemCategory) ? updatedItem.itemCategory : existingPrItem.ItemCategory;
                        existingPrItem.PurchasingGroup = !string.IsNullOrEmpty(updatedItem.purchasingGroup) ? updatedItem.purchasingGroup : existingPrItem.PurchasingGroup;
                        existingPrItem.PurchasingOrganization = !string.IsNullOrEmpty(updatedItem.purchasingOrganization) ? updatedItem.purchasingOrganization : existingPrItem.PurchasingOrganization;
                        existingPrItem.MaterialNumber = !string.IsNullOrEmpty(updatedItem.material) ? updatedItem.material : existingPrItem.MaterialNumber;
                        existingPrItem.UOM = !string.IsNullOrEmpty(updatedItem.unitOfMeasure) ? updatedItem.unitOfMeasure : existingPrItem.UOM;
                        existingPrItem.ShortText = !string.IsNullOrEmpty(updatedItem.shortText) ? updatedItem.shortText : existingPrItem.ShortText;
                        existingPrItem.RTN = !string.IsNullOrEmpty(updatedItem.trackingNumber) ? updatedItem.trackingNumber : existingPrItem.RTN;
                        existingPrItem.ActivityUnit = !string.IsNullOrEmpty(updatedItem.activityUnit) ? updatedItem.activityUnit : existingPrItem.ActivityUnit;
                        existingPrItem.DescriptionItem = !string.IsNullOrEmpty(updatedItem.descriptionItem) ? updatedItem.descriptionItem : existingPrItem.DescriptionItem;
                        existingPrItem.ValuationClass = !string.IsNullOrEmpty(updatedItem.valuationClass) ? updatedItem.valuationClass : existingPrItem.ValuationClass;
                        existingPrItem.MaterialGroup = !string.IsNullOrEmpty(updatedItem.materialGroup) ? updatedItem.materialGroup : existingPrItem.MaterialGroup;
                        existingPrItem.ServiceNumber = !string.IsNullOrEmpty(updatedItem.serviceNo) ? updatedItem.serviceNo : existingPrItem.ServiceNumber;
                        existingPrItem.SourceOfSupply = !string.IsNullOrEmpty(updatedItem.sourceOfSupply) ? updatedItem.sourceOfSupply : existingPrItem.SourceOfSupply;
                        existingPrItem.DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                        existingPrItem.Currency = !string.IsNullOrEmpty(updatedItem.currency) ? updatedItem.currency : existingPrItem.Currency;
                        existingPrItem.UnitPrice = !string.IsNullOrEmpty(updatedItem.grossPrice) ? updatedItem.grossPrice.Replace(",", "") : existingPrItem.UnitPrice;
                        existingPrItem.Quantity = !string.IsNullOrEmpty(updatedItem.quantity) ? updatedItem.quantity.Replace(",", "") : existingPrItem.Quantity;
                        existingPrItem.TotalPrice = !string.IsNullOrEmpty(updatedItem.totalPrice) ? updatedItem.totalPrice.Replace(",", "") : existingPrItem.TotalPrice;
                        existingPrItem.ADDRNUMBER = !string.IsNullOrEmpty(updatedItem.ADDRNUMBER) ? updatedItem.ADDRNUMBER : existingPrItem.ADDRNUMBER;
                        existingPrItem.PIR = !string.IsNullOrEmpty(updatedItem.PIR) ? updatedItem.PIR : existingPrItem.PIR;
                        existingPrItem.SCTenderCode = !string.IsNullOrEmpty(updatedItem.SCTenderCode) ? updatedItem.SCTenderCode : existingPrItem.SCTenderCode; // Tambah Tender Code
                        existingPrItem.IsDeleted = !string.IsNullOrEmpty(updatedItem.IsDeleted) ? updatedItem.IsDeleted : existingPrItem.IsDeleted;
                        existingPrItem.ItemText = !string.IsNullOrEmpty(updatedItem.itemText) ? updatedItem.itemText : existingPrItem.ItemText;
                        existingPrItem.ItemNote = !string.IsNullOrEmpty(updatedItem.itemNote) ? updatedItem.itemNote : existingPrItem.ItemNote;  // Tambahan Desfara

                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == existingPrItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = existingPrItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == existingPrItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }
                    }
                    else
                    {
                        var newItem = new PRItemDB
                        {
                            PRHeaderId = existingPrHeader.Id,
                            AccountAssignment = updatedItem.accountAssignment,
                            ItemCategory = updatedItem.itemCategory,
                            PurchasingGroup = updatedItem.purchasingGroup,
                            PurchasingOrganization = updatedItem.purchasingOrganization,
                            MaterialNumber = updatedItem.material,
                            UOM = updatedItem.unitOfMeasure,
                            ShortText = updatedItem.shortText,
                            RTN = updatedItem.trackingNumber,
                            ActivityUnit = updatedItem.activityUnit,
                            DescriptionItem = updatedItem.descriptionItem,
                            ValuationClass = updatedItem.valuationClass,
                            MaterialGroup = updatedItem.materialGroup,
                            ServiceNumber = updatedItem.serviceNo,
                            DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            SourceOfSupply = updatedItem.sourceOfSupply,
                            Currency = updatedItem.currency,
                            UnitPrice = updatedItem.grossPrice.Replace(",", ""),
                            Quantity = updatedItem.quantity.Replace(",", ""),
                            TotalPrice = updatedItem.totalPrice.Replace(",", ""),
                            ADDRNUMBER = updatedItem.ADDRNUMBER,
                            PIR = updatedItem.PIR,
                            SCTenderCode = updatedItem.SCTenderCode, // Tambah Tender Code
                            IsDeleted = updatedItem.IsDeleted,
                            ItemText = updatedItem.itemText,
                            ItemNote = updatedItem.itemNote, // Tambahan Desfara
                        };

                        this.PRItems.Add(newItem);
                        this.SaveChanges();
                        updatedItem.idItems = newItem.Id;
                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == newItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = newItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == newItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }

                        this.SaveChanges();
                    }
                }

                var allItemsInMemory = updatedEntity.items.ToList();
                var allItems = this.PRItems.Where(item => item.PRHeaderId == existingPrHeader.Id).ToList();
                var itemsToDelete = allItems.Where(dbItem => !allItemsInMemory.Any(memItem => memItem.idItems == dbItem.Id)).ToList();

                foreach (var itemToDelete in itemsToDelete)
                {
                    this.Entry(itemToDelete).State = EntityState.Deleted;
                }

                this.SaveChanges();

                decimal totalAmount = updatedEntity.items.Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase)).Sum(item => decimal.Parse(item.totalPrice.Replace(",", "")));
                this.Database.ExecuteSqlCommand(
                    "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                    totalAmount,
                    existingPrHeader.Id
                );

                string sqlQuery = @"
                    WITH SelectedLayer AS (
                        SELECT TOP
                            1 Layer 
                        FROM
                            PRLevelValue 
                        WHERE
                            Location = ( SELECT TOP 1 Location FROM [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval] WHERE PurchasingGroup = @purchasingGroup ) 
                            AND MaxLimit >= @maxLimit 
                        ORDER BY
                            MaxLimit ASC 
                        ) SELECT
                        * 
                    FROM
                        (
                        SELECT
                            [EmployeeMaster].Employee_Name,
                            [EmployeeMaster].Employee_Vendor,
                            [EmployeeMaster].Email,
                            [EmployeeMaster].[Level],
                            '1' AS Layer,
                            @purchasingGroup AS PurchasingGroup 
                        FROM
                            [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                        WHERE
                            [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) UNION ALL
                        SELECT
                            [EmployeeMaster].Employee_Name,
                            [EmployeeMaster].Employee_Vendor,
                            [EmployeeMaster].Email,
                            [EmployeeMaster].[Level],
                            [PRHierarkiApprovalDetail].Layer,
                            [PRHierarkiApproval].PurchasingGroup 
                        FROM
                            [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval]
                            JOIN [Proc_PR_MM_SM].[dbo].[PRHierarkiApprovalDetail] ON [PRHierarkiApprovalDetail].HierarkiID = [PRHierarkiApproval].ID
                            JOIN [Proc_PR_MM_SM].[dbo].[PRLevelValue] ON [PRLevelValue].Layer= [PRHierarkiApprovalDetail].Layer 
                            AND [PRLevelValue].Location= [PRHierarkiApproval].Location
                            JOIN [Proc_PR_MM_SM].[dbo].[EmployeeMaster] ON [PRHierarkiApprovalDetail].Position_object_id = [EmployeeMaster].Position_object_id 
                        WHERE
                            [PRHierarkiApproval].PurchasingGroup = @purchasingGroup 
                            AND [PRHierarkiApprovalDetail].Layer <= ( SELECT Layer FROM SelectedLayer ) 
                            AND Email LIKE '%_@__%.__%'
                        AND
                        CASE
                                
                                WHEN [EmployeeMaster].[Level] = '10' THEN
                                '9Z'
                                WHEN [EmployeeMaster].[Level] = '7A' THEN
                                '7C' ELSE [EmployeeMaster].[Level] 
                            END >= (
                        SELECT
                        CASE
                                
                            WHEN
                                [EmployeeMaster].[Level] = '10' THEN
                                    '9Z' ELSE [EmployeeMaster].[Level] 
                                END 
                                FROM
                                    [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                                WHERE
                                    [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) 
                                ) 
                            ) AS my_table 
                        ORDER BY
                        CASE
                                
                                WHEN [Level] = '10' THEN
                                '9Z'
                                WHEN [Level] = '7A' THEN
                                '7C' ELSE [Level] 
                            END ASC,
                        Layer ASC;
                ";

                decimal conversionRate = 0;
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                string conversionQuery;

                if (environment == "Production")
                {
                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                }
                else
                {
                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                }

                var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                if (conversionRateResult != 0)
                {
                    conversionRate = (decimal)conversionRateResult;
                    if (conversionRate < 100)
                    {
                        conversionRate *= 1000;
                    }
                }
                else
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 500,
                        Reason = $"USD to IDR exchange rate not found in system"
                    };
                }

                decimal maxLimit = updatedEntity.items.Sum(item =>
                {
                    decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                    if (item.currency == "IDR" && conversionRate != 0)
                    {
                        itemTotalPrice /= conversionRate; // Convert IDR to USD
                        itemTotalPrice = Math.Ceiling(itemTotalPrice); // Round up to the nearest whole number (dollar)
                    }
                    return itemTotalPrice;
                });

                var purchasingGroupParameter = new SqlParameter("purchasingGroup", updatedEntity.items.FirstOrDefault()?.purchasingGroup ?? string.Empty);
                var maxLimitParameter = new SqlParameter("maxLimit", maxLimit);
                var employeeIdRequestorParameter = new SqlParameter("employeeEmailRequestor", updatedEntity.EUEmail ?? updatedEntity.Email);

                var results = this.Database.SqlQuery<ApprovalHierarchyDTO>(sqlQuery, purchasingGroupParameter, maxLimitParameter, employeeIdRequestorParameter).ToList();

                int stepCounter = 1;
                string emailForStepOne = null;
                foreach (var result in results)
                {
                    if (stepCounter == 1)
                    {
                        emailForStepOne = result.Email;
                    }

                    var logEntry = new PRApprovalLog
                    {
                        PRNumber = existingPrHeader.PrNumber,
                        Email = result.Email,
                        Employee_Vendor = result.Employee_Vendor,
                        Employee_Name = result.Employee_Name,
                        StatusApproval = stepCounter == 1 ? "Waiting For Approval" : null,
                        StepApproval = stepCounter
                    };

                    this.PRApprovalLogs.Add(logEntry);
                    stepCounter++;
                }
                this.SaveChanges();

                var quantitySum = this.Database.SqlQuery<int>(
                            "SELECT SUM(CAST(PRItem.Quantity AS INT)) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                            updatedEntity.prNumber
                        ).FirstOrDefault();

                var totalAmountSum = this.Database.SqlQuery<decimal>(
                    "SELECT SUM(CAST(PRItem.TotalPrice AS DECIMAL(18,2))) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PRHeader.PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                    updatedEntity.prNumber
                ).FirstOrDefault();

                var Email = EmailServicesPR.EmailSenderPR(emailForStepOne, "approval", $"e-PR# {updatedEntity.prNumber} Need Your Approval",
                                null, updatedEntity.prNumber, updatedEntity.RequestName, updatedEntity.PRPurpose,
                                updatedEntity.items[0].descriptionItem, quantitySum.ToString(), totalAmountSum.ToString(), null,
                                null, null, null, null);

                return new GeneralResponsesHelperAPI
                {
                    Code = 200,
                    Reason = "Successfully submit Request: : " + updatedEntity.prNumber,
                    DataAPI = null,
                    Payload = null,
                };
            }

            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public GeneralResponsesHelperAPI UpdatePRSAP(RequestPR updatedEntity)
        {
            try
            {
                if (updatedEntity == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Updated entity is null."
                    };
                }

                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == updatedEntity.prNumber);
                if (existingPrHeader == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 404,
                        Reason = "PR not found."
                    };
                }

                existingPrHeader.HeaderNote = !string.IsNullOrEmpty(updatedEntity.headerNote) ? updatedEntity.headerNote : existingPrHeader.HeaderNote;
                existingPrHeader.PrType = !string.IsNullOrEmpty(updatedEntity.prType) ? updatedEntity.prType : existingPrHeader.PrType;
                existingPrHeader.CustomerDataActivity = !string.IsNullOrEmpty(updatedEntity.CustomerDataActivity) ? updatedEntity.CustomerDataActivity : existingPrHeader.CustomerDataActivity;
                existingPrHeader.PlantID = !string.IsNullOrEmpty(updatedEntity.PlantID) ? updatedEntity.PlantID : existingPrHeader.PlantID;
                existingPrHeader.IFRS16ContractNumber = !string.IsNullOrEmpty(updatedEntity.IFRS16ContractNumber) ? updatedEntity.IFRS16ContractNumber : existingPrHeader.IFRS16ContractNumber;
                existingPrHeader.PRDescription = !string.IsNullOrEmpty(updatedEntity.PRDescription) ? updatedEntity.PRDescription : existingPrHeader.PRDescription;
                existingPrHeader.PRPurpose = !string.IsNullOrEmpty(updatedEntity.PRPurpose) ? updatedEntity.PRPurpose : existingPrHeader.PRPurpose;
                existingPrHeader.DeliveryAddress = !string.IsNullOrEmpty(updatedEntity.DeliveryAddress) ? updatedEntity.DeliveryAddress : existingPrHeader.DeliveryAddress;
                existingPrHeader.TotalLine = !string.IsNullOrEmpty(updatedEntity.TotalLine) ? updatedEntity.TotalLine : existingPrHeader.TotalLine;
                existingPrHeader.RequestDate = Convert.ToDateTime(updatedEntity.RequestDate);
                existingPrHeader.SNEmployee = !string.IsNullOrEmpty(updatedEntity.SNEmployee) ? updatedEntity.SNEmployee : existingPrHeader.SNEmployee;
                existingPrHeader.RequestName = !string.IsNullOrEmpty(updatedEntity.RequestName) ? updatedEntity.RequestName : existingPrHeader.RequestName;
                existingPrHeader.Email = !string.IsNullOrEmpty(updatedEntity.Email) ? updatedEntity.Email : existingPrHeader.Email;
                existingPrHeader.DepartementBranch = !string.IsNullOrEmpty(updatedEntity.DepartementBranch) ? updatedEntity.DepartementBranch : existingPrHeader.DepartementBranch;
                existingPrHeader.BusinessArea = !string.IsNullOrEmpty(updatedEntity.BusinessArea) ? updatedEntity.BusinessArea : existingPrHeader.BusinessArea;
                existingPrHeader.NoteForInternal = !string.IsNullOrEmpty(updatedEntity.NoteForInternal) ? updatedEntity.NoteForInternal : existingPrHeader.NoteForInternal;
                existingPrHeader.NoteForVendor = !string.IsNullOrEmpty(updatedEntity.NoteForVendor) ? updatedEntity.NoteForVendor : existingPrHeader.NoteForVendor;
                existingPrHeader.UploadedFilename = !string.IsNullOrEmpty(updatedEntity.UploadedFilename) ? updatedEntity.UploadedFilename : existingPrHeader.UploadedFilename;
                existingPrHeader.EUSNEmployee = !string.IsNullOrEmpty(updatedEntity.EUSNEmployee) ? updatedEntity.EUSNEmployee : existingPrHeader.EUSNEmployee;
                existingPrHeader.EURequestName = !string.IsNullOrEmpty(updatedEntity.EURequestName) ? updatedEntity.EURequestName : existingPrHeader.EURequestName;
                existingPrHeader.EUEmail = !string.IsNullOrEmpty(updatedEntity.EUEmail) ? updatedEntity.EUEmail : existingPrHeader.EUEmail;
                existingPrHeader.EUDepartementBranch = !string.IsNullOrEmpty(updatedEntity.EUDepartementBranch) ? updatedEntity.EUDepartementBranch : existingPrHeader.EUDepartementBranch;
                existingPrHeader.EUBusinessArea = !string.IsNullOrEmpty(updatedEntity.EUBusinessArea) ? updatedEntity.EUBusinessArea : existingPrHeader.EUBusinessArea;
                existingPrHeader.GLAccount = !string.IsNullOrEmpty(updatedEntity.GLAccount) ? updatedEntity.GLAccount : existingPrHeader.GLAccount;
                existingPrHeader.ApprovalStatus = "Waiting For Approval";

                this.SaveChanges();

                foreach (var updatedItem in updatedEntity.items)
                {
                    var existingPrItem = this.PRItems.FirstOrDefault(item => item.Id == updatedItem.idItems && item.PRHeaderId == existingPrHeader.Id);

                    if (existingPrItem != null)
                    {
                        existingPrItem.AccountAssignment = !string.IsNullOrEmpty(updatedItem.accountAssignment) ? updatedItem.accountAssignment : existingPrItem.AccountAssignment;
                        existingPrItem.ItemCategory = !string.IsNullOrEmpty(updatedItem.itemCategory) ? updatedItem.itemCategory : existingPrItem.ItemCategory;
                        existingPrItem.PurchasingGroup = !string.IsNullOrEmpty(updatedItem.purchasingGroup) ? updatedItem.purchasingGroup : existingPrItem.PurchasingGroup;
                        existingPrItem.PurchasingOrganization = !string.IsNullOrEmpty(updatedItem.purchasingOrganization) ? updatedItem.purchasingOrganization : existingPrItem.PurchasingOrganization;
                        existingPrItem.MaterialNumber = !string.IsNullOrEmpty(updatedItem.material) ? updatedItem.material : existingPrItem.MaterialNumber;
                        existingPrItem.UOM = !string.IsNullOrEmpty(updatedItem.unitOfMeasure) ? updatedItem.unitOfMeasure : existingPrItem.UOM;
                        existingPrItem.ShortText = !string.IsNullOrEmpty(updatedItem.shortText) ? updatedItem.shortText : existingPrItem.ShortText;
                        existingPrItem.RTN = !string.IsNullOrEmpty(updatedItem.trackingNumber) ? updatedItem.trackingNumber : existingPrItem.RTN;
                        existingPrItem.ActivityUnit = !string.IsNullOrEmpty(updatedItem.activityUnit) ? updatedItem.activityUnit : existingPrItem.ActivityUnit;
                        existingPrItem.DescriptionItem = !string.IsNullOrEmpty(updatedItem.descriptionItem) ? updatedItem.descriptionItem : existingPrItem.DescriptionItem;
                        existingPrItem.ValuationClass = !string.IsNullOrEmpty(updatedItem.valuationClass) ? updatedItem.valuationClass : existingPrItem.ValuationClass;
                        existingPrItem.MaterialGroup = !string.IsNullOrEmpty(updatedItem.materialGroup) ? updatedItem.materialGroup : existingPrItem.MaterialGroup;
                        existingPrItem.ServiceNumber = !string.IsNullOrEmpty(updatedItem.serviceNo) ? updatedItem.serviceNo : existingPrItem.ServiceNumber;
                        existingPrItem.SourceOfSupply = !string.IsNullOrEmpty(updatedItem.sourceOfSupply) ? updatedItem.sourceOfSupply : existingPrItem.SourceOfSupply;
                        existingPrItem.DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                        existingPrItem.Currency = !string.IsNullOrEmpty(updatedItem.currency) ? updatedItem.currency : existingPrItem.Currency;
                        existingPrItem.UnitPrice = !string.IsNullOrEmpty(updatedItem.grossPrice) ? updatedItem.grossPrice.Replace(",", "") : existingPrItem.UnitPrice;
                        existingPrItem.Quantity = !string.IsNullOrEmpty(updatedItem.quantity) ? updatedItem.quantity.Replace(",", "") : existingPrItem.Quantity;
                        existingPrItem.TotalPrice = !string.IsNullOrEmpty(updatedItem.totalPrice) ? updatedItem.totalPrice.Replace(",", "") : existingPrItem.TotalPrice;
                        existingPrItem.ADDRNUMBER = !string.IsNullOrEmpty(updatedItem.ADDRNUMBER) ? updatedItem.ADDRNUMBER : existingPrItem.ADDRNUMBER;
                        existingPrItem.PIR = !string.IsNullOrEmpty(updatedItem.PIR) ? updatedItem.PIR : existingPrItem.PIR;
                        existingPrItem.SCTenderCode = !string.IsNullOrEmpty(updatedItem.SCTenderCode) ? updatedItem.SCTenderCode : existingPrItem.SCTenderCode; // Tambah Tender Code
                        existingPrItem.IsDeleted = !string.IsNullOrEmpty(updatedItem.IsDeleted) ? updatedItem.IsDeleted : existingPrItem.IsDeleted;
                        existingPrItem.ItemText = !string.IsNullOrEmpty(updatedItem.itemText) ? updatedItem.itemText : existingPrItem.ItemText;
                        existingPrItem.ItemNote = !string.IsNullOrEmpty(updatedItem.itemNote) ? updatedItem.itemNote : existingPrItem.ItemNote;  // Tambahan Desfara

                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == existingPrItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = existingPrItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == existingPrItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }
                    }
                    else
                    {
                        var newItem = new PRItemDB
                        {
                            PRHeaderId = existingPrHeader.Id,
                            AccountAssignment = updatedItem.accountAssignment,
                            ItemCategory = updatedItem.itemCategory,
                            PurchasingGroup = updatedItem.purchasingGroup,
                            PurchasingOrganization = updatedItem.purchasingOrganization,
                            MaterialNumber = updatedItem.material,
                            UOM = updatedItem.unitOfMeasure,
                            ShortText = updatedItem.shortText,
                            RTN = updatedItem.trackingNumber,
                            ActivityUnit = updatedItem.activityUnit,
                            DescriptionItem = updatedItem.descriptionItem,
                            ValuationClass = updatedItem.valuationClass,
                            MaterialGroup = updatedItem.materialGroup,
                            ServiceNumber = updatedItem.serviceNo,
                            DeliveryDate = DateTime.ParseExact(updatedItem.deliveryDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            SourceOfSupply = updatedItem.sourceOfSupply,
                            Currency = updatedItem.currency,
                            UnitPrice = updatedItem.grossPrice.Replace(",", ""),
                            Quantity = updatedItem.quantity.Replace(",", ""),
                            TotalPrice = updatedItem.totalPrice.Replace(",", ""),
                            ADDRNUMBER = updatedItem.ADDRNUMBER,
                            PIR = updatedItem.PIR,
                            SCTenderCode = updatedItem.SCTenderCode, // Tambah Tender Code
                            IsDeleted = updatedItem.IsDeleted,
                            ItemText = updatedItem.itemText,
                            ItemNote = updatedItem.itemNote, // Tambahan Desfara
                        };

                        this.PRItems.Add(newItem);
                        this.SaveChanges();
                        updatedItem.idItems = newItem.Id;
                        foreach (var it in updatedItem.ItemDist)
                        {
                            var existingPrItemDist = PRItemsDist.FirstOrDefault(item => item.Id == it.Id && it.PRItemId == newItem.Id);
                            if (existingPrItemDist != null)
                            {
                                existingPrItemDist.ItemNo = !string.IsNullOrEmpty(it.ItemNo) ? it.ItemNo : existingPrItemDist.ItemNo;
                                existingPrItemDist.ItemLine = !string.IsNullOrEmpty(it.ItemLine) ? it.ItemLine : existingPrItemDist.ItemLine;
                                existingPrItemDist.ItemSerialNo = !string.IsNullOrEmpty(it.ItemSerialNo) ? it.ItemSerialNo : existingPrItemDist.ItemSerialNo;
                                existingPrItemDist.GLAccountDist = !string.IsNullOrEmpty(it.GLAccountDist) ? it.GLAccountDist : existingPrItemDist.GLAccountDist;
                                existingPrItemDist.CostCenterDist = !string.IsNullOrEmpty(it.CostCenterDist) ? it.CostCenterDist : existingPrItemDist.CostCenterDist;
                                existingPrItemDist.ProfitCenter = !string.IsNullOrEmpty(it.ProfitCenter) ? it.ProfitCenter : existingPrItemDist.ProfitCenter;
                                existingPrItemDist.BusinessArea = !string.IsNullOrEmpty(it.BusinessArea) ? it.BusinessArea : existingPrItemDist.BusinessArea;
                                existingPrItemDist.COArea = !string.IsNullOrEmpty(it.COArea) ? it.COArea : existingPrItemDist.COArea;
                                existingPrItemDist.OrderDist = !string.IsNullOrEmpty(it.OrderDist) ? it.OrderDist : existingPrItemDist.OrderDist;
                                existingPrItemDist.WBSDist = !string.IsNullOrEmpty(it.WBSDist) ? it.WBSDist : existingPrItemDist.WBSDist;
                                existingPrItemDist.QtyDist = !string.IsNullOrEmpty(it.QtyDist.ToString()) ? it.QtyDist : existingPrItemDist.QtyDist;
                                existingPrItemDist.FlagType = !string.IsNullOrEmpty(it.FlagType) ? it.FlagType : existingPrItemDist.FlagType;
                            }
                            else
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = newItem.Id,
                                    ItemNo = it.ItemNo,
                                    ItemLine = it.ItemLine,
                                    ItemSerialNo = it.ItemSerialNo,
                                    GLAccountDist = it.GLAccountDist,
                                    CostCenterDist = it.CostCenterDist,
                                    ProfitCenter = it.ProfitCenter,
                                    BusinessArea = it.BusinessArea,
                                    COArea = it.COArea,
                                    OrderDist = it.OrderDist,
                                    WBSDist = it.WBSDist,
                                    QtyDist = it.QtyDist,
                                    FlagType = it.FlagType,
                                };
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                                it.Id = prItemDist.Id;
                                it.PRItemId = prItemDist.PRItemId;
                            }
                        }
                        var allItemsDistInMemory = updatedItem.ItemDist.ToList();
                        var allItemsDist = this.PRItemsDist.Where(x => x.PRItemId == newItem.Id).ToList();
                        var itemDistToDelete = allItemsDist.Where(x => !allItemsDistInMemory.Any(m => m.Id == x.Id)).ToList();
                        foreach (var itemToDelete in itemDistToDelete)
                        {
                            this.Entry(itemToDelete).State = EntityState.Deleted;
                        }

                        this.SaveChanges();
                    }
                }

                var allItemsInMemory = updatedEntity.items.ToList();
                var allItems = this.PRItems.Where(item => item.PRHeaderId == existingPrHeader.Id).ToList();
                var itemsToDelete = allItems.Where(dbItem => !allItemsInMemory.Any(memItem => memItem.idItems == dbItem.Id)).ToList();

                foreach (var itemToDelete in itemsToDelete)
                {
                    this.Entry(itemToDelete).State = EntityState.Deleted;
                }

                this.SaveChanges();

                decimal totalAmount = updatedEntity.items.Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase)).Sum(item => decimal.Parse(item.totalPrice.Replace(",", "")));
                this.Database.ExecuteSqlCommand(
                    "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0 WHERE Id = @p1",
                    totalAmount,
                    existingPrHeader.Id
                );

                string sqlQuery = @"
                    WITH SelectedLayer AS (
                        SELECT TOP
                            1 Layer 
                        FROM
                            PRLevelValue 
                        WHERE
                            Location = ( SELECT TOP 1 Location FROM [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval] WHERE PurchasingGroup = @purchasingGroup ) 
                            AND MaxLimit >= @maxLimit 
                        ORDER BY
                            MaxLimit ASC 
                        ) SELECT
                        * 
                    FROM
                        (
                        SELECT
                            [EmployeeMaster].Employee_Name,
                            [EmployeeMaster].Employee_Vendor,
                            [EmployeeMaster].Email,
                            [EmployeeMaster].[Level],
                            '1' AS Layer,
                            @purchasingGroup AS PurchasingGroup 
                        FROM
                            [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                        WHERE
                            [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) UNION ALL
                        SELECT
                            [EmployeeMaster].Employee_Name,
                            [EmployeeMaster].Employee_Vendor,
                            [EmployeeMaster].Email,
                            [EmployeeMaster].[Level],
                            [PRHierarkiApprovalDetail].Layer,
                            [PRHierarkiApproval].PurchasingGroup 
                        FROM
                            [Proc_PR_MM_SM].[dbo].[PRHierarkiApproval]
                            JOIN [Proc_PR_MM_SM].[dbo].[PRHierarkiApprovalDetail] ON [PRHierarkiApprovalDetail].HierarkiID = [PRHierarkiApproval].ID
                            JOIN [Proc_PR_MM_SM].[dbo].[PRLevelValue] ON [PRLevelValue].Layer= [PRHierarkiApprovalDetail].Layer 
                            AND [PRLevelValue].Location= [PRHierarkiApproval].Location
                            JOIN [Proc_PR_MM_SM].[dbo].[EmployeeMaster] ON [PRHierarkiApprovalDetail].Position_object_id = [EmployeeMaster].Position_object_id 
                        WHERE
                            [PRHierarkiApproval].PurchasingGroup = @purchasingGroup 
                            AND [PRHierarkiApprovalDetail].Layer <= ( SELECT Layer FROM SelectedLayer ) 
                            AND Email LIKE '%_@__%.__%'
                        AND
                        CASE
                                
                                WHEN [EmployeeMaster].[Level] = '10' THEN
                                '9Z'
                                WHEN [EmployeeMaster].[Level] = '7A' THEN
                                '7C' ELSE [EmployeeMaster].[Level] 
                            END >= (
                        SELECT
                        CASE
                                
                            WHEN
                                [EmployeeMaster].[Level] = '10' THEN
                                    '9Z' ELSE [EmployeeMaster].[Level] 
                                END 
                                FROM
                                    [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                                WHERE
                                    [EmployeeMaster].Employee_Id= ( SELECT Superior_ID FROM [Proc_PR_MM_SM].[dbo].[EmployeeMaster] WHERE Email = @employeeEmailRequestor ) 
                                ) 
                            ) AS my_table 
                        ORDER BY
                        CASE
                                
                                WHEN [Level] = '10' THEN
                                '9Z'
                                WHEN [Level] = '7A' THEN
                                '7C' ELSE [Level] 
                            END ASC,
                        Layer ASC;
                ";

                decimal conversionRate = 0;
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                string conversionQuery;

                if (environment == "Production")
                {
                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                }
                else
                {
                    conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";
                }

                var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                if (conversionRateResult != 0)
                {
                    conversionRate = (decimal)conversionRateResult;
                    if (conversionRate < 100)
                    {
                        conversionRate *= 1000;
                    }
                }

                decimal maxLimit = updatedEntity.items.Sum(item =>
                {
                    decimal itemTotalPrice = decimal.Parse(item.totalPrice.Replace(",", "").Replace(".00", ""));
                    if (item.currency == "IDR" && conversionRate != 0)
                    {
                        itemTotalPrice /= conversionRate; // Convert IDR to USD
                        itemTotalPrice = Math.Ceiling(itemTotalPrice); // Round up to the nearest whole number (dollar)
                    }
                    return itemTotalPrice;
                });

                var purchasingGroupParameter = new SqlParameter("purchasingGroup", updatedEntity.items.FirstOrDefault()?.purchasingGroup ?? string.Empty);
                var maxLimitParameter = new SqlParameter("maxLimit", maxLimit);
                var employeeIdRequestorParameter = new SqlParameter("employeeEmailRequestor", updatedEntity.EUEmail ?? updatedEntity.Email);

                var results = this.Database.SqlQuery<ApprovalHierarchyDTO>(sqlQuery, purchasingGroupParameter, maxLimitParameter, employeeIdRequestorParameter).ToList();

                int stepCounter = 1;
                string emailForStepOne = null;
                foreach (var result in results)
                {
                    if (stepCounter == 1)
                    {
                        emailForStepOne = result.Email;
                    }

                    var logEntry = new PRApprovalLog
                    {
                        PRNumber = existingPrHeader.PrNumber,
                        Email = result.Email,
                        Employee_Vendor = result.Employee_Vendor,
                        Employee_Name = result.Employee_Name,
                        StatusApproval = stepCounter == 1 ? "Waiting For Approval" : null,
                        StepApproval = stepCounter
                    };

                    this.PRApprovalLogs.Add(logEntry);
                    stepCounter++;
                }
                this.SaveChanges();

                var quantitySum = this.Database.SqlQuery<int>(
                            "SELECT SUM(CAST(PRItem.Quantity AS INT)) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                            updatedEntity.prNumber
                        ).FirstOrDefault();
                var totalAmountSum = this.Database.SqlQuery<decimal>(
                    "SELECT SUM(CAST(PRItem.TotalPrice AS DECIMAL(18,2))) FROM dbo.PRHeader JOIN dbo.PRItem ON PRHeader.Id = PRItem.PRHeaderId WHERE PRHeader.PrNumber = @p0 AND PRItem.IsDeleted IS NULL",
                    updatedEntity.prNumber
                ).FirstOrDefault();

                var Email = EmailServicesPR.EmailSenderPR(emailForStepOne, "approval", $"e-PR# {updatedEntity.prNumber} Need Your Approval",
                                null, updatedEntity.prNumber, updatedEntity.RequestName, updatedEntity.PRPurpose,
                                updatedEntity.items[0].descriptionItem, quantitySum.ToString(), totalAmountSum.ToString(), null,
                                null, null, null, null);

                return new GeneralResponsesHelperAPI
                {
                    Code = 200,
                    Reason = "Successfully modify Request: : " + updatedEntity.prNumber,
                    DataAPI = null,
                    Payload = null,
                };
            }

            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public GeneralResponsesHelperAPI ResendPRtoSAP(RequestPR Entity)
        {
            try
            {
                var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", Entity.prNumber).FirstOrDefault();
                var DataList = this.Database.SqlQuery<PRItemDTO>("SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();
                var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
                var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();

                var PayloadSAP = new PayloadPR()
                {
                    prNumber = !string.IsNullOrEmpty(headerData.PrNumberSAP) ? headerData.PrNumberSAP : headerData.PrNumber,
                    headerNote = headerData.HeaderNote,
                    prType = headerData.PrType,
                    items = itemDataList.Select((itemData, Index) => new NewPRItem()
                    {
                        itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                        accountAssignment = itemData.AccountAssignment ?? "",
                        itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                        material = itemData.MaterialNumber ?? "",
                        qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                        grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                        shortText = itemData.ShortText ?? "",
                        unitOfMeasure = itemData.UOM ?? "",
                        currency = itemData.Currency ?? "",
                        deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                        materialGroup = itemData.MaterialGroup ?? "",
                        plant = headerData.PlantID ?? "",
                        purchasingGroup = "SCI", //itemData.PurchasingGroup ?? "",
                        purchasingOrganization = itemData.PurchasingOrganization ?? "",
                        requestedBy = headerData.EURequestName ?? headerData.RequestName,
                        trackingNumber = itemData.RTN ?? "",
                        vendorMaterialNumber = "",
                        itemText = itemData.ItemText ?? "",
                        itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                        SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                        fixedVendor = itemData.SourceOfSupply ?? "",
                        infoRec = itemData.PIR ?? "",
                        address = itemData.ADDRNUMBER ?? "",
                        multiAccAssmnt = itemData.ItemCategory == "0" ? (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                        deleteIndicator = "",
                        items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                    }).ToList(),
                    services = serviceDataList.Select(itemData => new NewPRService()
                    {
                        ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                        serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                        serviceNo = itemData.ServiceNumber ?? "",
                        //SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                        quantity = itemData.Quantity.Replace(",", "") ?? "",
                        grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                        multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                        servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                    }).ToList(),
                };

                var CreatePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
                var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

                if (CreatePRSAP == null || CreatePRSAP.DataAPI == null)
                {
                    this.Database.ExecuteSqlCommand(
                       "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = 'Cannot Connect to SAP', PayloadSAP = @p1 WHERE PrNumber = @p0",
                       Entity.prNumber,
                       serializedPayloadSAP
                   );

                    var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {Entity.prNumber} Rejection By SAP Notification",
                                null, Entity.prNumber, null, null,
                                null, null, null, "cannot connect to SAP",
                                null, null, null, null);
                }

                else if (CreatePRSAP.DataAPI.messageType == "E")
                {
                    string sapErrorMessage = CreatePRSAP.DataAPI.messageText;

                    if (string.IsNullOrEmpty(sapErrorMessage))
                    {
                        sapErrorMessage = "Message Text SAP is null";
                    }

                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = @p0, PayloadSAP = @p2 WHERE PrNumber = @p1",
                        sapErrorMessage,
                        Entity.prNumber,
                        serializedPayloadSAP
                    );

                    var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {Entity.prNumber} Rejection By SAP Notification",
                                null, Entity.prNumber, null, null,
                                null, null, null, sapErrorMessage,
                                null, null, null, null);

                }
                else if (CreatePRSAP.DataAPI.messageType == "S")
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Approved', PrNumberSAP = @p0, LastApprovalDate = @p2, PayloadSAP = @p3 WHERE PrNumber = @p1",
                        CreatePRSAP.DataAPI.prNumber,
                        Entity.prNumber,
                        DateTime.Now,
                        serializedPayloadSAP
                    );

                    decimal quantitySum = itemDataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                    var Email = EmailServicesPR.EmailSenderPR(headerData.Email, "completed", $"e-PR Request No #{Entity.prNumber} is Completed",
                            null, Entity.prNumber, headerData.RequestName, headerData.PRPurpose,
                            itemDataList[0].DescriptionItem, quantitySum.ToString(), headerData.TotalAmount, null,
                            CreatePRSAP.DataAPI.prNumber, headerData.TotalLine, itemDataList[0].UOM, headerData.PlantID);

                }

                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Resend successfully.",
                    DataAPI = null,
                    Payload = null,
                };

            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public GeneralResponsesHelperAPI GetResendPRtoSAP(string prNumber)
        {
            var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumberSAP IS NULL AND PrNumber = @p0", prNumber).FirstOrDefault();

            if (headerData == null)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Data Header not found or already has PrNumberSAP.",
                    DataAPI = null,
                    Payload = null
                };
            }

            if (headerData != null)
            {
                var DataList = this.Database.SqlQuery<PRItemDTO>("SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();
                var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
                var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();
                if (itemDataList == null || !itemDataList.Any())
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 200,
                        Reason = "Data detail not found",
                        DataAPI = null,
                        Payload = null
                    };
                }

                var PayloadSAP = new PayloadPR()
                {
                    prNumber = headerData?.PrNumber ?? "",
                    headerNote = headerData?.HeaderNote ?? "",
                    prType = headerData?.PrType ?? "",
                    items = itemDataList.Select((itemData, Index) => new NewPRItem()
                    {
                        itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                        accountAssignment = itemData.AccountAssignment ?? "",
                        itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                        material = itemData.MaterialNumber ?? "",
                        qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                        grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                        shortText = itemData.ShortText ?? "",
                        unitOfMeasure = itemData.UOM ?? "",
                        currency = itemData.Currency ?? "",
                        deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                        materialGroup = itemData.MaterialGroup ?? "",
                        plant = headerData.PlantID ?? "",
                        purchasingGroup = "SCI", //itemData.PurchasingGroup ?? "",
                        purchasingOrganization = itemData.PurchasingOrganization ?? "",
                        requestedBy = headerData.EURequestName ?? headerData.RequestName,
                        trackingNumber = itemData.RTN ?? "",
                        vendorMaterialNumber = "",
                        itemText = itemData.ItemText ?? "",
                        itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                        SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                        fixedVendor = itemData.SourceOfSupply ?? "",
                        infoRec = itemData.PIR ?? "",
                        address = itemData.ADDRNUMBER ?? "",
                        multiAccAssmnt = itemData.ItemCategory == "0" ? (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                        deleteIndicator = "",
                        items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                    }).ToList(),
                    services = serviceDataList.Select(itemData => new NewPRService()
                    {
                        ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                        serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                        serviceNo = itemData.ServiceNumber ?? "",
                        //SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                        quantity = itemData.Quantity.Replace(",", "") ?? "",
                        grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                        multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                        servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                    }).ToList(),
                };

                var CreatePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
                var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

                if (CreatePRSAP == null || CreatePRSAP.DataAPI == null)
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = 'Cannot Connect to SAP', PayloadSAP = @p1 WHERE PrNumber = @p0",
                        prNumber,
                        serializedPayloadSAP
                    );

                    var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {prNumber} Rejection By SAP Notification",
                                null, prNumber, null, null,
                                null, null, null, "cannot connect to SAP",
                                null, null, null, null);
                }

                else if (CreatePRSAP.DataAPI.messageType == "E")
                {
                    string sapErrorMessage = CreatePRSAP.DataAPI.messageText;

                    if (string.IsNullOrEmpty(sapErrorMessage))
                    {
                        sapErrorMessage = "Message Text SAP is null";
                    }

                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = @p0, PayloadSAP = @p2 WHERE PrNumber = @p1",
                        sapErrorMessage,
                        prNumber,
                        serializedPayloadSAP
                    );

                    var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {prNumber} Rejection By SAP Notification",
                                null, prNumber, null, null,
                                null, null, null, sapErrorMessage,
                                null, null, null, null);

                }
                else if (CreatePRSAP.DataAPI.messageType == "S")
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Approved', PrNumberSAP = @p0, LastApprovalDate = @p2, PayloadSAP = @p3 WHERE PrNumber = @p1",
                        CreatePRSAP.DataAPI.prNumber,
                        prNumber,
                        DateTime.Now,
                        serializedPayloadSAP
                    );

                    decimal quantitySum = itemDataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                    var Email = EmailServicesPR.EmailSenderPR(headerData.Email, "completed", $"e-PR Request No #{prNumber} is Completed",
                            null, prNumber, headerData.RequestName, headerData.PRPurpose,
                            itemDataList[0].DescriptionItem, quantitySum.ToString(), headerData.TotalAmount, null,
                            CreatePRSAP.DataAPI.prNumber, headerData.TotalLine, itemDataList[0].UOM, headerData.PlantID);

                }

                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Resend successfully.",
                    DataAPI = null,
                    Payload = null,
                };
            }
            else
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Resend successfully, but already Have PrNumberSAP or Data not Found",
                    DataAPI = null,
                    Payload = null,
                };
            }


        }

        public GeneralResponsesHelperAPI ApprovePR(RequestPR Entity, string email)
        {
            try
            {
                var currentApproverLogs = this.Database.SqlQuery<PRApprovalLog>(
                    "SELECT * FROM [dbo].[PRApprovalLog] WHERE PRNumber = @p0 AND Email LIKE N'%' + @p1 + '%'",
                    Entity.prNumber,
                    email
                ).ToList();

                if (!currentApproverLogs.Any())
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 404,
                        Reason = "No matching approval log found!"
                    };
                }

                foreach (var approverLog in currentApproverLogs)
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRApprovalLog] SET StatusApproval = 'Approved', ApprovalDate = GETDATE() WHERE Id = @p0",
                        approverLog.Id
                    );
                }

                int maxStepApproval = currentApproverLogs.Max(log => log.StepApproval);

                var nextApproverLog = this.Database.SqlQuery<PRApprovalLog>(
                    "SELECT * FROM [dbo].[PRApprovalLog] WHERE PRNumber = @p0 AND StepApproval = @p1",
                    Entity.prNumber,
                    maxStepApproval + 1
                ).FirstOrDefault();

                if (nextApproverLog != null)
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRApprovalLog] SET StatusApproval = 'Waiting For Approval' WHERE Id = @p0",
                        nextApproverLog.Id
                    );

                    var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", Entity.prNumber).FirstOrDefault();
                    var itemDataList = this.Database.SqlQuery<PRItemDB>("SELECT * FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();

                    decimal quantitySum = itemDataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                    var Email = EmailServicesPR.EmailSenderPR(nextApproverLog.Email, "approval", $"e-PR# {Entity.prNumber} Need Your Approval",
                                null, Entity.prNumber, headerData.RequestName, headerData.PRPurpose,
                                headerData.PRDescription, quantitySum.ToString(), headerData.TotalAmount, null,
                                null, null, null, null);

                }
                else
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Approved' WHERE PrNumber = @p0",
                        Entity.prNumber
                    );

                    var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", Entity.prNumber).FirstOrDefault();
                    var DataList = this.Database.SqlQuery<PRItemDTO>("SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();
                    var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
                    var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();

                    var PayloadSAP = new PayloadPR()
                    {
                        prNumber = !string.IsNullOrEmpty(headerData.PrNumberSAP) ? headerData.PrNumberSAP : headerData.PrNumber,
                        headerNote = headerData.HeaderNote,
                        prType = headerData.PrType,
                        items = DataList.Select((itemData, Index) => new NewPRItem()
                        {
                            itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                            accountAssignment = itemData.AccountAssignment ?? "",
                            itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                            material = itemData.MaterialNumber ?? "",
                            qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                            grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                            shortText = itemData.ShortText ?? "",
                            unitOfMeasure = itemData.UOM ?? "",
                            currency = itemData.Currency ?? "",
                            deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                            materialGroup = itemData.MaterialGroup ?? "",
                            plant = headerData.PlantID ?? "",
                            purchasingGroup = "SCI", //itemData.PurchasingGroup ?? "",
                            purchasingOrganization = itemData.PurchasingOrganization ?? "",
                            requestedBy = headerData.EURequestName ?? headerData.RequestName,
                            trackingNumber = itemData.RTN ?? "",
                            vendorMaterialNumber = "",
                            itemText = itemData.ItemText ?? "",
                            itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                            SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                            fixedVendor = itemData.SourceOfSupply ?? "",
                            infoRec = itemData.PIR ?? "",
                            address = itemData.ADDRNUMBER ?? "",
                            multiAccAssmnt = itemData.ItemCategory == "0" ? (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                            deleteIndicator = itemData.IsDeleted == "true" ? "X" : "",
                            items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                        }).ToList(),
                        services = serviceDataList.Select(itemData => new NewPRService()
                        {
                            ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                            serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                            serviceNo = itemData.ServiceNumber ?? "",
                            //SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                            quantity = itemData.Quantity.Replace(",", "") ?? "",
                            grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                            multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                            servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                        }).ToList(),
                    };

                    var CreatePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
                    var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

                    if (CreatePRSAP == null || CreatePRSAP.DataAPI == null)
                    {
                        this.Database.ExecuteSqlCommand(
                            "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = 'Cannot Connect to SAP', PayloadSAP = @p1 WHERE PrNumber = @p0",
                            Entity.prNumber,
                            serializedPayloadSAP
                        );

                        var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {Entity.prNumber} Rejection By SAP Notification",
                                null, Entity.prNumber, null, null,
                                null, null, null, "cannot connect to SAP",
                                null, null, null, null);
                    }

                    else if (CreatePRSAP.DataAPI.messageType == "E")
                    {
                        string sapErrorMessage = CreatePRSAP.DataAPI.messageText;

                        if (string.IsNullOrEmpty(sapErrorMessage))
                        {
                            sapErrorMessage = "Message Text SAP is null";
                        }

                        this.Database.ExecuteSqlCommand(
                            "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = @p0, PayloadSAP = @p2 WHERE PrNumber = @p1",
                            sapErrorMessage,
                            Entity.prNumber,
                            serializedPayloadSAP
                        );

                        var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {Entity.prNumber} Rejection By SAP Notification",
                                null, Entity.prNumber, null, null,
                                null, null, null, sapErrorMessage,
                                null, null, null, null);
                    }
                    else if (CreatePRSAP.DataAPI.messageType == "S")
                    {
                        this.Database.ExecuteSqlCommand(
                            "UPDATE [dbo].[PRHeader] SET PrNumberSAP = @p0, LastApprovalDate = @p2, PayloadSAP = @p3 WHERE PrNumber = @p1",
                            CreatePRSAP.DataAPI.prNumber,
                            Entity.prNumber,
                            DateTime.Now,
                            serializedPayloadSAP
                        );

                        decimal quantitySum = DataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                        var Email = EmailServicesPR.EmailSenderPR(headerData.Email, "completed", $"e-PR Request No #{Entity.prNumber} is Completed",
                                null, Entity.prNumber, headerData.RequestName, headerData.PRPurpose,
                                DataList[0].DescriptionItem, quantitySum.ToString(), headerData.TotalAmount, null,
                                CreatePRSAP.DataAPI.prNumber, headerData.TotalLine, DataList[0].UOM, headerData.PlantID);

                    }
                }


                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Approved successfully Request: " + Entity.prNumber + " .",
                    DataAPI = null,
                    Payload = null,
                };

            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public GeneralResponsesHelperAPI ReminderApprovalPR_OLD(RequestPR Entity)
        {
            try
            {

                var currentApproverLog = this.Database.SqlQuery<PRApprovalLog>(
                    "SELECT * FROM [dbo].[PRApprovalLog] WHERE PRNumber = @p0 AND StatusApproval = 'Waiting For Approval'",
                    Entity.prNumber
                ).FirstOrDefault();

                var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", Entity.prNumber).FirstOrDefault();
                var itemDataList = this.Database.SqlQuery<PRItemDB>("SELECT * FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();

                decimal quantitySum = itemDataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                //currentApproverLog.Email
                var Email = EmailServicesPR.EmailSenderPR("ict.dev10@trakindo.co.id", "reminder_approval", $"e-PR# {Entity.prNumber} Need Your Approval (WEB)",
                            null, Entity.prNumber, headerData.RequestName, headerData.PRPurpose,
                            headerData.PRDescription, quantitySum.ToString(), headerData.TotalAmount, null,
                            null, null, null, null);

                return new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    //Reason = "Reminder approver successfully sent to: "+currentApproverLog.Email+" .",
                    Reason = "Reminder approver successfully sent Email",
                    DataAPI = null,
                    Payload = null,
                };

            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public GeneralResponsesHelperAPI RejectPR(RequestPR Entity, string emailPattern)
        {
            try
            {
                var prHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == Entity.prNumber);
                if (prHeader == null)
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 404,
                        Reason = "Request not found!"
                    };
                }
                prHeader.ApprovalStatus = "Rejected";
                this.SaveChanges();

                // Use raw SQL to update the PRApprovalLog
                string updateSQL = @"UPDATE [dbo].[PRApprovalLog]
                            SET StatusApproval = 'Rejected', 
                                RejectedNote = @p2, 
                                RejectedDate = GETDATE()
                            WHERE PRNumber = @p0 AND Email LIKE N'%' + @p1 + '%'";

                int affectedRows = this.Database.ExecuteSqlCommand(updateSQL, Entity.prNumber, emailPattern, Entity.rejectNote);

                var itemDataList = this.Database.SqlQuery<PRItemDB>("SELECT * FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", prHeader.Id).ToList();

                var Email = EmailServicesPR.EmailSenderPR(null, "rejected", $"e-PR# {Entity.prNumber} Rejection Notification",
                                null, Entity.prNumber, null, null,
                                itemDataList[0].DescriptionItem, null, null, Entity.rejectNote,
                                null, null, null, null);

                if (affectedRows == 0)
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 404,
                        Reason = "PRApprovalLog not found for given PRNumber and Email!"
                    };
                }

                // Save the changes to the PRHeader table
                this.SaveChanges();

                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Rejected Request: " + Entity.prNumber + " !",
                    DataAPI = null,
                    Payload = null,
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralResponsesHelperAPI DeletePR(RequestPR Entity, string emailPattern)
        {
            var prHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == Entity.prNumber);
            if (prHeader == null)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 404,
                    Reason = "Request not found!"
                };
            }
            prHeader.ApprovalStatus = "Deleted";
            this.SaveChanges();

            string updateSQL = @"UPDATE [dbo].[PRApprovalLog]
                                SET StatusApproval = 'Deleted',
                                    ApprovalDate = GETDATE()
                                WHERE ID = (
                                    SELECT MAX(ID) 
                                    FROM [dbo].[PRApprovalLog]
                                    WHERE PRNumber = @p0 AND Email = @p1
                                )";

            int affectedRows = this.Database.ExecuteSqlCommand(updateSQL, Entity.prNumber, emailPattern);

            var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", Entity.prNumber).FirstOrDefault();
            var DataList = this.Database.SqlQuery<PRItemDTO>("SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();
            var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
            var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();

            var PayloadSAP = new PayloadPR()
            {
                prNumber = headerData.PrNumberSAP,
                headerNote = headerData.HeaderNote,
                prType = headerData.PrType,
                items = DataList.Select((itemData, Index) => new NewPRItem()
                {
                    itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                    accountAssignment = itemData.AccountAssignment ?? "",
                    itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                    material = itemData.MaterialNumber ?? "",
                    qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                    grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                    shortText = itemData.ShortText ?? "",
                    unitOfMeasure = itemData.UOM ?? "",
                    currency = itemData.Currency ?? "",
                    deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                    materialGroup = itemData.MaterialGroup ?? "",
                    plant = headerData.PlantID ?? "",
                    purchasingGroup = "SCI",
                    purchasingOrganization = itemData.PurchasingOrganization ?? "",
                    requestedBy = headerData.EURequestName ?? headerData.RequestName,
                    trackingNumber = itemData.RTN ?? "",
                    vendorMaterialNumber = "",
                    itemText = itemData.ItemText ?? "",
                    itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                    SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                    fixedVendor = itemData.SourceOfSupply ?? "",
                    infoRec = itemData.PIR ?? "",
                    address = itemData.ADDRNUMBER ?? "",
                    multiAccAssmnt = itemData.ItemCategory == "0" ? (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                    deleteIndicator = "X",
                    items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                }).ToList(),
                services = serviceDataList.Select(itemData => new NewPRService()
                {
                    ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                    serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                    serviceNo = itemData.ServiceNumber ?? "",
                    //SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                    quantity = itemData.Quantity.Replace(",", "") ?? "",
                    grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                    multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                    servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                }).ToList(),
            };

            var DeletePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
            var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

            this.Database.ExecuteSqlCommand(
                "UPDATE [dbo].[PRHeader] SET PayloadSAP = @p1 WHERE PrNumber = @p0",
                Entity.prNumber,
                serializedPayloadSAP
            );

            var Email = EmailServicesPR.EmailSenderPR(null, "deletion_requestor", $"e-PR# {Entity.prNumber} Delete Notification",
                            null, Entity.prNumber, null, null,
                            null, null, null, null,
                            null, null, null, null);

            if (affectedRows == 0)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 404,
                    Reason = "PRApprovalLog not found for given PRNumber and Email!"
                };
            }

            this.SaveChanges();

            var Return = new GeneralResponsesHelperAPI()
            {
                Code = 200,
                Reason = "Deletion Request: " + Entity.prNumber + " !",
                DataAPI = null,
                Payload = null,
            };
            return Return;
        }

        public GeneralResponsesHelperAPI RejectDeletePR(RequestPR Entity, string emailPattern)
        {
            try
            {
                var prHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == Entity.prNumber);
                if (prHeader == null)
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 404,
                        Reason = "Request not found!"
                    };
                }
                prHeader.ApprovalStatus = "Rejected Deletion";
                this.SaveChanges();

                string updateSQL = @"UPDATE [dbo].[PRApprovalLog]
                                    SET StatusApproval = 'Rejected Deletion',
                                        ApprovalDate = GETDATE()
                                    WHERE ID = (
                                        SELECT MAX(ID) 
                                        FROM [dbo].[PRApprovalLog]
                                        WHERE PRNumber = @p0 AND Email LIKE N'%' + @p1 + '%'
                                    )
                                    '";

                int affectedRows = this.Database.ExecuteSqlCommand(updateSQL, Entity.prNumber, emailPattern, Entity.rejectNote);

                var itemDataList = this.Database.SqlQuery<PRItemDB>("SELECT * FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", prHeader.Id).ToList();

                var Email = EmailServicesPR.EmailSenderPR(null, "rejected_deletion", $"e-PR# {Entity.prNumber} Rejected Deletion Notification",
                                null, Entity.prNumber, null, null,
                                itemDataList[0].DescriptionItem, null, null, Entity.rejectNote,
                                null, null, null, null);

                if (affectedRows == 0)
                {
                    return new GeneralResponsesHelperAPI()
                    {
                        Code = 404,
                        Reason = "PRApprovalLog not found for given PRNumber and Email!"
                    };
                }

                // Save the changes to the PRHeader table
                this.SaveChanges();

                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Rejected Request: " + Entity.prNumber + " !",
                    DataAPI = null,
                    Payload = null,
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public async Task<GeneralResponsesHelperAPI> SoftDeletePRRequest(string PrNumber, string User)
        {
            try
            {
                var Data = PRHeaders.Where(es => es.PrNumber == PrNumber).FirstOrDefault();
                #region For Status Approved when PR deletion
                if (Data.ApprovalStatus != "Save as Draft")
                {
                    #region past
                    //string sqlQuery = @"
                    //SELECT
                    //    [EmployeeMaster].Employee_Name,
                    //    [EmployeeMaster].Employee_Vendor,
                    //    [EmployeeMaster].Email,
                    //    [EmployeeMaster].[Level]
                    //FROM
                    //    [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                    //WHERE
                    //    [EmployeeMaster].Employee_Id= (
                    //    SELECT
                    //        Superior_ID 
                    //    FROM
                    //        [Proc_PR_MM_SM].[dbo].[EmployeeMaster] 
                    //WHERE
                    //    Email = @employeeEmailRequestor )
                    //";

                    //var employeeIdRequestorParameter = new SqlParameter("employeeEmailRequestor", Data.Email);
                    //var results = this.Database.SqlQuery<ApprovalHierarchyDTO>(sqlQuery, employeeIdRequestorParameter).ToList();

                    //int stepCounter = 1;
                    //string emailForStepOne = null;
                    //foreach (var result in results)
                    //{
                    //    if (stepCounter == 1)
                    //    {
                    //        emailForStepOne = result.Email;
                    //    }

                    //    var logEntry = new PRApprovalLog
                    //    {
                    //        PRNumber = PrNumber,
                    //        Email = result.Email,
                    //        Employee_Vendor = result.Employee_Vendor,
                    //        Employee_Name = result.Employee_Name,
                    //        StatusApproval = stepCounter == 1 ? "Waiting For Deletion" : null,
                    //        StepApproval = stepCounter
                    //    };

                    //    this.PRApprovalLogs.Add(logEntry);
                    //    stepCounter++;
                    //}
                    //this.SaveChanges();

                    //var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", PrNumber).FirstOrDefault();
                    //var itemDataList = this.Database.SqlQuery<PRItemDB>("SELECT * FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();

                    //var Email = EmailServicesPR.EmailSenderPR(null, "deletion_approval", $"e-PR# {PrNumber} Deletion Notification",
                    //                null, PrNumber, null, null,
                    //                itemDataList[0].DescriptionItem, null, null, null,
                    //                null, null, null, null);
                    #endregion
                    #region Centralized Approval
                    // Centralized/CreateTask               
                    using (var httpClient = new HttpClient())
                    using (var form = new MultipartFormDataContent())
                    {
                        #region Prepare Payload Data
                        var payload = this.Database.SqlQuery<PRCentralizedRequest>($"select * from PRHeader where PrNumber = {PrNumber}").FirstOrDefault();

                        var requestor = this.PREmployeeMaster.FirstOrDefault(e => e.Email == payload.Email);
                        var requestor_enduser = FindEndUser(payload.EUSNEmployee);
                        var endUserXupj = string.IsNullOrEmpty(payload.EUSNEmployee) ? null : requestor_enduser?.Employee_Xupj;

                        var updatedPrItems = this.Database.SqlQuery<PRCentralizedPRItem>($@"
                    select 
	                    ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(CostCenterDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY CostCenterDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as CostCenter,
                        ( SELECT ISNULL(
                            STUFF(
                                    (
                                        SELECT '; ' + ISNULL(GLAccountDist,'') FROM PRItemDist
                                        WHERE PRItemId = [PRItem].Id GROUP BY GLAccountDist FOR XML PATH('') 
                                    ), 1, 1, ''
                                )
                        , '') ) as GLAccount,
	                    CAST(IIF(ServiceNumber is null, 1, 0) as bit) as IsMaterial,
	                    CAST(IIF(MaterialNumber is null, 1, 0) as bit) as IsService,
                        *
                    from PRItem 
                    where PRHeaderId = {payload.Id}").ToList();

                        updatedPrItems.ForEach(item =>
                        {
                            item.ItemDist = this.Database.SqlQuery<PRCentralizedItemDist>($"select * from PRItemDist where PRItemId = {item.Id}").ToList();
                        });

                        #region convert usd
                        decimal conversionRate = 0;
                        string _kurs_usd = "0";
                        string conversionQuery;

                        conversionQuery = "SELECT TOP 1 [UKURS] FROM [Proc_PR_MM_SM].[dbo].[TCURR] WHERE [FCURR] = 'USD' AND [TCURR] = 'IDR' AND [KURST] = 'M' ORDER BY CONVERT(DATE, [GDATU], 104) DESC";

                        var conversionRateResult = this.Database.SqlQuery<double>(conversionQuery).FirstOrDefault();
                        if (conversionRateResult != 0)
                        {
                            conversionRate = (decimal)conversionRateResult;
                            if (conversionRate < 100)
                            {
                                conversionRate *= 1000;
                            }
                            _kurs_usd = conversionRateResult.ToString() ?? "0";
                        }
                        decimal getFinalTotalAmountUSD = payload.Items
                           .Where(item => !string.Equals(item.IsDeleted, "true", StringComparison.OrdinalIgnoreCase))
                           .Sum(item =>
                           {
                               decimal itemTotalPrice = decimal.Parse(item.TotalPrice.Replace(",", "").Replace(".00", ""));
                               if (item.Currency == "IDR" && conversionRate != 0)
                               {
                                   itemTotalPrice /= conversionRate; // Convert IDR to USD
                                   itemTotalPrice = Math.Ceiling(itemTotalPrice);
                               }
                               return itemTotalPrice;
                           });
                        #endregion


                        payload.Items = updatedPrItems;
                        payload.__PARAM__ = new PRCentralizedRequestParam
                        {
                            PurchasingGroup = updatedPrItems.FirstOrDefault().PurchasingGroup,
                            TotalAmount = getFinalTotalAmountUSD.ToString() ?? "0"
                            ,
                            ConversionRate = _kurs_usd
                            ,
                            EndUser = endUserXupj ?? requestor.Employee_Xupj
                        };

                        CentralizedValidateRequest(payload);

                        var appId = System.Configuration.ConfigurationManager.AppSettings["Centralized_EPR_AppId"].ToString();
                        var docNumber = payload.PrNumber;
                        var requestorXupj = requestor.Employee_Xupj;
                        var fieldData = JsonConvert.SerializeObject(payload);
                        var action = "deletion";
                        var comment = "Deletion";
                        var deviceSource = "Web";
                        #endregion

                        #region Prepare HTTP Request
                        form.Add(new StringContent(appId), "AppId");
                        form.Add(new StringContent(docNumber), "DocumentNumber");
                        form.Add(new StringContent(requestorXupj), "Requestor");
                        form.Add(new StringContent(fieldData, Encoding.UTF8, "application/json"), "FieldData");
                        form.Add(new StringContent(action), "Action");
                        form.Add(new StringContent(comment), "Comment");
                        form.Add(new StringContent(deviceSource), "DeviceSource");

                        var centralizedEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_Endpoint"].ToString();
                        var bearerToken = "DEV.MODE"; //for dev;
                        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
                        #endregion

                        #region Send Request to Centralized API
                        try
                        {
                            var response = await httpClient.PostAsync($"{centralizedEndpoint}/api/MyRequest", form);
                            var responseBody = await response.Content.ReadAsStringAsync();
                        }
                        catch (Exception e)
                        {
                            //throw new Exception("Failed to create request", e);

                            var Return = new GeneralResponsesHelperAPI()
                            {
                                Code = 500,
                                Reason = "Failed to Centralized! Message: " + e.Message + " " + e.InnerException,
                                DataAPI = null,
                                Payload = null,
                            };

                            return Return;

                        }
                        #endregion
                    }
                    #endregion
                }
                #endregion
                if (Data == null)
                {
                    //var Return = new GeneralContent()
                    //{
                    //    Error = true,
                    //    Message = "Data Not Found"
                    //};
                    //return Return;

                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = 500,
                        Reason = "Data Not Found!",
                        DataAPI = null,
                        Payload = null,
                    };
                    return Return;
                }
                else
                {
                    // Data.ModifiedBy = User;
                    // Data.ModifiedDate = DateTime.Now;
                    // Data.IsDeleted = true;
                    // Entry(Data).State = EntityState.Modified;
                    if (Data.ApprovalStatus != "Save as Draft")
                    {
                        Data.ApprovalStatus = "Waiting Approval (Deletion)";
                        SaveChanges();
                    }
                    else
                    {
                        Data.ApprovalStatus = "Deleted";
                        this.SaveChanges();
                    }
                    //var Return = new GeneralContent()
                    //{
                    //    Error = false,
                    //    Message = "OK"
                    //};

                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = 200,
                        Reason = "OK",
                        DataAPI = null,
                        Payload = null,
                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException,
                    DataAPI = null,
                    Payload = null,
                };
                return Return;

            }
        }

        public GeneralResponsesHelperAPI ImportExcelToDatabase(DataRow prHeaderRow, DataTable prItemsTable, DataTable pRCostCenterAndGLAccountTable, string employeeName, string employeeEmail, string RequestNumber)
        {
            try
            {
                var existingPrHeader = this.PRHeaders.FirstOrDefault(pr => pr.PrNumber == RequestNumber);
                var prHeader = new PRHeaderDB
                {
                    PrNumber = RequestNumber,
                    HeaderNote = prHeaderRow["PR_Description*"].ToString(),
                    PrType = prHeaderRow["PR_Type*"].ToString(),
                    PrNumberSAP = null,
                    CustomerDataActivity = "Standard",
                    PlantID = prHeaderRow["PlantID*"].ToString(),
                    IFRS16ContractNumber = "",
                    PRDescription = prHeaderRow["PR_Description*"].ToString(),
                    PRPurpose = prHeaderRow["PR_Purpose"].ToString(),
                    DeliveryAddress = prHeaderRow["DeliveryAddress*"].ToString(),
                    TotalLine = "",
                    RequestDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")),
                    SNEmployee = "",
                    RequestName = employeeName,
                    Email = employeeEmail,
                    DepartementBranch = "",
                    BusinessArea = "",
                    NoteForInternal = "",
                    NoteForVendor = "",
                    UploadedFilename = "",
                    ApprovalStatus = "Save as Draft",
                    EUSNEmployee = "",
                    EURequestName = employeeName,
                    EUEmail = employeeEmail,
                    EUDepartementBranch = "",
                    EUBusinessArea = "",
                    GLAccount = "",
                };
                if (existingPrHeader == null)
                {
                    this.PRHeaders.Add(prHeader);
                    this.SaveChanges();

                    decimal totalAmount = 0;

                    int itemSerialNo = 1;
                    decimal quantity = 0;
                    decimal quantity_sum = 0;
                    decimal unitPrice = 0;
                    decimal totalPrice = 0;
                    string GLHeader = "";

                    foreach (DataRow row in prItemsTable.Rows)
                    {
                        foreach (DataRow row_second in pRCostCenterAndGLAccountTable.Rows)
                        {
                            if (row["ItemLine*"].ToString() == row_second["ItemLine*"].ToString())
                            {
                                // quantity_sum += decimal.Parse(row_second["Quantity*"].ToString());
                                quantity_sum += decimal.Parse(row_second["Quantity*"].ToString(), CultureInfo.InvariantCulture);
                            }
                        }
                        // quantity = decimal.Parse(quantity_sum.ToString());
                        // unitPrice = decimal.Parse(row["GrossPrice*"].ToString());
                        // totalPrice = quantity * unitPrice;
                        quantity = decimal.Parse(quantity_sum.ToString(CultureInfo.InvariantCulture));
                        unitPrice = decimal.Parse(row["GrossPrice*"].ToString(), CultureInfo.InvariantCulture);
                        totalPrice = quantity * unitPrice;

                        DateTime deliveryDate = Convert.ToDateTime(row["DeliveryDate*"]);
                        string formattedDate = deliveryDate.ToString("yyyyMMdd");

                        var prItem = new PRItemDB
                        {
                            PRHeaderId = prHeader.Id,
                            AccountAssignment = row["AccountAssignment*"].ToString(),
                            ItemCategory = row["ItemCategory*"].ToString(),
                            PurchasingGroup = prHeaderRow["PurchasingGroup*"].ToString(),
                            PurchasingOrganization = row["PurchasingOrganization*"].ToString(),
                            MaterialNumber = row["MaterialNumber*"].ToString(),
                            UOM = row["UOM*"].ToString(),
                            ShortText = row["ShortText*"].ToString(),
                            RTN = row["RTN*"].ToString(),
                            ActivityUnit = row["ItemCategory*"].ToString() == "D" ? "AU" : "",
                            DescriptionItem = row["ShortText*"].ToString(),
                            ValuationClass = row["ValuationClass*"].ToString(),
                            MaterialGroup = row["MaterialGroup*"].ToString(),
                            ServiceNumber = row["ServiceNumber*"].ToString(),
                            SourceOfSupply = row["SourceOfSupply"].ToString(),
                            DeliveryDate = DateTime.ParseExact(formattedDate, "yyyyMMdd", CultureInfo.InvariantCulture),
                            Currency = row["Currency*"].ToString(),
                            UnitPrice = unitPrice.ToString(),
                            Quantity = quantity.ToString("0.##", CultureInfo.InvariantCulture),
                            TotalPrice = totalPrice.ToString(CultureInfo.InvariantCulture),
                            ADDRNUMBER = row["ADDRNUMBER"].ToString(),
                            ItemText = row["ItemText*"].ToString(),
                            //ItemNote = row["ItemNote*"].ToString(), // Tambahan Desfara
                            PIR = row["PurcInfoRecord"].ToString(),
                            SCTenderCode = row["SCTenderCode"].ToString(), // Tambah Tender Code
                        };
                        totalAmount += totalPrice;
                        this.PRItems.Add(prItem);
                        this.SaveChanges();

                        foreach (DataRow row_second in pRCostCenterAndGLAccountTable.Rows)
                        {
                            if (row["ItemLine*"].ToString() != row_second["ItemLine*"].ToString())
                            {
                                quantity_sum = 0;
                            }
                        }

                        foreach (DataRow row_second in pRCostCenterAndGLAccountTable.Rows)
                        {
                            GLHeader = row_second["GLAccount*"].ToString();
                            if (row["ItemLine*"].ToString() == row_second["ItemLine*"].ToString())
                            {
                                var prItemDist = new PRItemDistDB
                                {
                                    PRItemId = prItem.Id,
                                    ItemNo = row_second["ItemLine*"].ToString(),
                                    ItemLine = row_second["ItemLine*"].ToString(),
                                    ItemSerialNo = itemSerialNo.ToString(),
                                    GLAccountDist = row_second["GLAccount*"].ToString(),
                                    CostCenterDist = row_second["CostCenter*"].ToString(),
                                    //ProfitCenter = row_second["ProfitCenter"].ToString(),
                                    //BusinessArea = row_second["BusinessArea"].ToString(),
                                    //COArea = row_second["COArea"].ToString(),
                                    OrderDist = row_second["OrderIO"].ToString(),
                                    WBSDist = row_second["WBS"].ToString(),
                                    // QtyDist = int.Parse(row_second["Quantity*"].ToString()),
                                    QtyDist = (double)decimal.Parse(row_second["Quantity*"].ToString(), CultureInfo.InvariantCulture),
                                    FlagType = row_second["FlagType*"].ToString(),
                                };
                                itemSerialNo++;
                                this.PRItemsDist.Add(prItemDist);
                                this.SaveChanges();
                            }
                            if (row["ItemLine*"].ToString() != row_second["ItemLine*"].ToString())
                            {
                                itemSerialNo = 1;
                            }

                        }
                    }
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET TotalAmount = @p0, GLAccount = @p1 WHERE Id = @p2",
                        totalAmount,
                        GLHeader,
                        prHeader.Id
                    );
                }
                else
                {
                    existingPrHeader.ApprovalStatus = "Save as Draft";
                    this.SaveChanges();
                }

                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 200,
                    Reason = "Success Create Request: " + RequestNumber + " !",
                    DataAPI = null,
                    Payload = null,
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"

                };
                return Return;
            }
        }

        // Method to get ItemDistribution data by itemNo
        private List<ItemDistribution> GetItemDistributionsByPRItemId(string PRItemId, string GLAccount)
        {
            var Id = Int32.Parse(PRItemId);
            string sqlQuery = @"
                SELECT *
                FROM PRItemDist 
                WHERE PRItemId = @PRItemId";

            var itemDist = this.Database.SqlQuery<PRItemDistData>(
                sqlQuery,
                new SqlParameter("PRItemId", Id)
            ).ToList();

            var itemDistributions = itemDist.Select(x => new ItemDistribution
            {
                itmNo = x.ItemNo.ToString().PadLeft(2, '0'),
                serialNoItem = x.ItemSerialNo.ToString().PadLeft(2, '0'),
                qtyDivItem = x.FlagType == "material" ? (x.QtyDist.ToString().Replace(",", "") ?? "") : "",
                glAccountDist = x.GLAccountDist ?? GLAccount,
                costCenterDist = x.CostCenterDist,
                profitCenter = x.ProfitCenter,
                businessArea = x.BusinessArea,
                coArea = x.COArea,
                orderDist = x.OrderDist ?? "",
                wbsElementDist = x.WBSDist ?? ""
            }).ToList();

            return itemDistributions;
        }

        // Method to get ServiceDistribution data by itemNo
        private List<ServicesDistribution> GetServiceDistributionsByPRItemId(string PRItemId)
        {
            string sqlQuery = @"
                SELECT *
                FROM PRItemDist 
                WHERE PRItemId = @PRItemId 
                    AND FlagType = 'service' ";

            var serviceDist = this.Database.SqlQuery<PRItemDistData>(
                sqlQuery,
                new SqlParameter("PRItemId", PRItemId)
            ).ToList();

            var serviceDistributions = serviceDist.Select(x => new ServicesDistribution
            {
                servItemNo = x.ItemNo.ToString().PadLeft(2, '0'),
                servLine = x.ItemLine.ToString().PadLeft(2, '0'),
                serialNoServ = x.ItemSerialNo.ToString().PadLeft(2, '0'),
                qtyDivServ = x.QtyDist.ToString().Replace(",", "") ?? ""
            }).ToList();

            return serviceDistributions;
        }

        #region Centralized Integration Endpoint
        public GeneralResponsesHelperAPI CentralizedEndpoint(PRCentralizedEndpoint request)
        {
            try
            {
                if (request == null)
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Request is null."
                    };
                }



                string prNumber = request.docNo;
                string transactionStatus = request.transactionStatus;

                // Validate required parameters
                if (string.IsNullOrEmpty(prNumber))
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Document Number is required."
                    };
                }

                if (string.IsNullOrEmpty(transactionStatus))
                {
                    return new GeneralResponsesHelperAPI
                    {
                        Code = 400,
                        Reason = "Transaction Status is required."
                    };
                }



                // Only Approved or Rejected status
                if (transactionStatus == "Approved" || transactionStatus == "Rejected" || transactionStatus == "Deleted" || transactionStatus == "Revised") //update 09-02-2026
                {
                    this.Database.ExecuteSqlCommand(
                        "UPDATE [dbo].[PRHeader] SET ApprovalStatus = @p0 WHERE PrNumber = @p1",
                        transactionStatus,
                        prNumber
                    );

                    // If fully approved, post to SAP
                    if (transactionStatus == "Approved")
                    {
                        #region EPR SAP Integration
                        var headerData = this.Database.SqlQuery<PRHeaderDB>(
                            "SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0",
                            prNumber
                        ).FirstOrDefault();

                        var DataList = this.Database.SqlQuery<PRItemDTO>(
                            "SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0",
                            headerData.Id
                        ).ToList();

                        var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
                        var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();

                        var PayloadSAP = new PayloadPR()
                        {
                            prNumber = !string.IsNullOrEmpty(headerData.PrNumberSAP) ? headerData.PrNumberSAP : headerData.PrNumber,
                            headerNote = headerData.HeaderNote,
                            prType = headerData.PrType,
                            items = DataList.Select((itemData, Index) => new NewPRItem()
                            {
                                itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                                accountAssignment = itemData.AccountAssignment ?? "",
                                itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                                material = itemData.MaterialNumber ?? "",
                                qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                                grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                                shortText = itemData.ShortText ?? "",
                                unitOfMeasure = itemData.UOM ?? "",
                                currency = itemData.Currency ?? "",
                                deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                                materialGroup = itemData.MaterialGroup ?? "",
                                plant = headerData.PlantID ?? "",
                                purchasingGroup = "SCI", //itemData.PurchasingGroup ?? ""
                                purchasingOrganization = itemData.PurchasingOrganization ?? "",
                                requestedBy = headerData.EURequestName ?? headerData.RequestName,
                                trackingNumber = itemData.RTN ?? "",
                                vendorMaterialNumber = "",
                                itemText = itemData.ItemText ?? "",
                                itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                                SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                                fixedVendor = itemData.SourceOfSupply ?? "",
                                infoRec = itemData.PIR ?? "",
                                address = itemData.ADDRNUMBER ?? "",
                                multiAccAssmnt = itemData.ItemCategory == "0" ?
                                    (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                                deleteIndicator = itemData.IsDeleted == "true" ? "X" : "",
                                items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                            }).ToList(),
                            services = serviceDataList.Select(itemData => new NewPRService()
                            {
                                ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                                serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                                serviceNo = itemData.ServiceNumber ?? "",
                                quantity = itemData.Quantity.Replace(",", "") ?? "",
                                grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                                multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                                servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                            }).ToList(),
                        };

                        var CreatePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
                        var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);
                        if (CreatePRSAP == null || CreatePRSAP.DataAPI == null)

                        {

                            this.Database.ExecuteSqlCommand(
                                "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = 'Cannot Connect to SAP', PayloadSAP = @p1 WHERE PrNumber = @p0",
                                prNumber,
                                serializedPayloadSAP
                            );
                            transactionStatus = "Rejected By SAP";


                            var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {prNumber} Rejection By SAP Notification",
                                null, prNumber, null, null, null, null, null, "cannot connect to SAP",
                                null, null, null, null);
                        }
                        else if (CreatePRSAP.DataAPI.messageType == "E")
                        {
                            string sapErrorMessage = CreatePRSAP.DataAPI.messageText;

                            if (string.IsNullOrEmpty(sapErrorMessage))
                            {
                                sapErrorMessage = "Message Text SAP is null";
                            }

                            this.Database.ExecuteSqlCommand(
                                "UPDATE [dbo].[PRHeader] SET ApprovalStatus = 'Rejected By SAP', SAPError = @p0, PayloadSAP = @p2 WHERE PrNumber = @p1",
                                sapErrorMessage,
                                prNumber,
                                serializedPayloadSAP
                            );
                            transactionStatus = "Rejected By SAP";

                            var Email = EmailServicesPR.EmailSenderPR(null, "rejected_by_sap", $"e-PR# {prNumber} Rejection By SAP Notification",
                                null, prNumber, null, null, null, null, null, sapErrorMessage,
                                null, null, null, null);
                        }
                        else if (CreatePRSAP.DataAPI.messageType == "S")
                        {
                            this.Database.ExecuteSqlCommand(
                                "UPDATE [dbo].[PRHeader] SET PrNumberSAP = @p0, LastApprovalDate = @p2, PayloadSAP = @p3 WHERE PrNumber = @p1",
                                CreatePRSAP.DataAPI.prNumber,
                                prNumber,
                                DateTime.Now,
                                serializedPayloadSAP
                            );

                            decimal quantitySum = DataList.Sum(item => decimal.Parse(item.Quantity.Replace(",", "")));

                            var Email = EmailServicesPR.EmailSenderPR(headerData.Email, "completed", $"e-PR Request No #{prNumber} is Completed",
                                null, prNumber, headerData.RequestName, headerData.PRPurpose,
                                DataList[0].DescriptionItem, quantitySum.ToString(), headerData.TotalAmount, null,
                                CreatePRSAP.DataAPI.prNumber, headerData.TotalLine, DataList[0].UOM, headerData.PlantID);
                        }
                        #endregion
                    }
                    else if (transactionStatus == "Deleted")
                    {
                        //Rejected Deletion
                        transactionStatus = "Deleted";
                        #region SAP
                        var headerData = this.Database.SqlQuery<PRHeaderDB>("SELECT * FROM [dbo].[PRHeader] WHERE PrNumber = @p0", prNumber).FirstOrDefault();
                        var DataList = this.Database.SqlQuery<PRItemDTO>("SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS Line FROM [dbo].[PRItem] WHERE PRHeaderId = @p0", headerData.Id).ToList();
                        var itemDataList = DataList.Where(x => x.ItemCategory.Contains('0')).ToList();
                        var serviceDataList = DataList.Where(x => x.ItemCategory.Contains('D')).ToList();

                        var PayloadSAP = new PayloadPR()
                        {
                            prNumber = headerData.PrNumberSAP,
                            headerNote = headerData.HeaderNote,
                            prType = headerData.PrType,
                            items = DataList.Select((itemData, Index) => new NewPRItem()
                            {
                                itemNo = itemData.Line.ToString().PadLeft(2, '0'),
                                accountAssignment = itemData.AccountAssignment ?? "",
                                itemCategory = itemData.ItemCategory == "0" ? "" : itemData.ItemCategory,
                                material = itemData.MaterialNumber ?? "",
                                qtyItem = itemData.Quantity.Replace(",", "") ?? "",
                                grossPriceItem = itemData.UnitPrice.Replace(",", "") ?? "",
                                shortText = itemData.ShortText ?? "",
                                unitOfMeasure = itemData.UOM ?? "",
                                currency = itemData.Currency ?? "",
                                deliveryDate = itemData.DeliveryDate?.ToString("yyyyMMdd") ?? "",
                                materialGroup = itemData.MaterialGroup ?? "",
                                plant = headerData.PlantID ?? "",
                                purchasingGroup = "SCI",
                                purchasingOrganization = itemData.PurchasingOrganization ?? "",
                                requestedBy = headerData.EURequestName ?? headerData.RequestName,
                                trackingNumber = itemData.RTN ?? "",
                                vendorMaterialNumber = "",
                                itemText = itemData.ItemText ?? "",
                                itemNote = itemData.ItemNote ?? "", // Tambahan Desfara
                                fixedVendor = itemData.SourceOfSupply ?? "",
                                infoRec = itemData.PIR ?? "",
                                address = itemData.ADDRNUMBER ?? "",
                                multiAccAssmnt = itemData.ItemCategory == "0" ? (GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount).Count > 1 ? "X" : "") : "",
                                deleteIndicator = "X",
                                items_distribution = GetItemDistributionsByPRItemId(itemData.Id.ToString(), headerData.GLAccount)
                            }).ToList(),
                            services = serviceDataList.Select(itemData => new NewPRService()
                            {
                                ServiceItemNo = itemData.Line.ToString().PadLeft(2, '0'),
                                serviceLine = itemData.Line.ToString().PadLeft(2, '0'),
                                serviceNo = itemData.ServiceNumber ?? "",
                                //SCTenderCode = itemData.SCTenderCode ?? "", // Tambah Tender Code
                                quantity = itemData.Quantity.Replace(",", "") ?? "",
                                grossPrice = itemData.UnitPrice.Replace(",", "") ?? "",
                                multiService = GetServiceDistributionsByPRItemId(itemData.Id.ToString()).Count > 1 ? "X" : "",
                                servicesDistrib = GetServiceDistributionsByPRItemId(itemData.Id.ToString())
                            }).ToList(),
                        };

                        var DeletePRSAP = APIHelperPR.SAPConnectionPR(PayloadSAP);
                        var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);
                        this.Database.ExecuteSqlCommand(
                             "UPDATE [dbo].[PRHeader] SET PayloadSAP = @p1, ApprovalStatus= @p2 WHERE PrNumber = @p0",
                             prNumber,
                             serializedPayloadSAP,
                             transactionStatus
                         );


                        var Email = EmailServicesPR.EmailSenderPR(null, "deletion_requestor", $"e-PR# {prNumber} Delete Notification",
                                        null, prNumber, null, null,
                                        null, null, null, null,
                                        null, null, null, null);
                        #endregion


                    }
                }

                return new GeneralResponsesHelperAPI
                {
                    Code = 200,
                    Reason = $"PR {prNumber} successfully updated to {transactionStatus} status",
                    DataAPI = null,
                    Payload = null
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        void CentralizedValidateRequest(PRCentralizedRequest request)
        {
            var eprEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_EPR_Endpoint"].ToString();

            request.FileUrl = $"{eprEndpoint}/api/CentralizedFile?id={request.Id}";

            var prType = PRPurchaseRequestType.FirstOrDefault(e => e.Prefix == request.PrType);
            request.PrTypeText = prType.Prefix + " - " + prType.Descriptions;

            var plant = PRPlantID.AsQueryable().FirstOrDefault(x => x.WERKS == request.PlantID);
            request.PlantIDText = plant.WERKS + " - " + plant.NAME1;

            request.Items.ForEach(item =>
            {
                if (item.MaterialNumber != null) item.MaterialNumber = item.MaterialNumber.TrimStart(new Char[] { '0' });

                if (item.ServiceNumber != null) item.ServiceNumber = item.ServiceNumber.TrimStart(new Char[] { '0' });

                var prAccountAssignment = PRAccountAssignment.FirstOrDefault(e => e.Prefix == item.AccountAssignment);
                item.AccountAssignmentText = prAccountAssignment.Prefix + " - " + prAccountAssignment.Descriptions;

                var itemCategory = PRItemCategory.FirstOrDefault(e => e.Prefix == item.ItemCategory);
                item.ItemCategoryText = itemCategory.Descriptions;

                var purchasingOrg = PRPurchasingOrganization.FirstOrDefault(e => e.EKORG == item.PurchasingOrganization);
                item.PurchasingOrganizationText = purchasingOrg.EKORG + " - " + purchasingOrg.EKOTX;

                var uom = PRUOM.FirstOrDefault(e => e.MSEHI == item.UOM);
                if (uom != null)
                    item.UOMText = uom.MSEHI + " - " + uom.TEXT;

                if (item.PIR != null)
                {
                    var pir = PIR.FirstOrDefault(e => e.LIFNR == item.PIR);
                    if (pir != null)
                    { item.PIRText = pir.INFNR; }
                }

                if (item.ValuationClass != null)
                {
                    var valuationClass = PRValuationClass.FirstOrDefault(e => e.BKLAS == item.ValuationClass);
                    if (valuationClass != null)
                    { item.ValuationClassText = valuationClass.BKLAS + " - " + valuationClass.BKBEZ; }
                }

                item.ItemDist.ForEach(dist =>
                {
                    var costCenter = PRCostCenter.FirstOrDefault(e => e.KOSTL == dist.CostCenterDist);
                    if (costCenter != null)
                        dist.CostCenterDistText = costCenter.KOSTL + " - " + costCenter.ABTEI;

                    var glAccount = PRGLAccount.FirstOrDefault(e => e.KTOPL == "TUCA" && e.SAKNR == dist.GLAccountDist);
                    if (glAccount != null)
                        dist.GLAccountDistText = glAccount.SAKNR + " - " + glAccount.TXT50;
                });
            });
        }

        public async Task<GeneralResponsesHelperAPI> ReminderApprovalPR(RequestPR Entity)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {

                    using (var formData = new MultipartFormDataContent())
                    {
                        var centralizedEndpoint = System.Configuration.ConfigurationManager.AppSettings["Centralized_Endpoint"].ToString();
                        var appId = System.Configuration.ConfigurationManager.AppSettings["Centralized_EPR_AppId"].ToString();

                        var bearerToken = "DEV.MODE"; //for dev;
                        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                        formData.Add(new StringContent(appId), "appId");
                        formData.Add(new StringContent(Entity.prNumber ?? ""), "documentNumber");
                        formData.Add(new StringContent("reminder"), "typeNotification");

                        httpClient.DefaultRequestHeaders.Add("accept", "*/*");


                        var response = await httpClient.PostAsync($"{centralizedEndpoint}/api/ReminderEmail", formData);


                        if (response.IsSuccessStatusCode)
                        {
                            return new GeneralResponsesHelperAPI()
                            {
                                Code = 200,
                                Reason = "Reminder approver successfully sent Email",
                                DataAPI = null,
                                Payload = null,
                            };
                        }
                        else
                        {
                            return new GeneralResponsesHelperAPI()
                            {
                                Code = (int)response.StatusCode,
                                Reason = $"HTTP Error: {response.StatusCode} - {response.ReasonPhrase}",
                                DataAPI = null,
                                Payload = null,
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        public string CentralizedGetFileName(int prHeaderId)
        {
            var prheader = PRHeaders.FirstOrDefault(e => e.Id == prHeaderId);

            return prheader?.UploadedFilename;
        }
        #endregion
    }
}
