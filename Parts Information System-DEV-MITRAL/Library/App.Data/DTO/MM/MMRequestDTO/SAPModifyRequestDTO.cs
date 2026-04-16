using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM.MMRequestDTO
{
    public class SAPModifyRequestDTO
    {
        public long MarcId { get; set; }
        public string MATNR { get; set; }
        public string MaterialDescription { get; set; }
        public string MaterialGroup { get; set; }
        public string ValuationClass { get; set; }
        public string Plant { get; set; }
        public string UOM { get; set; }
        public string ModifyReason { get; set; }
        
    }

    public class SAPModifyRemoveDTO
    {
        public string MATNR { get; set; }
     public string BWKEY { get; set; }

    }
}
