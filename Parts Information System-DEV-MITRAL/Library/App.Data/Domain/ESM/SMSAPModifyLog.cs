using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMSAPModifyLog")]
    public class SMSAPModifyLog
    {
        [Key]
        [Required]
        public long ModifyId { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyRequestor { get; set; }
        public DateTime RequestedDated { get; set; }
        public string ModifyReason { get; set; }
        public DateTime? ApprovedDated { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string ASNUM { get; set; }
        public string ValuationClass { get; set; }
        public string UOM { get; set; }
        public string ServiceDescription { get; set; }
        public string ServiceGroup { get; set; }
    }
}
