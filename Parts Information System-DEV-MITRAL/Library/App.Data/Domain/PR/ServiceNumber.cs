using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRServiceNumber")]

    public class PRServiceNumber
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
        public string BKLAS { get; set;}
        [StringLength(500)]
        public string BKBEZ { get; set;}
    }
}
