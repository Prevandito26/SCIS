using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.IW
{
    [Table("dbo.Document")]
    public partial class Document
    {
        [Key]
        public int DocumentID { get; set; }
        public string UserId { get; set; }
        [StringLength(50)]
        public string DocumentNumber { get; set; }
        [StringLength(50)]
        public string TransactionType { get; set; } = "Service";
        [StringLength(50)]
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        [StringLength(50)]
        public string ContractNumber { get; set; }
        public string GLAccountld { get; set; }
        public string CostCenterld { get; set; }
        public string IONumberId { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalAmountTax { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
        [StringLength(200)]
        public string FakturPajakNumber { get; set; }
        public string CompanyName { get; set; }
        public int? TypeSendHardCopy { get; set; }
        public string RecipientName { get; set; }
        public string AWBNumber { get; set; }
        public string ExpeditionService { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string CourierName { get; set; }
        public string Description { get; set; }
        [ForeignKey("Batches")]
        public int? BatchId { get; set; }
        public string ClearingNumber { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? TotalAmountBaseTax { get; set; }
        public DateTime? ClearingDate { get; set; }
        public  List<DocumentStatusHistory> DocumentStatusHistory { get; set; }
        public  List<PricingDetail> PricingDetail { get; set; }
        public  List<Files> Files { get; set; }
        public virtual Batches Batches { get; set; }
        public decimal? CurrentAmountUsd { get; set; }
        public decimal? CurrentTotalAmountTaxUsd { get; set; }
        public decimal? WhtTax { get; set; }
        public decimal? TotalAmountWhtTax { get; set; }
    }
}
