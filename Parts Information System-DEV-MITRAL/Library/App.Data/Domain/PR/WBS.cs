using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRPS")]

    public class PRWBS
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [StringLength(500)]
        public string PSPNR { get; set; }
        [StringLength(500)]
        public string POST1 { get; set; }
        [StringLength(500)]
        public string POSKI { get; set; }
    }
}
