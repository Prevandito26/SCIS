using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.PR
{
    [Table("dbo.VCGL")]
    public class PRVCGL
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string BKLAS { get; set; }
        [StringLength(500)]
        public string SAKNR { get; set; }
    }
}
