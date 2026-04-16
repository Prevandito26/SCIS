using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SKATDTO
    {
        public long Id { get; set; }
        public string SPRAS { get; set; }
        public string KTOPL { get; set; }
        public string SAKNR { get; set; }
        public string TXT20 { get; set; }
        public string TXT50 { get; set; }
        public string MCOD1 { get; set; }
        public DateTime ETL_DATE { get; set; }
    }
}
