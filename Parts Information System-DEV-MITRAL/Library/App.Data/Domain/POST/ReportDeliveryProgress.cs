using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST
{
    public class ParamSearchDeliveryProgress
    {
        public string isHaveParam { get; set; }
        public string user { get; set; }
        public string poNumber { get; set; }
        public string prNumber { get; set; }
        public string startPODate { get; set; }
        public string endPODate { get; set; }
        public string startDeliveryDate { get; set; }
        public string endDeliveryDate { get; set; }
        public string poDocType { get; set; }
        public string statusPO { get; set; }
        public string calculateDataBy { get; set; }
        public string poDocTypeCategory { get; set; }
        public string area { get; set; }
        public string bussinessArea { get; set; }
        public string branch { get; set; }
        public string supplier { get; set; }
        public string invoiceStatus { get; set; }
        public string performanceVendor { get; set; }
        public string wbsElement { get; set; }
        public string startPrDateRelease { get; set; }
        public string endPrDateRelease { get; set; }
        public string invoiceNoByVendor { get; set; }
        public string trackingNo { get; set; }
        public string userPIC { get; set; }
    }


    public class PoPaymentStatus
    {
        public string PO_Number { get; set; }
        public string StatusConfirmation { get; set; }
        public string StatusProcessing { get; set; }
        public string StatusDelivering { get; set; }
        public string StatusBAST { get; set; }
        public string StatusGRSA { get; set; }
        public string StatusInvoiceSubmit { get; set; }
        public string StatusInvoiceHardcopy { get; set; }
        public string StatusInvoicePosted { get; set; }
        public string StatusInvoicePaid { get; set; }
        public string StatusPO { get; set; }
    }

   

    public class OtifDeliveryChart
    {
        public string PO_Number { get; set; }
        public string PerformanceVendor { get; set; }
        public int CountPerformanceVendor { get; set; }
        public int PoDateMonth { get; set; }
        public int PoDateYear { get; set; }
        public string PoYearMonth { get; set; }
    }

    public class PoProgressStatus
    {
        public string PO_Number { get; set; }
        public string PO_ProgressStatus { get; set; }
        public string PO_Amount { get; set; }
        public int Sla_GR { get; set; }
    }

    public class PoProgressStatusChart
    {
        public int Incoming { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Rejected { get; set; }
        public int Sla_GR { get; set; }
        public int Total { get; set; }
    }

    public class PoProgressStatusAmountChart
    {
        public decimal Incoming { get; set; }
        public decimal InProgress { get; set; }
        public decimal Completed { get; set; }
        public decimal Rejected { get; set; }
        public decimal Total { get; set; }
    }

    public class DeliveryStatusChart
    {
        public string PO_Number { get; set; }
        public string PO_Deliverytatus { get; set; }
        public int PoDateMonth { get; set; }
        public int PoDateYear { get; set; }
        public string PoYearMonth { get; set; }
        public int Sla_Purchasing { get; set; }
    }

    public class DeliveryStatusTable
    {
        public string PoYearMonth { get; set; }
        public int OnProcessCount { get; set; }
        public int PartialCount { get; set; }
        public int CompletedCount { get; set; }
        public int totalCount { get; set; }
        public int Sla_Purchasing { get; set; }
    }

    public class OtifDeliveryTable
    {
        public string PoYearMonth { get; set; }
        public int GoodCount { get; set; }
        public int MeetCount { get; set; }
        public int PoorCount { get; set; }
        public int totalCount { get; set; }
    }
}
