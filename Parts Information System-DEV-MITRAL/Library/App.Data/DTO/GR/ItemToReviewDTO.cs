using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class ItemToReviewDTO
    {
        public long IdPO { get; set; }
        public long IdRequest { get; set; }
        public long IdItem { get; set; }
        public long IdPR { get; set; }
        public string PO_Number { get; set; }
        public string POItem { get; set; }
        public long? LineItem { get; set; }
        public string POType { get; set; }
        public string SRVPOS { get; set; }
        public string MATNR { get; set; }
        public string ItemDescription { get; set; }
        public double? Qty { get; set; }
        public string UoM { get; set; }
        public double? ACT_Qty { get; set; }
        public double? GrossPrice { get; set; }
        public string Currency { get; set; }
        public string InboundNumber { get; set; }
        public int? InboundItem { get; set; }
        public string PurchasingDocType { get; set; }
    }
}
