using System;

namespace App.Data.DTO.IW
{
    public class PricingDetailDTO
    {
        public int PricingDetailId { get; set; }
        public int? DocumentId { get; set; }
        public string Description { get; set; }
        public int? Qty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public string IONumber { get; set; }
        public string GLAccount { get; set; }
        public string CostCenter { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}