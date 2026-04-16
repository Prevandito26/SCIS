using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class FiltersModel
    {
        public string Area { get; set; }
        public string Region { get; set; }
        public string Branch { get; set; }
        public string Category { get; set; }
        public DateTime Year { get; set; }
    }
}