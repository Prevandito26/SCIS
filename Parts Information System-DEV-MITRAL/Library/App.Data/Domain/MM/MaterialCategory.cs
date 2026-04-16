using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.MaterialCategory")]

    public class MaterialCategory
    {
        [Key]
        [Required]
        public long MaterialCategoryID { get; set; }
        [StringLength(500)]
        public string Descriptions { get; set; }
    }
}
