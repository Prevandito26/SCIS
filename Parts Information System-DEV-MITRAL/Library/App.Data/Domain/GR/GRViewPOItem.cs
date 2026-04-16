using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.GR
{
    [Table("dbo.ViewPOItem")]

    public class GRViewPOItem
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public long IdPO { get; set; }
        public long IdRequest { get; set; }
        public string PO_Number { get; set; }
        public string PR_Number { get; set; }
    
    }
}
