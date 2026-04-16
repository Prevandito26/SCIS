using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T006")]

    public class PRUOM
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string MSEHI { get; set; }
        [StringLength(500)]
        public string TEXT { get; set; }
    }
}
