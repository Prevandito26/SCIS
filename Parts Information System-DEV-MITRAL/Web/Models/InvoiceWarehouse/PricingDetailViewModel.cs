using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class PricingDetailViewModel
    {
        public int PricingDetailId { get; set; }
        public int? DocumentId { get; set; }
        public string Description { get; set; }
        public int? Qty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public string IONumber { get; set; }
        public string GLAccount { get; set; }
        public string CostCenter { get; set; }
    }
}