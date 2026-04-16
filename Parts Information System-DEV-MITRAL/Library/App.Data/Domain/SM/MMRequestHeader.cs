using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain
{
    [Table("dbo.MMRequestHeader")]
    public class MMRequestHeader
    {
        [Key]
        [Required]
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }
        public string StatusWorkflow { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string MMNumber { get; set; }
    }
}
