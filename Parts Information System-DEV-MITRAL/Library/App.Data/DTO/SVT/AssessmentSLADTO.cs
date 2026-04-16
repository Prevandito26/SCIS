using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class AssessmentSLADTO
    {
        public string Name { get; set; }
        public string Branch { get; set; }
        public int YEAR { get; set; }
        public int SubmissionSLA { get; set; }
        public int ApprovalSLA { get; set; }
        public int RevisionSLA { get; set; }
        public int RevisionApprovalSLA { get; set; }
        public int AcknowledgeSLA { get; set; }
        public int TotalSLA { get; set; }
        public int VPRSLA { get; set; }
    }
}
