using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.VCGL")]

    public class VCGL
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string BKLAS { get; set; }
        public string SAKNR { get; set; }
        public string BSART { get; set; }

    }
}
