using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T024")]

    public class PRPurchasingGroup
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string EKGRP { get; set; }
        [StringLength(300)]
        public string EKNAM { get; set; }
    }
}
