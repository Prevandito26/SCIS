using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.MM
{
    [Table("dbo.T137")]
    public class T137
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MBRSH { get; set; }
    }
}
