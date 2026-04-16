using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    [Table("dbo.ShipmentLog")]
    public class ShipmentLog {
        public long Id { get; set; }
        public long ShipmentCKBId { get; set; }
        public long ShipmentCKBDetailId { get; set; }
        public string ShipmentNumberOld { get; set; }
        public string EndDestinationOld { get; set; }
        public string ServiceTypeOld { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
