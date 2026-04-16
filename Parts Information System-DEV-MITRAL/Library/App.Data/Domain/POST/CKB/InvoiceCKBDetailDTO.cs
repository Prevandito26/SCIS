using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class InvoiceCKBDetailDTO {
        public long IdCIV { get; set; }
        public long InvId { get; set; }
        public string ShipmentNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public decimal? Cost { get; set; }
        public decimal? CostCKB { get; set; }
        public decimal? DiffAmount { get; set; }
        public decimal? GrossWeightbyVendor { get; set; }
        public decimal? ActualWeightCKB { get; set; }
        public decimal? DiffWeight { get; set; }
        public decimal? Rate { get; set; }
        public DateTime? RateValidFrom { get; set; }
        public DateTime? RateValidTo { get; set; }
        public string StatusApproval { get; set; }
        public string ServiceType { get; set; }
        public DateTime? PODDate { get; set; }
        public decimal? ChargeableWeight { get; set; }
        public string PoNumber { get; set; }
        public string ItemDescription { get; set; }
        public string PRNumber { get; set; }
        public string CostCenter { get; set; }
        public string GLAccount { get; set; }
        public string CKBInvoiceNumber { get; set; }
        public string FakturPajak { get; set; }
        public string ClearingNumber { get; set; }
        public DateTime? ClearingDate { get; set; }
        public decimal? AdditionalCharge { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public decimal? InvoiceAmountWHT { get; set; }
    }
}
