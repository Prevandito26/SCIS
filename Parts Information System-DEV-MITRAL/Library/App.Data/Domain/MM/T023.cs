using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.T023")]
    public class T023
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MATKL { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }



    }
}
