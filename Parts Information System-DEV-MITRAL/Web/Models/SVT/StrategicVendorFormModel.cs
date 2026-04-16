using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class StrategicVendorFormModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Area { get; set; }
        public string Branch { get; set; }
        public string BranchName { get; set; }
        public string Period { get; set; }
        [DisplayName("End of Month")]
        public string Month { get; set; }
        public DateTime StartPeriod { get; set; }
        public DateTime EndPeriod { get; set; }
        public List<VendorModel> Vendors { get; set; } = null;
    }
}