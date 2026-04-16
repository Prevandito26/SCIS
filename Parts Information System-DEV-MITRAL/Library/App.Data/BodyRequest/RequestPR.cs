using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.BodyRequest
{
    public class CompleteRequest
    {
        public RequestPR ObjectData { get; set; }
        public string FormData { get; set; }
    }

    public class RequestPRDB
    {
        public string PRNumber { get; set; }
        public string HeaderNote { get; set; }
        public string PRType { get; set; }
    }

    public class RequestPR
    {
        public string prNumber { get; set; }
        public string headerNote { get; set; }
        public string prType { get; set; }
        public List<PRItem> items { get; set; }
        public string CustomerDataActivity { get; set; }
        public string PlantID { get; set; }
        public string IFRS16ContractNumber { get; set; }
        public string PRDescription { get; set; }
        public string PRPurpose { get; set; }
        public string DeliveryAddress { get; set; }
        public string TotalLine { get; set; }
        public string RequestDate { get; set; }
        public string SNEmployee { get; set; }
        public string RequestName { get; set; }
        public string Email { get; set; }
        public string DepartementBranch { get; set; }
        public string BusinessArea { get; set; }
        public string NoteForInternal { get; set; }
        public string NoteForVendor { get; set; }
        public string StorageLocation { get; set; }
        public string Attactement { get; set; }
        public string ApprovalStatus { get; set; }
        public string TotalAmount { get; set; }
        public string UploadedFilename { get; set; }
        public string rejectNote { get; set; }
        public string EUSNEmployee { get; set; }
        public string EURequestName { get; set; }
        public string EUEmail { get; set; }
        public string EUDepartementBranch { get; set; }
        public string EUBusinessArea { get; set; }
        public string GLAccount { get; set; }
        public string PayloadSAP { get; set; }
    }

    public class PRItem
    {
        public string accountAssignment { get; set; }
        public string itemCategory { get; set; }
        public string portalSequence { get; set; }
        public string material { get; set; }
        public string shortText { get; set; }
        public string descriptionItem { get; set; }
        public string currency { get; set; }
        public string unitOfMeasure { get; set; }
        public string deliveryDate { get; set; }
        public string materialGroup { get; set; }
        public string plant { get; set; }
        public string purchasingGroup { get; set; }
        public string purchasingOrganization { get; set; }
        public string requestedBy { get; set; }
        public string trackingNumber { get; set; }
        public string serviceNo { get; set; }
        public string quantity { get; set; }
        public string grossPrice { get; set; }
        public string glAccount { get; set; }
        public string costCenter { get; set; }
        public string order { get; set; }
        public string vendorMaterialNumber { get; set; }
        public string itemText { get; set; }
        public string itemNote { get; set; } // Tambahan Desfara
        public string fixedVendor { get; set; }
        public string wbsElement { get; set; }
        public string deleteIndicator { get; set; }
        public string activityUnit { get; set; }
        public string valuationClass { get; set; }
        public string totalPrice { get; set; }
        public string sourceOfSupply { get; set; }
        public long? idItems { get; set; }
        public string ADDRNUMBER { get; set; }
        public string PIR { get; set; }
        public string SCTenderCode { get; set; } //Tambah Tender Code
        public string IsDeleted { get; set; }
        public List<PRItemDist> ItemDist { get; set; }
    }
    // FAIZ FERNANDA
    public class PRItemDist
    {
        public long Id { get; set; }
        public long PRItemId { get; set; }
        public string ItemNo { get; set; }
        public string ItemLine { get; set; }
        public string ItemSerialNo { get; set; }
        public string GLAccountDist { get; set; }
        public string CostCenterDist { get; set; }
        public string ProfitCenter { get; set; }
        public string BusinessArea { get; set; }
        public string COArea { get; set; }
        public string OrderDist { get; set; }
        public string WBSDist { get; set; }
        public double QtyDist { get; set; }
        public string FlagType { get; set; }
    }
    // FAIZ FERNANDA
    public class ItemDistribution
    {
        public string itmNo { get; set; }
        public string serialNoItem { get; set; }
        public string qtyDivItem { get; set; }
        public string glAccountDist { get; set; }
        public string businessArea { get; set; }
        public string coArea { get; set; }
        public string profitCenter { get; set; }
        public string costCenterDist { get; set; }
        public string orderDist { get; set; }
        public string wbsElementDist { get; set; }
    }

    public class NewPRItem
    {
        public string itemNo { get; set; }
        public string accountAssignment { get; set; }
        public string itemCategory { get; set; }
        public string material { get; set; }
        public string qtyItem { get; set; }
        public string grossPriceItem { get; set; }
        public string shortText { get; set; }
        public string itemNote { get; set; } // Tambahan Desfara
        public string SCTenderCode { get; set; } //Tambah Tender Code
        public string unitOfMeasure { get; set; }
        public string currency { get; set; }
        public string deliveryDate { get; set; }
        public string materialGroup { get; set; }
        public string plant { get; set; }
        public string purchasingGroup { get; set; }
        public string purchasingOrganization { get; set; }
        public string requestedBy { get; set; }
        public string trackingNumber { get; set; }
        public string vendorMaterialNumber { get; set; }
        public string itemText { get; set; }
        public string fixedVendor { get; set; }
        public string infoRec { get; set; }
        public string address { get; set; }
        public string multiAccAssmnt { get; set; }
        public string deleteIndicator { get; set; }
        public List<ItemDistribution> items_distribution { get; set; }
    }

    public class ServicesDistribution
    {
        public string servItemNo { get; set; }
        public string servLine { get; set; }
        public string serialNoServ { get; set; }
        public string qtyDivServ { get; set; }
    }

    public class NewPRService
    {
        public string ServiceItemNo { get; set; }
        public string serviceLine { get; set; }
        public string serviceNo { get; set; }
        public string quantity { get; set; }
        public string grossPrice { get; set; }
        public string multiService { get; set; }
        public List<ServicesDistribution> servicesDistrib { get; set; }
    }

    public class PayloadPR
    {
        public string prNumber { get; set; }
        public string headerNote { get; set; }
        public string prType { get; set; }
        public List<NewPRItem> items { get; set; }
        public List<NewPRService> services { get; set; }
    }
 
    public class PRItemDistData
    {
        public long Id { get; set; }
        public long PRItemId { get; set; }
        public string ItemNo { get; set; }
        public string ItemLine { get; set; }
        public string ItemSerialNo { get; set; }
        public string GLAccountDist { get; set; }
        public string CostCenterDist { get; set; }
        public string ProfitCenter { get; set; }
        public string BusinessArea { get; set; }
        public string COArea { get; set; }
        public string OrderDist { get; set; }
        public string WBSDist { get; set; }
        public double QtyDist { get; set; }
        public string FlagType { get; set; }
    }

    public class ShowPRItem
    {
        public string accountAssignment { get; set; }
        public string itemCategory { get; set; }
        public string portalSequence { get; set; }
        public string material { get; set; }
        public string shortText { get; set; }
        public string descriptionItem { get; set; }
        public string currency { get; set; }
        public string unitOfMeasure { get; set; }
        public string deliveryDate { get; set; }
        public string materialGroup { get; set; }
        public string plant { get; set; }
        public string purchasingGroup { get; set; }
        public string purchasingOrganization { get; set; }
        public string requestedBy { get; set; }
        public string trackingNumber { get; set; }
        public string serviceNo { get; set; }
        public string quantity { get; set; }
        public string grossPrice { get; set; }
        public string glAccount { get; set; }
        public string costCenter { get; set; }
        public string order { get; set; }
        public string vendorMaterialNumber { get; set; }
        public string itemText { get; set; }
        public string fixedVendor { get; set; }
        public string wbsElement { get; set; }
        public string deleteIndicator { get; set; }
        public string activityUnit { get; set; }
        public string valuationClass { get; set; }
        public string totalPrice { get; set; }
        public string sourceOfSupply { get; set; }
        public long? idItems { get; set; }
        public string ADDRNUMBER { get; set; }
        public string PIR { get; set; }
        public string IsDeleted { get; set; }
        public string PRItemDistData { get; set; }
    }

}
