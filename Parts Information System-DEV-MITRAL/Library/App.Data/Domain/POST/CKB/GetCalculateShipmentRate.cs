using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class GetCalculateShipmentRate {
        public decimal? EstimateCost { get; set; }
        public int? LeadTime { get; set; }
        public int? Rate { get; set; }
        public DateTime? RateValidFrom { get; set; }
        public DateTime? RateValidTo { get; set; }
    }
}
