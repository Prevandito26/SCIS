using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain
{

    [Table("dbo.SMRequestDetail")]
    public class SMRequestDetail
    {
        [Key]
        [Required]
        public string RequestNumber { get; set; }
        public string ItemCategoryGroup { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string SMType { get; set; }
        public string AuthorizationGroup { get; set; }
        public string DistrChanel { get; set; }
        public string UOM { get; set; }
        public string TaxData { get; set; }
        public string Extend { get; set; }
       // public string ServiceCategory { get; set; }
        public string ServiceCat { get; set; }
        public string FileNames { get; set; }
        public string MaterialCategory { get; set; }
        public string FileUrl { get; set; }

        public string SerialNumber { get; set; }
        public string Manufacturer { get; set; }
        public string LoadingGrp { get; set; }
        public string TransGrp { get; set; }
        public string Batch { get; set; }
        public string Availabilitys { get; set; }
        public string ServiceGroup { get; set; }
        public string SRPType { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }
        public string ServiceDesc { get; set; }
        public string SalesOrg { get; set; }
        public string ProfitCentre { get; set; }
        public string WarehouseNumber { get; set; }
        public string Purpose { get; set; }
        public string ExternalManufacturer { get; set; }
        public string MaterialDescription { get; set; }
        public string ValuationClass { get; set; }
        public string AcctAssmtGrpMat { get; set; }

        public string IndustrySector { get; set; }
        public string StoredLocation { get; set; }
        public string ProdHierarchy { get; set; }
        public string AdditionalText { get; set; }
        public string PurposeModify { get; set; }
        public string PurposeDeletion { get; set; }
        public string PurposeUnDeletion { get; set; }
    }
}
