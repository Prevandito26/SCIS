using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRItem")]

    public class PRItemDB
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public long PRHeaderId { get; set; }
        [StringLength(500)]
        public string AccountAssignment { get; set; }
        [StringLength(500)]
        public string ItemCategory { get; set; }
        [StringLength(500)]
        public string PurchasingGroup { get; set; }
        [StringLength(500)]
        public string CostCenter { get; set; }
        [StringLength(500)]
        public string GLAccount { get; set; }
        [StringLength(500)]
        public string PurchasingOrganization { get; set; }
        [StringLength(500)]
        public string MaterialNumber { get; set; }
        [StringLength(500)]
        public string UOM { get; set; }
        [StringLength(500)]
        public string ShortText { get; set; }
        [StringLength(500)]
        public string RTN { get; set; }
        [StringLength(500)]
        public string ActivityUnit { get; set; }
        [StringLength(500)]
        public string OrderIO { get; set; }
        [StringLength(500)]
        public string DescriptionItem { get; set; }
        [StringLength(500)]
        public string WBS { get; set; }
        [StringLength(500)]
        public string ValuationClass { get; set; }
        [StringLength(500)]
        public string MaterialGroup { get; set; }
        [StringLength(500)]
        public string ServiceNumber { get; set; }
        public DateTime? DeliveryDate { get; set; }
        [StringLength(500)]
        public string Currency { get; set; }
        [StringLength(500)]
        public string UnitPrice { get; set; }
        [StringLength(500)]
        public string Quantity { get; set; }
        [StringLength(500)]
        public string TotalPrice { get; set; }
        [StringLength(500)]
        public string SourceOfSupply { get; set; }
        [StringLength(500)]
        public string ADDRNUMBER { get; set; }
        [StringLength(500)]
        public string ItemText { get; set; }
        [StringLength(500)]
        public string ItemNote { get; set; } // Tambahan Desfara
        [StringLength(500)]
        public string PIR { get; set; }
        [StringLength(500)]
        public string SCTenderCode { get; set; } //Tambah Tender Code
        [StringLength(500)]
        public string IsDeleted { get; set; }
    }
}
