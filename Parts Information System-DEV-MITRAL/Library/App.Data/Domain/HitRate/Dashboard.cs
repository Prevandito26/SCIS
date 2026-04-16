using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.HitRate
{
    public class TopEmployee
    {
        public int No { get; set; }
        public string UserID { get; set; }
        public string Name { get; set; }
        public string Division_Name { get; set; }
        public string Location_Name { get; set; }
        public string Department_Name { get; set; }
        public string Position_Name { get; set; }
        public int Total { get; set; }
        public decimal Contribution { get; set; }
    }

    public class HitRateCard
    {
        public int NumberofVisit { get; set; }
        public decimal HolderUtilization { get; set; }
        public decimal EmployeeHaveRequest { get; set; }
        public decimal EmployeeHaveNoRequest { get; set; }
    }

    public class HitRateChart
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string YearMonth { get; set; }
        public int Total { get; set; }
    }

    public class Select2
    {
        public string id { get; set; }
        public string text { get; set; }
    }
}
