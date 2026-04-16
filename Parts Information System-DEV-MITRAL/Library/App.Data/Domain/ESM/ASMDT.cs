using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.ASMDT")]

    public class ASMDT
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string ASNUM { get; set; }
        public string ASKTX { get; set; }
    }
}
