using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class MaterialNumberDTO
    {
        public string MATNR { get; set; }
        public string MAKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
        public string MSEHI { get; set; }
        public string BKLAS { get; set;}
        public string BWKEY { get; set; }
        public string BKBEZ { get; set; }
    }
}
