using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM.MMRequestDTO
{
    public class RejectRequestDTO
    {
        public string RequestNumber { get; set; }
        public string Reason { get; set; }

    }
    public class RejectRequestNonRequestDTO
    {
        public string TypeRequest { get; set; }
        public string RequestNumber { get; set; }
        public string Reason { get; set; }
        public string MATNR { get; set; }
        public string Purpose { get; set; }
        public string MaterialGroup { get; set; }
        public string MaterialDescription { get; set; }
        public string ValuationClass { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string UOM { get; set; }
        public string RequestorEmail { get; set; }

    }
}
