using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SLALogDatedViewDTO
    {
        public long SLAId { get; set; }
        public string RequestNumber { get; set; }
        public string StatusApproval { get; set; }
        public string RequestedDated { get; set; }
        public string LastApprovalDated { get; set; }
        public long RequestType { get; set; }
        public string ProgressDated { get; set; }
    }
}
