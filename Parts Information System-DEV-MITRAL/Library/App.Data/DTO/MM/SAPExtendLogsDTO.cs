using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SAPExtendLogsDTO
    {
        public long ExtendId { get; set; }
        public long MarcID { get; set; }
        public string ExtendApprover { get; set; }
        public string ExtendRequestor { get; set; }
        public DateTime RequestedDated { get; set; }
        public string ReasonForExtend { get; set; }
        public DateTime? ApprovedDated { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }
        public string Descriptions { get; set; }


    }

    public class ViewSAPExtendLogDTO
    {
        public long ExtendId { get; set; }
        public long MarcID { get; set; }
        public string ExtendApprover { get; set; }
        public string ExtendRequestor { get; set; }
        public string ReqType { get; set; }
        public string RequestedDated { get; set; }
        public string ReasonForExtend { get; set; }
        public string ApprovedDated { get; set; }
        public string WorkflowStatus { get; set; }
        public string MaterialGroup { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string MaterialDescriptions { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }


    }
}
