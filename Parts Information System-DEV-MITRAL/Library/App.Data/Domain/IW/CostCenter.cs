using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.IW
{
    [Table("dbo.CostCenters")]
    public class CostCenter
    {
        [Key]
        [Column("CostCenter")]
        public string CostCenterKey { get; set; }
        public string CCDesc { get; set; }
    }
}