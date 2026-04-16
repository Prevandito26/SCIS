using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.MaterialType")]

    public class MaterialType
    {
        [Key]
        [Required]
        public long MaterialTypeID { get; set; }
        [StringLength(500)]
        public string Descriptions { get; set; }
        public string Jenis { get; set; }
    }
}
