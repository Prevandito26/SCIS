using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.PRServiceNumber")]

    public class ServiceNumber
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [StringLength(500)]
        public string ASNUM { get; set; }
        [StringLength(500)]
        public string ASKTX { get; set; }
        [StringLength(500)]
        public string MATKL { get; set; }
        [StringLength(500)]
        public string DESCRIPTION { get; set; }
        [StringLength(500)]
        public string BKLAS { get; set; }
        [StringLength(500)]
        public string BKBEZ { get; set; }
    }
}
