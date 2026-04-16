using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace App.Data.Domain.MM
{
    [Table("dbo.SKA1")]
    public class SKA1
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string KTOPL { get; set; }
        public string SAKNR { get; set; }
        public string XBILK { get; set; }
        public string SAKAN { get; set; }
        public DateTime ERDAT { get; set; }
        public string ERNAM { get; set; }
        public string KTOKS { get; set; }
    }
}
