using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.ESM
{
    [Table("dbo.VCGL")]

    public class VCGL
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string BKLAS { get; set; }
        public string SAKNR { get; set; }
    }
}
