using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMDeletionNonRequest")]

    public class SMDeletionNonRequest
    {
        [Key]
        [Required]
        public long RequestID { get; set; }
        public string SAPReqNo { get; set; }
        public string Descriptions { get; set; }
        public string UOM { get; set; }
        public string ReasonForDeletion { get; set; }
        public DateTime RequestedDated { get; set; }
        public string DeletionApprover { get; set; }
        public string RequestedBy { get; set; }
        public DateTime? ModifiedDated { get; set; }
        public string ModifiedBy { get; set; }
        public string DeletionStatus { get; set; }
        public string WorkflowStatus { get; set; }
    }
}
