using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class DashboarDetailInfo
    {
        public decimal AvgVendorPerformance {get;set;}
        public int TotalVerySatisfied { get; set; }
        public int TotalSatisfied{get;set;}
        public int TotalUnsatisfied { get; set; }
        public int TotalPoor { get; set; }
        public int Total { get; set; }
        public decimal AvgGRProcessCycleTime { get;set;}
    }

    public class VPRScoringInfoDTO
    {
        public decimal AvgVendorPerformance { get; set; }
        public int TotalVerySatisfied { get; set; }
        public int TotalSatisfied { get; set; }
        public int TotalUnsatisfied { get; set; }
        public int TotalPoor { get; set; }
        public int Total { get; set; }
    }

    public class GRProcessInfoDTO
    {
        public string name { get; set; }
    }
}
