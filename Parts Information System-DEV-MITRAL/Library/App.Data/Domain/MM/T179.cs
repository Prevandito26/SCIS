using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.T179")]

    public class T179
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string PRODH { get; set; }
    }
}
