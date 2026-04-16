using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW.Request
{
    public class BaseFilterRequest
    {
        public int Limit { get; set; }
        public int Offset { get; set; }
        public string Sort { get; set; }
        public string Order { get; set; }
        public int? Status { get; set; } 
        public int TabStatus { get; set; } // param.TabStatus is TabNumber in InvoiceRequestList, not files status enum
    }
}
