using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRPurchaseRequestType")]

    public class PRPurchaseRequestType
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [StringLength(255)]
        public string Prefix { get; set; }
        [StringLength(300)]
        public string Descriptions { get; set; }
    }
}
