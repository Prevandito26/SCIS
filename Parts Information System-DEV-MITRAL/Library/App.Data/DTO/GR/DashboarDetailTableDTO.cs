using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class DashboarDetailTableDTO
    {
        public string PONumber { get; set; }
        public string PODate { get; set; }
        public string DeliveryDate { get; set; }
        public string Shipment { get; set; }
        public string GRSANumber { get; set; }
        public string PRNumber { get; set; }
        public string ItemDesc { get; set; }
        public string POLine { get; set; }
        public string QtyPO { get; set; }
        public string TotalPrice { get; set; }
        public string QtyGR { get; set; }
        public string TotalPriceGR { get; set; }
        public string Requestor { get; set; }
        public string VendorName { get; set; }
        public string VendorNPWP { get; set; } // zenitlaena 260225
        public string GRSAProgress { get; set; }
        public string Dept { get; set; }
        public string AvgScore { get; set; }
        public string Quality { get; set; }
        public string Delivery { get; set; }
        public string PriceCompetitiveness { get; set; }
        public string VendorResponseTime { get; set; }
        public string SafetyCompliance { get; set; }
        public string RequestorBsArea { get; set; }
        public string PlantID { get; set; }
        public string VendorId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string IsCancel { get; set; }
        public int? LeadTime { get; set; }
    }
}
