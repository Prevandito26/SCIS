using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class AvailabilitySMDTO
    {
        public string SAPSMNo { get; set; }
        public string ReqDesc { get; set; }
        public string UOM { get; set; }
        public string Status { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceDesc { get; set; }
        public string VClassCode { get; set; }
        public string VClassDesc { get; set; }
    }
}
