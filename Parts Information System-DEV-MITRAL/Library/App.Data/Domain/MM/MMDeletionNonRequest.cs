using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMDeletionNonRequest")]

    public class MMDeletionNonRequest
    {
        [Key]
        [Required]
        public long RequestID { get; set; }
        public long MARCId { get; set; }
        public string RequestNumber { get; set; }
        public string Descriptions { get; set; }
        public string Plant { get; set; }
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
