using App.Data.Domain.IW;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace App.Web.Models.InvoiceWarehouse
{
    public class DocumentViewModel
    {
        public int DocumentID { get; set; }
        public string UserId { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionType { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string ContractNumber { get; set; }
        public string GLAccountld { get; set; }
        public string CostCenterld { get; set; }
        public string IONumberId { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalAmountTax { get; set; }
        public int Status { get; set; }
        public string StatusDescription { get; set; }
        public string StatusDescriptionReport { get; set; }
        public string StatusDescriptionWarehousePIC { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public string FakturPajakNumber { get; set; }
        public string CompanyName { get; set; }
        public string Description { get; set; }
        public int? TypeSendHardCopy { get; set; }
        public string RecipientName { get; set; }
        public string AWBNumber { get; set; }
        public string ExpeditionService { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string CourierName { get; set; }
        public int BatchID { get; set; }
        public string ClearingNumber { get; set; }
        public DateTime? ClearingDate { get; set; }
        public decimal TaxValue { get; set; }
        public decimal? TotalAmountBaseTax { get; set; }
        public decimal? WhtTax { get; set; }
        public decimal? TotalAmountWhtTax { get; set; }
        public List<DocumentStatusHistoryViewModel> DocumentStatusHistory { get; set; }
        public List<PricingDetailViewModel> PricingDetail { get; set; }
        public List<FilesViewModel> Files { get; set; }

    }
}