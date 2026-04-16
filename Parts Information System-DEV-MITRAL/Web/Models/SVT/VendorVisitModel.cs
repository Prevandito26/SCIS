using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class VendorVisitModel
    {
        public long Id { get; set; }
        public string VendorId { get; set; }
        [Required(ErrorMessage = "Vendor is required")]
        [Display(Name ="Vendor")]
        public string VendorName { get; set; }
        public string BusinessArea { get; set; }
        public double VisitScore { get; set; }
        [Required(ErrorMessage = "Remarks is required")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }
        [Required(ErrorMessage = "Result is required")]
        [Display(Name = "Result")]
        public string Result { get; set; }
        [Required(ErrorMessage = "VisitDate is required")]
        [Display(Name = "Visit Date")]
        public DateTime VisitDate { get; set; }
    }
}