using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class SKA1DTO
    {
        public long Id { get; set; }
        public string KTOPL { get; set; }
        public string SAKNR { get; set; }
        public string XBILK { get; set; }
        public string SAKAN { get; set; }
        public DateTime ERDAT { get; set; }
        public string ERNAM { get; set; }
        public string KTOKS { get; set; }
    }
    public class ViewSKA1DTO
    {
        public long Id { get; set; }
        public string KTOPL { get; set; }
        public string SAKNR { get; set; }
        public string XBILK { get; set; }
        public string SAKAN { get; set; }
        public string ERDAT { get; set; }
        public string ERNAM { get; set; }
        public string KTOKS { get; set; }
    }
}
