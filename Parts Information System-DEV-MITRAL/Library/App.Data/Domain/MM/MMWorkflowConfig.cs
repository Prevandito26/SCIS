using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMWorkflowConfig")]

    public class MMWorkflowConfig
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MaterialGroup { get; set; }
        public string Descriptions { get; set; }

        public string CEG { get; set; }
        public string SourcingLead { get; set; }
        public string DisposisiSourcingLead { get; set; }
        public string EmailSourcing { get; set; }
        public string DisposisiEmailSourcing { get; set; }
        public string BuyerSCCP { get; set; }
        public string DisposisiBuyerSCCP { get; set; }
        public string ValuationClass { get; set; }
    }
}
