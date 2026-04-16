using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class PRItemDTO
    {
        public long Id { get; set; }
        public long PRHeaderId { get; set; }
        public string AccountAssignment { get; set; }
        public string ItemCategory { get; set; }
        public string PurchasingGroup { get; set; }
        public string CostCenter { get; set; }
        public string GLAccount { get; set; }
        public string PurchasingOrganization { get; set; }
        public string MaterialNumber { get; set; }
        public string UOM { get; set; }
        public string ShortText { get; set; }
        public string RTN { get; set; }
        public string ActivityUnit { get; set; }
        public string OrderIO { get; set; }
        public string DescriptionItem { get; set; }
        public string WBS { get; set; }
        public string ValuationClass { get; set; }
        public string MaterialGroup { get; set; }
        public string ServiceNumber { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Currency { get; set; }
        public string UnitPrice { get; set; }
        public string Quantity { get; set; }
        public string TotalPrice { get; set; }
        public string SourceOfSupply { get; set; }
        public string ADDRNUMBER { get; set; }
        public string ItemText { get; set; }
        public string ItemNote { get; set; } // Tambahan Desfara
        public string PIR { get; set; }
        public string SCTenderCode { get; set; } //Tambah Tender Code
        public string IsDeleted { get; set; }
        public long Line { get; set; }
        public string PRItemDistData { get; set; }
        public string CostCenterDist { get; set; }
        public string GLAccountDist { get; set; }
    }
}
