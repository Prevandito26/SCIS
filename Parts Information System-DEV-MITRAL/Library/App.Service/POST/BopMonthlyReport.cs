using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.POST {
    public class BopMonthlyReport {
        public string PO_Number { get; set; }
        public string VendorName { get; set; }
        public string Currency { get; set; }
        public string MilestoneName { get; set; }
        public decimal? PlanAmount { get; set; }
        public decimal? ActualAmount { get; set; }
        public DateTime? PlanDate { get; set; }
        public DateTime? ActualDate { get; set; }
        public decimal? DiffAmount { get; set; }
        public int? MilestoneStatus { get; set; }
        public string MilestoneStatusText { get; set; }
    }
}
