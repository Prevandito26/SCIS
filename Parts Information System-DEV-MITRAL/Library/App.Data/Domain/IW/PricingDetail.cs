using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW
{
    [Table("dbo.PricingDetail")]
    public class PricingDetail
    {
        public int PricingDetailId { get; set; }
        public int? DocumentId { get; set; }
        public string Description { get; set; }
        public int? Qty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public string IONumber { get; set; }
        public string GLAccount { get; set; }
        public string CostCenter { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; } = true;
        public virtual Document Document { get; set; }
    }
}
