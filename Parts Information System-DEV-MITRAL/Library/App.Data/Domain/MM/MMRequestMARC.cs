using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMRequestMARC")]

    public class MMRequestMARC
    {
        [Key]
        [Required]
        public long RequestMARCId { get; set; }
        public string StatusWorkflow { get; set; }
        public DateTime RequestedDated { get; set; }
        public string RequestedBy { get; set; }
        public string DeletionApprover { get; set; }

    }
}
