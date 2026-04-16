using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMServiceNumber")]

    public class SMServiceNumber
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string ASNUM { get; set; }
        public string ASKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
        public string BKLAS { get; set; }
        public string BKBEZ { get; set; }
        public string MEINS { get; set; }
        public string LVORM { get; set; }


    }
}
