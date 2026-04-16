namespace App.Data.Domain.POST
{
    public class SearchPaymentProgress
    {
        public string InvoiceNo { get; set; }
        public string InvoiceDateStart { get; set; }
        public string InvoiceDateEnd { get; set; }
        public string ClearingNumber { get; set; }
        public string invoiceStatus { get; set; }
        public string PaymentScheduleStart { get; set; }
        public string PaymentScheduleEnd { get; set; }
        public string PoNo { get; set; }
        public int limit { get; set; }
        public int offset { get; set; }
        public string search { get; set; }
        public bool isExport { get; set; }
        public bool isTotal { get; set; }
        public string sort { get; set; }
        public string order { get; set; }
    }
}

