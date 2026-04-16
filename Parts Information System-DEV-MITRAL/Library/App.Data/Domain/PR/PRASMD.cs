using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.PR
{
    [Table("dbo.ASMD")]
    public class PRASMD
    {
        [Key]
        [Required]
        public string ASNUM { get; set; }
        public string ERNAM { get; set; }
        public string LVORM { get; set; }
    }
}
