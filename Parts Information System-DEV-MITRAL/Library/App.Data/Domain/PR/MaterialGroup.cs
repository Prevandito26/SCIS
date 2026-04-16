using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T023")]

    public class PRMaterialGroup
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string MATKL { get; set; }
        [StringLength(255)]
        public string DESCRIPTION { get; set; }
    }
}
