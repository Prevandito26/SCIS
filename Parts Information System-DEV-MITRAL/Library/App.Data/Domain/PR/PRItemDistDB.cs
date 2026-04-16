using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRItemDist")]
   
    public class PRItemDistDB
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public long PRItemId { get; set; }
        public string ItemNo { get; set; }
        public string ItemLine { get; set; }
        public string ItemSerialNo { get; set; }
        public string GLAccountDist { get; set; }
        public string CostCenterDist { get; set; }
        public string ProfitCenter { get; set; }
        public string BusinessArea { get; set; }
        public string COArea { get; set; }
        public string OrderDist { get; set; }
        public string WBSDist { get; set; }
        public double QtyDist { get; set; }
        public string FlagType { get; set; }
    }
}

