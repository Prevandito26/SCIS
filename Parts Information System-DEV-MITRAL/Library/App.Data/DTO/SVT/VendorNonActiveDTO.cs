using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class VendorNonActiveDTO
    {
        public string VendorId { get; set; }
        public int CompanyCode { get; set; }
        public string Name { get; set; }
        public string Month { get; set; }
        public int? Year { get; set; }
    }
}
