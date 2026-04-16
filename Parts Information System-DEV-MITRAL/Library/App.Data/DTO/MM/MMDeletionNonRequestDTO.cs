using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMDeletionNonRequestDTO
    {
        public long RequestID { get; set; }
        public long MARCId { get; set; }
        public string RequestNumber { get; set; }
        public string Descriptions { get; set; }
        public string Plant { get; set; }
        public string UOM { get; set; }
        public string ReasonForDeletion { get; set; }
        public string RequestedDated { get; set; }
        public string ReqType { get; set; }

        public string RequestedBy { get; set; }
        public string ModifiedDated { get; set; }
        public string ModifiedBy { get; set; }
        public string DeletionStatus { get; set; }
        public string WorkflowStatus { get; set; }
        public string DeletionApprover { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
