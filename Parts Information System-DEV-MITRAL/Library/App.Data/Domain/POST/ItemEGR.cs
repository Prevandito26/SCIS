using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST
{
    public class ItemEGR
    {
        public string PO_Number { get; set; }
        public long? IdRequest { get; set; }
        public long? IdItem { get; set; }
        public string POItem { get; set; }
        public string ItemDescription { get; set; }
        public string GR_SANumber { get; set; }
        public string GR_SACancel { get; set; }
        public DateTime? GR_SAPostingDate { get; set; }
        public DateTime? GR_SACancelDate { get; set; }
        public decimal? QtyGR { get; set; }
        public decimal? Amount { get; set; }
        public double? Progress { get; set; }
        public decimal? PerformanceReview { get; set; }
        public string Item_StatusGR { get; set; }
        public string PO_StatusGR { get; set; }
    }
}
