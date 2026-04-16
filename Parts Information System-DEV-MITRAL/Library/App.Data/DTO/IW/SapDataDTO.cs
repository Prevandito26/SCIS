using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class SapDataDTO
    {
        public string InvoiceNumber { get; set; }
        public DateTime ClearingDate { get; set; }
        public string ClearingNo { get; set; }
    }
}
