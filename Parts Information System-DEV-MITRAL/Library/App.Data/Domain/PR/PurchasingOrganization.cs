using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T024E")]

    public class PRPurchasingOrganization
    {
        [Key]
        [Required]
        [StringLength(500)]
        public string EKORG { get; set; }
        [StringLength(300)]
        public string EKOTX { get; set; }
    }
}
