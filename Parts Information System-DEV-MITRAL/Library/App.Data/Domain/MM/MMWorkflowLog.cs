using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMWorkflowLog")]

    public class MMWorkflowLog
    {
        [Key]
        [Required]
        public long WorkflowLogID { get; set; }
        [StringLength(500)]
        public string RequestNumber { get; set; }
        [StringLength(200)]
        public string StatusWorkflow { get; set; }
        [StringLength(500)]
        public string Reason { get; set; }
        public DateTime ModifiedDated { get; set; }
        [StringLength(500)]
        public string ModifiedBy { get; set; }
        public string Actor { get; set; }
        public string WorkflowRole { get; set; }
        public int? Step { get; set; }
    }
}
