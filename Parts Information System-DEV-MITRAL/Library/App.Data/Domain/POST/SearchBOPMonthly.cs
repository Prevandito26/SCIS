using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    public class SearchBOPMonthly {
        public DateTime? PeriodFrom { get; set; }
        public DateTime? PeriodTo { get; set; }
        public string AccountAssignment { get; set; }
        public int? PaymentMilestone { get; set; }
    }
}
