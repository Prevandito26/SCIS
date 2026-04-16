using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SplitEmailDisposisi
    {
        public string EmailSourcings { get; set; }
    }
    public class NewWorkflowConfigDTO
    {
        public long Id { get; set; }
        public string MaterialGroup { get; set; }
        public string CEG { get; set; }
        public string SourcingLead { get; set; }
        public string DisposisiSourcingLead { get; set; }
        public string EmailSourcing { get; set; }
        public string DisposisiEmailSourcing { get; set; }
        public string BuyerSCCP { get; set; }
        public string DisposisiBuyerSCCP { get; set; }
    }
}
