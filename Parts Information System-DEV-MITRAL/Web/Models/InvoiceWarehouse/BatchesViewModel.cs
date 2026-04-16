using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class BatchesViewModel
    {
        public int BatchID { get; set; }
        public string Title { get; set; }
        public int? TotalInvoice { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}