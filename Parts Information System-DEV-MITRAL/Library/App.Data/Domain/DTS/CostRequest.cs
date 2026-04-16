using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.DTS {

    [Table("dbo.CostRequest")]
    public class CostRequest {
        public long Id { get; set; }
        public string RequestNo { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string ProductId { get; set; }
        public string Model { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }
}
