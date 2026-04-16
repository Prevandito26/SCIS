using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SAPExtendLogDTO
    {
        public string ExtendId { get; set; }
        public string MarcID { get; set; }
        public string ExtendApprover { get; set; }
        public string ExtendRequestor { get; set; }
        public string RequestedDated { get; set; }
        public string ReasonForExtend { get; set; }
        public string ApprovedDated { get; set; }
        public string MATNR { get; set; }
        public string WorkflowStatus { get; set; }
        public string WorkflowStatusCode { get; set; }
        public string BWKEY { get; set; }
        public string Descriptions { get; set; }

    }
}
