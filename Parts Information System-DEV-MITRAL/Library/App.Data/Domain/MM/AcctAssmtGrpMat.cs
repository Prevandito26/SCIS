using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace App.Data.Domain.MM
{
    [Table("dbo.AcctAssmtGrpMat")]
    public class AccAssmtGrpMat
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string Prefix { get; set; }
        public string Descriptions { get; set; }
    }
}
