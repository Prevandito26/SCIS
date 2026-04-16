using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class POItemDTO
    {
        public long Id { get; set; }
        public long IdItem { get; set; }
        public long IdRequest { get; set; }
        public long? IdPO { get; set; }
        public long? IdPR { get; set; }
        public string PO_Number { get; set; }
        public string PR_Number { get; set; }
        public string POItem { get; set; }
        public string PRItem { get; set; }
        public string MATNR { get; set; }
        public string SRVPOS { get; set; }
        public string ItemDescription { get; set; }
        public string Qty { get; set; }
        public double? QtySAP { get; set; }
        public double? QtyService { get; set; }
        public string UoM { get; set; }
        public string Currency { get; set; }
        public string PricePerUom { get; set; }
        public string SubTotal { get; set; }
        public string Destination { get; set; }
        public string User { get; set; }
        public string Position { get; set; }
        public string Status { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryType { get; set; }
        public string ETD { get; set; }
        public string ATD { get; set; }
        public string ATA { get; set; }
        public string ETA { get; set; }
        public string Notes { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string GRNo { get; set; }
        public string GRDate { get; set; }
        public string GRPostingDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public string BranchOrderEmail { get; set; }
        public bool? IsPartial { get; set; }
        public int? QtyPartialId { get; set; }
        public bool? isDeleteSAP { get; set; }
        public bool? Freetax { get; set; }
        public string VendorName { get; set; }
        public string Requestor { get; set; }
        public double? Percentage { get; set; }
        public double? QtyGR { get; set; }
        public double? QtyGRCancel { get; set; }
        public decimal? TotalPrice { get; set; }
        public string POType { get; set; }
        public string PurchasingDocType { get; set; }
        public string InboundNumber { get; set; }
        public string InboundItem { get; set; }
        public string IsGR { get; set; }
        public double? Performance { get; set; }

        // start zenitlaena 2622011618
        public int TotalBAST { get; set; }

        // end zenitlaena 2622011618
    }
}
