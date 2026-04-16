using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class GRVendorDTO
    {
        public string VendorId { get; set; }
        public string VendorName { get; set; }
    }

    public class GRVendorFilterDTO
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}