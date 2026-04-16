using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Models
{
    public class MappingComparisonInit
    {
        public string Description_Bahasa { get; set; }
        public bool DisplayUnmatch { get; set; }
        public IEnumerable<string> selPartsList_Ids { get; set; }
        public IEnumerable<string> selPartsList_Names { get; set; }
        public IEnumerable<string> selHSCodeListSCIS_Ids { get; set; }
        public IEnumerable<string> selHSCodeListSAP_Ids { get; set; }
        public IEnumerable<string> selHSCodeLists_Names { get; set; }
        public IEnumerable<string> selOrderMethodsSCIS { get; set; }
        public IEnumerable<string> selOrderMethodsSAP { get; set; }
        public IEnumerable<string> selManufacturingCode { get; set; }
        public IEnumerable<string> selIsMappingSCIS { get; set; }
        public IEnumerable<string> selIsActiveSAP { get; set; }
        public int offset { get; set; }
        public int limit { get; set; }
        public int totalcount { get; set; }
        public MultiSelectList OrderMethodsList { get; set; }
        public MultiSelectList ManufacturingCodeList { get; set; }
        public MultiSelectList IsMappingSCISList { get; set; }
        public MultiSelectList IsActiveSAPList { get; set; }
    }
}