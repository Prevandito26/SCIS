using System;

namespace App.Data.Domain.POST
{
    public class DashTopDelayVendor
    {
        public string VendorName { get; set; }
        public int CountDelay { get; set; }
    }

    public class DashTopDelayPO
    {
        public string name { get; set; }
        public int y { get; set; }
        public string alias { get; set; }
    }

    public class DashActiveVendor
    {
        public string name { get; set; }
        public int y { get; set; }
        public string alias { get; set; }
    }

    public class DashHitrate
    {
        public int no { get; set; }
        public string role { get; set; }
        public string userid { get; set; }
        public string name { get; set; }       
        public Int32 total { get; set; }
        public Int64 totalPO { get; set; }
        public Int64 totalAmount { get; set; }         
        public decimal Contribution { get; set; }
        public Int64 totalAllPO { get; set; }
    }
    public class AreaDashboard
    {
        public string division_name { get; set; }
    }

    public class DashLimit
    {
        public Int64 NumberOfVisitEmployee { get; set; }
        public Int64 NumberOfVisitVendor { get; set; }
        public decimal UtilizationEmployee { get; set; }
        public decimal UtilizationEmployeeVisitEmployeeWithPO { get; set; }
        public decimal UtilizationEmployeeVisitEmployeeNoPO { get; set; }
        public decimal UtilizationVendor { get; set; }
    }

}
