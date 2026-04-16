using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.CEPC")]

    public class CEPC
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string PRCTR { get; set; }
        public string MCTXT { get; set; }
    }
}
