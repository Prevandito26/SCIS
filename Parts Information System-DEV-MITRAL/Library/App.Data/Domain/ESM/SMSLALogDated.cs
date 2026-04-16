using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMSLALogDated")]
    public class SMSLALogDated
    {
        [Key]
        [Required]
        public long SLAId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime? RequestedDated { get; set; }
        public DateTime? LastApprovalDated { get; set; }
        public string StatusApproval { get; set; }
        public long RequestType { get; set; }
        public string ProgressDated { get; set; }
    }
}
