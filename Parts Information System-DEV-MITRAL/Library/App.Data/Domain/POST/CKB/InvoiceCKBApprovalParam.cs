using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class InvoiceCKBApprovalParam {
        public string Destination { get; set; }
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public string DANo { get; set; }
        public DateTime? ApprovalDateFrom { get; set; }
        public DateTime? ApprovalDateTo { get; set; }
        public DateTime? PodDateFrom { get; set; }
        public DateTime? PodDateTo { get; set; }
        public string Username { get; set; }
        public string UserId { get; set; }
    }
}
