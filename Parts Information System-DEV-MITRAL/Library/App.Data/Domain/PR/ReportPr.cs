using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.PR
{
    [Table("dbo.ReportPr")]
    public class ReportPr
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string PrStatus { get; set; }
        public string SAPStatus { get; set; }
        public string EUSNEmployee { get; set; }
        public string EURequestName { get; set; }
        public string EUBusinessArea { get; set; }
        public string EUDepartementBranch { get; set; }
        public string PlantID { get; set; }
        public string PlantDescription { get; set; }
        public string PurchasingGroup { get; set; }
        public string PurchasingGroupDescription { get; set; }
        public string PurchasingOrganization { get; set; }
        public string PurchasingOrganizationDescription { get; set; }
        public string PRNumber { get; set; }
        public string PrNumberSAP { get; set; }
        public string PrType { get; set; }
        public string PrTypeDescription { get; set; }
        public DateTime? RequestDate { get; set; }
        public string SNEmployee { get; set; }
        public string RequestName { get; set; }
        public DateTime? LastApprovalDate { get; set; }
        public string MaterialGroup { get; set; }
        public string MaterialGroupDescription { get; set; }
        public string MM_SM_Number { get; set; }
        public string DescriptionItem { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string Currency { get; set; }
        public string UnitPrice { get; set; }
        public string TotalPrice { get; set; }
        public string Nakisa { get; set; }
        public string AccountAssignment { get; set; }
        public string AccountAssignmentDescription { get; set; }
        public string ItemCategory { get; set; }
        public string ValuationClass { get; set; }
        public string ValuationClassDescription { get; set; }
        public string GLAccount { get; set; }
        public string GLAccountDescription { get; set; }
        public string RTN { get; set; }
        public string DeliveryAddress { get; set; }
        public string SourceOfSupply { get; set; }
        public string SourceOfSupplyDescription { get; set; }
        public string SNEmployee1 { get; set; }
        public string Name1 { get; set; }
        public DateTime? Date1 { get; set; }
        public int? LeadTime1 { get; set; }
        public string SNEmployee2 { get; set; }
        public string Name2 { get; set; }
        public DateTime? Date2 { get; set; }
        public int? LeadTime2 { get; set; }
        public string SNEmployee3 { get; set; }
        public string Name3 { get; set; }
        public DateTime? Date3 { get; set; }
        public int? LeadTime3 { get; set; }
        public string SNEmployee4 { get; set; }
        public string Name4 { get; set; }
        public DateTime? Date4 { get; set; }
        public int? LeadTime4 { get; set; }
        public string SNEmployee5 { get; set; }
        public string Name5 { get; set; }
        public DateTime? Date5 { get; set; }
        public int? LeadTime5 { get; set; }
        public string SNEmployee6 { get; set; }
        public string Name6 { get; set; }
        public DateTime? Date6 { get; set; }
        public int? LeadTime6 { get; set; }
        public string SNEmployee7 { get; set; }
        public string Name7 { get; set; }
        public DateTime? Date7 { get; set; }
        public int? LeadTime7 { get; set; }
        public string SNEmployee8 { get; set; }
        public string Name8 { get; set; }
        public DateTime? Date8 { get; set; }
        public int? LeadTime8 { get; set; }
    }
}
