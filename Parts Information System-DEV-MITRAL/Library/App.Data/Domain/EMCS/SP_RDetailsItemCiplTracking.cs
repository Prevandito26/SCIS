using System;
using System.ComponentModel.DataAnnotations;

namespace App.Data.Domain.EMCS
{
    public class SpRDetailsItemCiplTracking
    {
        [Key]
        /*
        public string CategoriItem { get; set; }
        public string RGNo { get; set; }
        public string ClNo { get; set; }
        public string SSNo { get; set; }
        public string SINo { get; set; }
        public string NOPEN { get; set; }
        */


        public string CiplNo { get; set; }
        public DateTime CiplDate { get; set; }
        public string CiplApprovalDate { get; set; }
        public string DescGoods { get; set; }
        public string Name { get; set; }
        public string PartNumber { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Currency { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Volume { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? NetWeight { get; set; }
        public string CaseNumber { get; set; }
        public string ItemType { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string PermanentTemporary { get; set; }
        public string SalesNonSales { get; set; }
        public string Type { get; set; }
        public string Remarks { get; set; }
        public string PICName { get; set; }
        public string PICApproverName { get; set; }
        public string Department { get; set; }
        public string Branch { get; set; }
        

    }
}
