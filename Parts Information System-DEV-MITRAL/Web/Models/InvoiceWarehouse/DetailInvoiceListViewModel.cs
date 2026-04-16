using NPOI.HSSF.Record.PivotTable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class DetailInvoiceListViewModel
    {
        public int DocumentID { get; set; }
        public string DocumentNumber { get; set; }
        public List<InvoiceFilesViewModel> InvoiceFiles { get; set; }
        public List<InvoiceFilesViewModel> InvoiceBastFiles { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string CompanyName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string ContractNumber { get; set; }
    }
}