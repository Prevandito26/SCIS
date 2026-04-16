using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMSAPLogDTO
    {
        public long LogID { get; set; }
        public long TipeRequest { get; set; }
        public string Env { get; set; }
        public string UrlSAP { get; set; }
        public bool isError { get; set; }
        public string Messagess { get; set; }
        public string Payload { get; set; }
        public string RequestNumber { get; set; }
        public DateTime LogDated { get; set; }
        public string PayloadReturn { get; set; }

    }
}
