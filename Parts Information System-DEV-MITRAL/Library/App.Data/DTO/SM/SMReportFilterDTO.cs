using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class SMReportFilterDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SMStatus { get; set; }
        public string StatusWorkflow { get; set; }
        public string Purchasing { get; set; }
        public string ServiceGroup { get; set; }
        public string UOM { get; set; }
        public string Valuation { get; set; }
        public string GL { get; set; }
        public string ServiceDescription { get; set; }
        public string PlantCode { get; set; }
        public string ServiceCategory { get; set; }

        
    }
}
