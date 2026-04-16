using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PIR")]

    public class PIRDB
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MATNR{ get; set; }
        public string MATKL {  get; set; }
        public string EKORG { get; set; }
        public string LIFNR { get; set; }
        public string INFNR { get; set; }
    }
}
