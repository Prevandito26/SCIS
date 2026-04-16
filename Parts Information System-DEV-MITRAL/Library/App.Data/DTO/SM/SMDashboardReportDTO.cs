using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class SMDashboardReportDTO
    {
        public int YTDTotal { get; set; }
        public int InProcess { get; set; }
        public int OfRejected { get; set; }
        public int OfCompleted { get; set; }
        public int AvgLeadTime { get; set; }
        public int AvgLeadTimeCEG { get; set; }
        public int AvgLeadTimeScLead { get; set; }
        public int AvgLeadTimeScApproval { get; set; }
        public int AvgLeadTimeBuyer { get; set; }
        public decimal SLA2HKPercentage { get; set; }
        public decimal SLA2HKCEGPercentage { get; set; }
        public decimal SLA2HKScLeadPercentage { get; set; }
        public decimal SLA2HKScApproverPercentage { get; set; }
        public decimal SLA2HKBuyerPercentage { get; set; }
        public decimal SLA2HKLeadTimePercentage { get; set; }
    }
}
