using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    public class MMWorkflowStatus
    {
        [Key]
        [Required]
        public long StatusID { get; set; }
        [StringLength(500)]
        public string Descriptions { get; set; }
    }
}
