using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMSLASAPLog")]
    public class SMSLASAPLog
    {
        [Key]
        [Required]
        public long SLASAPId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestedDated { get; set; }
        public DateTime LastApprovedDated { get; set; }
        public string StatusApproval { get; set; }
        public long RequestType { get; set; }
        public string ProgressDated { get; set; }
    }
}
