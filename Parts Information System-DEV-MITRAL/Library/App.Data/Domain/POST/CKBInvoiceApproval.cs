using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    [Table("dbo.CKBInvoiceApproval")]
    public class CKBInvoiceApproval {
        public long Id { get; set; }
        public long CKBInvoiceId { get; set; }
        public string ShipmentNumber { get; set; }
        public string Email { get; set; }
        public string Employee_id { get; set; }
        public string EmployeeName { get; set; }
        public string StatusApproval { get; set; }
        public string StepApproval { get; set; }
        public string Notes { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string ExecutionID { get; set; }
    }
}
