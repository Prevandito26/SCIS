using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST.CKB {
    public class SummaryDeliverToCkbParam {
        public string EndDestinationId { get; set; }
        public string EndDestination { get; set; }
        public string ItemText { get; set; }
        public string Qty { get; set; }
        public string GrossWeight { get; set; }
        public string UomWeight { get; set; }
        public string Panjang { get; set; }
        public string Lebar { get; set; }
        public string Tinggi { get; set; }
        public string UomDimension { get; set; }
        public string PR_Number { get; set; }
        public long ItemID { get; set; }
        public string StatusShipment { get; set; }
        public string PRCreator { get; set; }
    }
}
