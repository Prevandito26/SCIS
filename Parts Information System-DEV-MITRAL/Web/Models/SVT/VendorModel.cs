using App.Data.Domain.EMCS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class VendorModel
    {
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public int YearlyTransactions { get; set; }
        public string Category { get; set; }
        public string IndustriStock { get; set; }
        public int VPRScore { get; set; }
        public DateTime VPREvaluateDate { get; set; }
        public string VPRFile { get; set; }
        public string VPRResult { get; set; }
        public int TotPerformScore { get; set; }
        public string TotPerformResult { get; set; }
        public string RCASafety { get; set; }
        public int RCAScore { get; set; }
        public int RCAFinanceData { get; set; }
        public string RCAOLI { get; set; }
        public int RCAOLIScore { get; set; }
        public string RCASL { get; set; }
        public int RCASLScore { get; set; }
        public int RCASLCategory { get; set; }
        public int RCASLFinanceData { get; set; }
        public string RCAUsage { get; set; }
        public int RCAUsageScore { get; set; }
        public int TotalScore { get; set; }
        public string RiskAssessment { get; set; }
    }
}