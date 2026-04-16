using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.SAPExtendLog")]

    public class SAPExtendLog
    {
        [Key]
        [Required]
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
    }
}
