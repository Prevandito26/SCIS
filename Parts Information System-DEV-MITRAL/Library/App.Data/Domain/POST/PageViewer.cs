using System;
using System.Collections.Generic;

namespace App.Data.Domain.POST
{
    public partial class PageViewerSearch
    {
        public PageViewerResultCount total { get; set; }
        public List<PageViewerResult> rows { get; set; }
        
    }
    public partial class PageViewerDetail
    {
        public string item { get; set; }
        public string qty { get; set; }
        public string status { get; set; }
        public string ATA { get; set; }
        public string destination { get; set; }
        public string shipmentno { get; set; }
        public string deliverycost { get; set; }
        public string deliverypoint { get; set; }
    }
    public partial class PageViewerResult
    {
        public Int64 IdRequest { get; set; }
        public string PO_No { get; set; }
        public string VendorName { get; set; }
        public string POType { get; set; }
        public string PR_Number { get; set; }
        public string PO_Date { get; set; }
        public string Delivery_Date { get; set; }
        public string Shipment { get; set; }
        public string Confirmation { get; set; }
        public string Processing { get; set; }
        public string Delivering { get; set; }
        public int? CountHasUploadedBAST { get; set; }
        public int? CountNotUploadedBAST { get; set; }
        public int? CountHasUploadedInvoice { get; set; }
        public int? CountNotUploadedInvoice { get; set; }
        public int? TotalNotComplete { get; set; }
        public int? TotalComplete { get; set; }
        public int? TotalPOD { get; set; }
        public int? TotalNotPOD { get; set; }
        public string Progress { get; set; }
        public int? TotalNotGR { get; set; }
        public int? TotalHasGR { get; set; }
        public string PAID { get; set; }
        public int? CountPOSTINGSAP { get; set; }


    }
    public partial class PageViewerResultCount
    {
        public int Total { get; set; }
    }
}
