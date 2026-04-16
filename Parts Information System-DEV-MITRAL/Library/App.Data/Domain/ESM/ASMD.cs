using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain
{
    [Table("dbo.ASMD")]
    public class ASMD
    {
        [Key]
        [Required]
        public string ASNUM { get; set; }
        public string ERNAM { get; set; }
        public string MATKL { get; set; }
        public string MEINS { get; set; }
        public string BKLAS { get; set; }
        public string LVORM { get; set; }

    }
}
