using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.CSKS")]

    public class PRCostCenter
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [StringLength(500)]
        public string KOSTL { get; set; }
        [StringLength(500)]
        public string ABTEI { get; set; }
    }
}
