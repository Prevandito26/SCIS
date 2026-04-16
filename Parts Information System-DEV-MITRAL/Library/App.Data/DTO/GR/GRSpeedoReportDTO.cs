using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class GRSpeedoReportDTO
    {
        public int AvgLeadTime { get; set; } = 0;
        public int TotalGRBAST { get; set; } = 0;
        public decimal SLA2HKPerc { get; set; } = 0;
        public decimal SLAMoreThan2HKPerc { get; set; } = 0;
    }
}
