using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMReportFilterDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string MMStatus { get; set; }
        public string StatusWorkflow { get; set; }
        public string Purchasing { get; set; }
        public string MaterialGroup { get; set; }
        public string UOM { get; set; }
        public string Valuation { get; set; }
        public string GL { get; set; }
        public string MaterialDescription { get; set; }
        public string PlantCode { get; set; }
        public string MaterialCategory { get; set; }

        
    }
}
