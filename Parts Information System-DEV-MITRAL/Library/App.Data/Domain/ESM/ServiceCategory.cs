using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.T362")]

    public class ServiceCategory
    {
        [Key]
        [Required]
        public string ASTYP { get; set; }
        public string ASTYP_ORG { get; set; }
        public string NUMKI { get; set; }
        public string NUMKE { get; set; }
        public string KKREF { get; set; }
        public DateTime ETL_DATE { get; set; }
    }
}
