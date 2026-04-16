using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.POST {
    public class BopMonthlyChart {
        public string IYear { get; set; }
        public int IMonth { get; set; }
        public string MMonth { get; set; }
        public decimal? PlanAmount { get; set; }
        public decimal? ActualAmount { get; set; }
    }
}
