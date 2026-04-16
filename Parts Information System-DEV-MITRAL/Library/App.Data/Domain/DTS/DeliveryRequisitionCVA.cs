using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.DTS {
    public class DeliveryRequisitionCVA {
        public string DR_Number { get; set; }
        public string SO_Number { get; set; }
        public string CustomerName { get; set; }
        public string SalesName { get; set; }
        public long IO_NIT { get; set; }
        public string ZATWTB { get; set; }
        public string TDID { get; set; }
        public string CVA { get; set; }
    }
}
