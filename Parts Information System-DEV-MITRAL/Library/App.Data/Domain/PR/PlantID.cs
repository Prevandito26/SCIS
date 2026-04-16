using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T001W")]

    public class PRPlantID
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string WERKS { get; set; }
        [StringLength(500)]
        public string NAME1 { get; set; }
        [StringLength(500)]
        public string STRAS { get; set; }
        [StringLength(500)]
        public string ORT01 { get; set; }
    }
}
