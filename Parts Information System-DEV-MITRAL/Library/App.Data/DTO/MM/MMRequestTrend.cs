using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMRequestTrend
    {
        public int YearMonth { get; set; }
        public int TotalMMReq { get; set; }
    }
}
