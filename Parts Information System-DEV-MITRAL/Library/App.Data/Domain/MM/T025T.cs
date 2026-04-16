using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.MM
{
    [Table("dbo.T025T")]

    public class T025T
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string BKLAS { get; set; }
        public string BKBEZ { get; set; }
    }
}
