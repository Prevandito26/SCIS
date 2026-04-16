using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.PR
{
    public class PRMaterialNumber
    {
        public int Id { get; set; }
        public string MATNR { get; set; }
        public string MAKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
    }
}