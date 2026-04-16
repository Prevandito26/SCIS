using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class ShipmentRateCkb {
        public string DeliveryPoint { get; set; }
        public string Destination { get; set; }
        public decimal Weight { get; set; }
        public string ServiceType { get; set; }
    }
}
