using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.xxx")]
    public class ViewSMDeletionNonRequest
    {

        public string RequestID { get; set; }
        public string SAPReqNo { get; set; }
        public string Descriptions { get; set; }
        public string UOM { get; set; }
        public string ReasonForDeletion { get; set; }
        public DateTime RequestedDated { get; set; }
        public string RequestedBy { get; set; }
        public string ModifiedDated { get; set; }
        public string ModifiedBy { get; set; }
        public string ApprovalStatus { get; set; }
        public string DeletionApprover { get; set; }
    }
}
