using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SAPModifyLogDTO
    {
        public long ModifyId { get; set; }
        public long MarcId { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyRequestor { get; set; }
        public DateTime RequestedDated { get; set; }
        public string ModifyReason { get; set; }
        public DateTime? ApprovedDated { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }
        public string ValuationClass { get; set; }
        public string UOM { get; set; }
        public string MaterialDescription { get; set; }
        public string MaterialGroup { get; set; }
    }
    //S
    public class ViewSAPModifyLogDTO
    {
        public long ModifyId { get; set; }
        public string ReqType { get; set; }
        public long MarcId { get; set; }
        public string PurchasingGroup { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyRequestor { get; set; }
        public string RequestedDated { get; set; }
        public string ModifyReason { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }
        public string ValuationClass { get; set; }
        public string UOM { get; set; }
        public string MaterialDescription { get; set; }
        public string MaterialGroup { get; set; }
    }
}
