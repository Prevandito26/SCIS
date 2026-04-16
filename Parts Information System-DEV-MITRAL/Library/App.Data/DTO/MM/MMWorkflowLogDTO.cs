using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMWorkflowLogDTO
    {
        public long WorkflowLogID { get; set; }
        public string RequestNumber { get; set; }
        public string StatusWorkflow { get; set; }
        public string Reason { get; set; }
        public DateTime ModifiedDated { get; set; }
        public string ModifiedBy { get; set; }
        public string Actor { get; set; }
        public string WorkflowRole { get; set; }
        public int? Step { get; set; }

    }
    public class ViewWorkflowLogDTO
    {
        public long WorkflowLogID { get; set; }
        public string RequestNumber { get; set; }
        public string StatusWorkflow { get; set; }
        public string Reason { get; set; }
        public string ModifiedDated { get; set; }
        public string ModifiedBy { get; set; }
        public string Actor { get; set; }
        public string WorkflowRole { get; set; }
        public int? Step { get; set; }


    }
}
