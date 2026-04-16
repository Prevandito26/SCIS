using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace App.Data.Domain.MM
{
    [Table("dbo.SLASAPLog")]
    public class SLASAPLog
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
