using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class SMRequestTrend
    {
        public int YearMonth { get; set; }
        public int TotalSMReq { get; set; }
    }
}
