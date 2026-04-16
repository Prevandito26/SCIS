using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.TPTMT")]
    //ssas
    public class TPTMT
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MTPOS { get; set; }
        public string BEZEI { get; set; }

    }
}
