using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class ReportPieDTO
    {
        public string Status { get; set; }
        public int Count { get; set; }
        public decimal PerformanceReview { get; set; }
        public decimal Percentage { get; set; }
    }
}
