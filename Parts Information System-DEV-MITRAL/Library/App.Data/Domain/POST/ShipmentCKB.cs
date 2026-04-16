using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    [Table("dbo.ShipmentCKB")]
    public class ShipmentCKB {
        public long Id { get; set; }
        public string PoNumber { get; set; }
        public string ShipmentNumber { get; set; }
        public string AddressNumber { get; set; }
        public string ServiceType { get; set;}
        public string EndDestination { get; set;}
        public string AddCode { get; set;}
        public string DestCode { get; set;}
        public string ETA { get; set;}
        public decimal Rate { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; }
        public bool SentFTP { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }
        public DateTime? RateValidFrom { get; set; }
        public DateTime? RateValidTo { get; set; }
        public bool isPOD { get; set; }
        public string PODExecutionID { get; set; }
        public string UserID { get; set; }
    }
}
