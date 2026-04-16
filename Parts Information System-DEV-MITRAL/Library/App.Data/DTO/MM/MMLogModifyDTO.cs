using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMLogModifyDTO
    {
        public long LogModifyId { get; set; }
        public string Datas { get; set; }
        public string RequestNumber { get; set; }

        public DateTime LogDated { get; set; }
        public string LoggedBy { get; set; }
    }
}
