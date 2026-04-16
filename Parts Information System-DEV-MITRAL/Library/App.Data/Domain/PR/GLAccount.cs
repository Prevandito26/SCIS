using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.SKAT")]

    public class PRGLAccount
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string SAKNR { get; set; }
        [StringLength(500)]
        public string TXT50 { get; set; }
        public string KTOPL { get; set; }
    }
}
