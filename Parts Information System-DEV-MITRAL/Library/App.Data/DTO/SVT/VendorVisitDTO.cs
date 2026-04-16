using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class VendorVisitDTO
    {
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public string BusinessArea { get; set; }
        public string BranchName { get; set; }
        [Display(Name = "Visit Score")]
        public Nullable<double> VisitScore { get; set; }

        [Display(Name = "Visit Note")]
        public string Remarks { get; set; }
        [Display(Name = "Visit Score Result")]
        public string Result { get; set; }
        [Display(Name = "Visit Date")]
        public Nullable<DateTime> VisitDate { get; set; }

    }
}
