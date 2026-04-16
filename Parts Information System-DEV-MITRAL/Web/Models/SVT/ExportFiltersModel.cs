using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class ExportFiltersModel
    {
        [Display(Name = "Vendor")]
        public string VendorId { get; set; }

        [Display(Name = "Plant")]
        public string Plant { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
    }
}