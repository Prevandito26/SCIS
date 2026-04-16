using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    [Table("dbo.ShipmentCKBDetail")]
    public class ShipmentCKBDetail {
        public long Id { get; set; }
        public long ShipmentCKBID { get; set; }
        public string PRNumber { get; set; }
        public long ItemID { get; set; }
        public decimal Qty { get; set; }
        public decimal GrossWeight { get; set; }
        public string UOMWeight { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string UOMDimension { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
