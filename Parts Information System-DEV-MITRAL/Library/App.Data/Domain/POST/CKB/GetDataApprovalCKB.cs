using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class GetDataApprovalCKB {
        public long IdApproval { get; set; }
        public long CivId { get; set; }
        public string ShipmentNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string ServiceType { get; set; }
        public string ItemDescription { get; set; }
        public decimal ChargeableWeight { get; set; }
        public string PRNumber { get; set; }
        public string CostCenter { get; set; }
        public string GLAcc { get; set; }
        public decimal Amount { get; set; }
        public string StatusApproval { get; set; }
        public string ApprovalName { get; set; }
        public string StepApproval { get; set; }
        public int RoleId { get; set; }
        public long CKBInvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
    }
}
