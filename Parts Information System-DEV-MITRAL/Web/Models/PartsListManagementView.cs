using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Models
{
    public class PartsListManagementView
    {
        public string PartsDescription { get; set; }
        public string DescriptionBahasa { get; set; }
        public string ManufacturingCode { get; set; }
        public int Status { get; set; }
        public IEnumerable<string> selPartsList_Ids { get; set; }
        public IEnumerable<string> selManufacturingCode { get; set; }
        public int offset { get; set; }
        public int limit { get; set; }
        public int totalcount { get; set; }
        public MultiSelectList ManufacturingCodeList { get; set; }
    }
}