using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.MM
{
    [Table("dbo.SKAT")]

    public class SKAT
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string SPRAS { get; set; }
        public string KTOPL { get; set; }
        public string SAKNR { get; set; }
        public string TXT20 { get; set; }
        public string TXT50 { get; set; }
        public string MCOD1 { get; set; }
        public DateTime ETL_DATE { get; set; } 
    }
}
