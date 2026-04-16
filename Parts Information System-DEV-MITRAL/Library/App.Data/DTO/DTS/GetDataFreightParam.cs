using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.DTS {
    public class GetDataFreightParam {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Model { get; set; }
        public string Product { get; set; }
    }
}
