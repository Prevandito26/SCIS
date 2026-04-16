using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class GetDataShipmentTrackingCkb {
        public string ManifestNo { get; set; }
        public string Customer { get; set; }
        public string ShipmentNo { get; set; }
        public string Reference { get; set; }
        public string DaNo { get; set; }
        public string Destination { get; set; }
        public string Moda { get; set; }
        public string UnitModa { get; set; }
        public string TrackingStatusId { get; set; }
        public string TrackingStatusDesc { get; set; }
        public DateTime TrackingDate { get; set; }
        public string TrackingStationDesc { get; set; }
        public string ConvertTrackingDate { get; set; }
        public string OriginMod { get; set; }
        public string ServiceMod { get; set; }
    }
}
