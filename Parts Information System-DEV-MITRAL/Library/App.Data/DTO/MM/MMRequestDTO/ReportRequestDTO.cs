using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM.MMRequestDTO
{
    public class ReportRequestDTO
    {
        public string CodeWorkflowStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string MMStatus { get; set; }
        public string StatusWorkflow { get; set; }
        //public string CreatedBy { get; set; }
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
