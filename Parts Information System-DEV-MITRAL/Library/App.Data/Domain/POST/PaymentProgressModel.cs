using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST
{
    public class PaymentProgressReportModel
    {
        public string InvoiceStatus { get; set; }
        public string VendorID { get; set; }
        public string VendorName { get; set; }
        public string InvoiceFileName { get; set; }
        public string InvoiceUploadDate { get; set; }
        public string ActualPostingDate { get; set; }
        public string Period { get; set; }
        public string EstimatePaymentDue { get; set; }
        public string SAPDocumentNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string PONumber { get; set; }
        public string VendorInvoiceNumber { get; set; }
        public string Currency { get; set; }
        public decimal? Amount { get; set; } 
        public string ClearingNumber { get; set; }
        public string ClearingDate { get; set; }
        public string Remark { get; set; }        
    }

    public class PaymentProgressSearchParameterModel
    {
        public string Field { get; set; }
        public string Title { get; set; }
    }

    public class PaymentTotal
    {
        public int CountTotal { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
