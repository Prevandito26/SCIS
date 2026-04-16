using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.ZMPUT_RTN_CHECK")]

    public class PRRTN
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string BEDNR { get; set; }
        [StringLength(500)]
        public string BSART { get; set; } // UPDATE 28 01 2026 GETRTN
    }
}
