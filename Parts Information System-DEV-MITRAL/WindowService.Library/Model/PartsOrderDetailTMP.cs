namespace WindowService.Library.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("common.PartsOrderDetailTMP")]
    public partial class PartsOrderDetailTMP
    {
        [Key]
        public long DetailID { get; set; }

        public long PartsOrderID { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [Column(TypeName = "date")]
        public DateTime InvoiceDate { get; set; }

        [StringLength(30)]
        public string PrimPSO { get; set; }

        [StringLength(30)]
        public string CaseNo { get; set; }

        [StringLength(10)]
        public string PartsNumber { get; set; }

        [StringLength(10)]
        public string COO { get; set; }

        public int? InvoiceItemNo { get; set; }

        [StringLength(30)]
        public string PartsDescriptionShort { get; set; }

        public int? InvoiceItemQty { get; set; }

        [StringLength(50)]
        public string CustomerReff { get; set; }

        public decimal? PartGrossWeight { get; set; }

        [StringLength(50)]
        public string HSCode { get; set; }
        public decimal? ChargesDiscountAmount { get; set; }
        public decimal? ImportCharges { get; set; }

        [StringLength(5)]
        public string BECode { get; set; }

        [StringLength(3)]
        public string OrderCLSCode { get; set; }

        public int? Profile { get; set; }

        public decimal? UnitPrice { get; set; }

        public int? OMID { get; set; }

        public DateTime EntryDate { get; set; }

        public DateTime ModifiedDate { get; set; }

        [Required]
        [StringLength(20)]
        public string EntryBy { get; set; }

        [Required]
        [StringLength(20)]
        public string ModifiedBy { get; set; }

        public byte Status { get; set; }

        public DateTime? EmailDate { get; set; }

        [StringLength(50)]
        public string Source { get; set; }

        public int? HSID { get; set; }

        public int? PartsID { get; set; }

        public int? CommodityID { get; set; }

        public decimal? CoreDeposit { get; set; }

        public int? EmergencyServiceCharges { get; set; }

        public int? HandlingCharges { get; set; }

        public int? SortationCharges { get; set; }

        public int? FreightCharges { get; set; }

        public int? BO2Charges { get; set; }

        public int? DealerPickUpCharges { get; set; }

        public int? CustomerWaitingCharges { get; set; }

        public int? CustomerOvernightCharges { get; set; }

        public int? CESFee { get; set; }

        public int? CESServiceCharge { get; set; }

        public int? ColadingFee { get; set; }

        public int? PickPackFee { get; set; }

        public int? CustomerCollectCharges { get; set; }

        public int? LandedCost { get; set; }

        public int? MarketingDiscount { get; set; }

        public int? AccommodationFee { get; set; }

        public decimal? CHRG_DISC_AMT { get; set; }


    }
}
