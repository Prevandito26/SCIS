using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class RTNDTO
    {
        public long Id { get; set; }
        public string BEDNR { get; set; }
        public string BSART { get; set; } // UPDATE 28 01 2026 GETRTN
    }
}
