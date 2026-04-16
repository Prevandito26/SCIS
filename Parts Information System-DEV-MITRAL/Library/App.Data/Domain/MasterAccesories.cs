using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain
{
    public class MasterAccesories
    {
        public Int64 ID { get; set; }
        public Int64 HeaderId { get; set; }
        public string SerialNumber { get; set; }
        public string AccesoriesName { get; set; }
        public bool IsActive { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public Int32 Qty { get; set; }
    }
}
