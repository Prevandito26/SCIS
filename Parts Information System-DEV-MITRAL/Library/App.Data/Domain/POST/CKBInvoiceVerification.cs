using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {

    [Table("dbo.CKBInvoiceVerification")]
    public class CKBInvoiceVerification {
        public long Id { get; set; }
        public string ShipmentNumber { get; set; }
        public string DANumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CustomerReference { get; set; }
        public string Plant { get; set; }
        public string ServiceType { get; set; }
        public decimal Amount { get; set; }
        public string ReadyInvoice { get; set; }
        public decimal ChargeableWeight { get; set; }
        public string Currency { get; set; }
        public string ReceiveBy { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string Remarks { get; set; }
        public string DescOfGoods { get; set; }
        public string DAStatus { get; set; }
        public string InvoiceBatchNo { get; set; }
        public DateTime? InvoiceBatchDate { get; set; }
        public string ReviseNo { get; set; }
        public string Reason { get; set; }
        public string ReasonDescription { get; set; }
        public string DestinationDescription { get; set; }
        public DateTime? PupDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public DateTime? ETLDate { get; set; }
        public string CostCenter { get; set; }
        public string GLAccount { get; set; }
        public string Status { get; set; }
        public bool SentFTP { get; set; }
    }
}
