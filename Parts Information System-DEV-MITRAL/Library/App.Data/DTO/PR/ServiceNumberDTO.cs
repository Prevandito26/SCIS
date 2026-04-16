using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class ServiceNumberDTO
    {
        public string ASNUM { get; set; }
        public string ASKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
        public string BKLAS { get; set; }
        public string BKBEZ { get; set; }
    }
}
