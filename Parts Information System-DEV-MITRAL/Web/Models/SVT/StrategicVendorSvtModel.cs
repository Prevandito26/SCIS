using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class StrategicVendorSvtModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Period { get; set; }
        public string CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string InitiateBy { get; set; }
        public string ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public string AcknowledgeDate { get; set; }
        public string AcknowledgeBy { get; set; }
        public string Status { get; set; }
        public List<VendorModel> Vendors { get; set; }
    }
}