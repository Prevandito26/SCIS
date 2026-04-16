using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.DTS {
    public class GetDataFreight {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Route { get; set; }
        public string ProductID { get; set; }
        public string Model { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidTo { get; set; }
        public DateTime ValidFrom { get; set; }
    }
}
