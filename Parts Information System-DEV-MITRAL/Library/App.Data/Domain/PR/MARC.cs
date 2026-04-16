using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.PR
{
    [Table("dbo.MARC")]
    public class MARC
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MATNR { get; set; }
        public string WERKS { get; set; }
        public string MEINS { get; set; }
        public string LVORM { get; set; }
    }
}
