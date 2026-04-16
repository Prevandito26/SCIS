using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class NewAvailabilityMMDTO
    {
        public long Id { get; set; }
        public string UOM { get; set; }
        public string LVORM { get; set; }
        public string SAPMMNumber { get; set; }
        public string HeaderDescriptions { get; set; }
        public string MaterialGroup { get; set; }
        public string Deskripsi { get; set; }
        public string MSEHI { get; set; }
        public string ValuationClass { get; set; }
        public string JenisRequest { get; set; }
        public string PlantCode { get; set; }
        public string DetailDescriptions { get; set; }
    }
    public class AvailabilityMMDTO
    {
        public string MATNR { get; set; }
        public long Id { get; set; }
        public string MAKTG { get; set; }
        public string MEINS { get; set; }
        public string WERKS { get; set; }
        public string LVORM { get; set; }
    }
}
