using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.PR
{
    public class PRServiceNumber
    {
        public long Id { get; set; }
        public string ASNUM { get; set; }
        public string ASKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
    }
}