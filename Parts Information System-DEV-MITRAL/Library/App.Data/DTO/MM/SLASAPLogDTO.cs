using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SLASAPLogDTO
    {
        public long SLASAPId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestedDated { get; set; }
        public DateTime LastApprovedDated { get; set; }
        public string StatusApproval { get; set; }
        public long RequestType { get; set; }
        public string ProgressDated { get; set; }
    }
    public class ViewSLASAPLogDTO
    {
        public long SLASAPId { get; set; }
        public string RequestNumber { get; set; }
        public string RequestedDated { get; set; }
        public string LastApprovedDated { get; set; }
        public string StatusApproval { get; set; }
        public long RequestType { get; set; }
        public string ProgressDated { get; set; }
    }
    public class RequestSAPSLA
    {
      //  public long TypeRequest { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }
    }
}
