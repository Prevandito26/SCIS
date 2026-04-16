using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MARA")]

    public class MARA
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MATNR { get; set; }
        public string MFRPN { get; set; }
        public string XCHPF { get; set; }
        public string MEINS { get; set; }
    }
}
