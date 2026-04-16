using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class SMViewSAPModifyLogDTO
    {
        public long ModifyId { get; set; }
        public string ReqType { get; set; }
        public string PurchasingGroup { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyRequestor { get; set; }
        public string RequestedDated { get; set; }
        public string ModifyReason { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string ASNUM { get; set; }
        public string ValuationClass { get; set; }
        public string UOM { get; set; }
        public string ServiceDescription { get; set; }
        public string ServiceGroup { get; set; }
        
    }
}
