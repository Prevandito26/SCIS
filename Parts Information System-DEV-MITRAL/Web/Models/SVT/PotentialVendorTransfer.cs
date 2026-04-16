using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class PotentialVendorTransfer
    {
        public int AssessmentVendorsId { get; set; }
        public int AssessmentVendorsIdNew { get; set; }
        public string Justification { get; set; }
        public string BusinessArea { get; set; }
    }
}