using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class AddressPointDTO
    {
        public long Id { get; set; }
        public string COUNTRY { get; set; }
        public string REGION { get; set; }
        public string SORT1 { get; set; }
        public string SORT2 { get; set; }
        public string MC_NAME1 { get; set; }
        public string MC_CITY1 { get; set; }
        public string MC_STREET { get; set; }
        public string ADDR_GROUP { get; set; }
        public string ADDRNUMBER { get; set; }
        public string NAME1 { get; set; }
        public string STREET { get; set; }
        public string CITY1 { get; set; }
        public string PERS_ADDR { get; set; }
        public string ETL_DATE { get; set; }
    }
}
