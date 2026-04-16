using App.Data.BodyRequest;
using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace App.Data.DTO.PR
{
    public class PRCentralizedRequestParam
    {
        [JsonProperty("PurchasingGroup")]
        public string PurchasingGroup { get; set; }

        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("Conversion_Rate")]
        public string ConversionRate { get; set; }

        [JsonProperty("EndUser")]
        public string EndUser { get; set; }

        [JsonProperty("IsReviseAmount")]
        public int? IsReviseAmount { get; set; }

        [JsonProperty("IsModify")]
        public int? IsModify { get; set; }
    }

    public class PRCentralizedPRItem
    {
        [JsonProperty("Id")]
        public long Id { get; set; }

        [JsonProperty("PR_Header_Id")]
        public long PRHeaderId { get; set; }

        [JsonProperty("Account_Assignment")]
        public string AccountAssignment { get; set; }

        [JsonProperty("Account_Assignment_Text")]
        public string AccountAssignmentText { get; set; }

        [JsonProperty("Item_Category")]
        public string ItemCategory { get; set; }

        [JsonProperty("Item_Category_Text")]
        public string ItemCategoryText { get; set; }

        [JsonProperty("Purchasing_Group")]
        public string PurchasingGroup { get; set; }

        [JsonProperty("Cost_Center")]
        public string CostCenter { get; set; }

        [JsonProperty("GL_Account")]
        public string GLAccount { get; set; }

        [JsonProperty("Purchasing_Organization")]
        public string PurchasingOrganization { get; set; }

        [JsonProperty("Purchasing_Organization_Text")]
        public string PurchasingOrganizationText { get; set; }

        [JsonProperty("Material_Number")]
        public string MaterialNumber { get; set; }

        [JsonProperty("UOM")]
        public string UOM { get; set; }

        [JsonProperty("UOM_Text")]
        public string UOMText { get; set; }

        [JsonProperty("Short_Text")]
        public string ShortText { get; set; }

        [JsonProperty("RTN")]
        public string RTN { get; set; }

        [JsonProperty("Activity_Unit")]
        public string ActivityUnit { get; set; }

        [JsonProperty("Order_IO")]
        public string OrderIO { get; set; }

        [JsonProperty("Description_Item")]
        public string DescriptionItem { get; set; }

        [JsonProperty("WBS")]
        public string WBS { get; set; }

        [JsonProperty("Valuation_Class")]
        public string ValuationClass { get; set; }

        [JsonProperty("Valuation_Class_Text")]
        public string ValuationClassText { get; set; }

        [JsonProperty("Material_Group")]
        public string MaterialGroup { get; set; }

        [JsonProperty("Service_Number")]
        public string ServiceNumber { get; set; }

        [JsonProperty("Delivery_Date")]
        public DateTime? DeliveryDate { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("Unit_Price")]
        public string UnitPrice { get; set; }

        [JsonProperty("Quantity")]
        public string Quantity { get; set; }

        [JsonProperty("Total_Price")]
        public string TotalPrice { get; set; }

        [JsonProperty("Source_Of_Supply")]
        public string SourceOfSupply { get; set; }

        [JsonProperty("ADDR_NUMBER")]
        public string ADDRNUMBER { get; set; }

        [JsonProperty("Item_Text")]
        public string ItemText { get; set; }

        [JsonProperty("PIR")]
        public string PIR { get; set; }

        [JsonProperty("PIR_Text")]
        public string PIRText { get; set; }

        [JsonProperty("Is_Deleted")]
        public string IsDeleted { get; set; }

        [JsonProperty("Is_Material")]
        public bool IsMaterial { get; set; }

        [JsonProperty("Is_Service")]
        public bool IsService { get; set; }

        [JsonProperty("Item_Dist")]
        public List<PRCentralizedItemDist> ItemDist { get; set; }

        [JsonProperty("ItemNote")]
        public string ItemNote { get; set; }

        [JsonProperty("SCTenderCode")]
        public string SCTenderCode { get; set; }
    }
   
    public class PRCentralizedItemDist
    {
        [JsonProperty("Id")]
        public long Id { get; set; }

        [JsonProperty("PR_Item_Id")]
        public long PRItemId { get; set; }

        [JsonProperty("Item_No")]
        public string ItemNo { get; set; }

        [JsonProperty("Item_Line")]
        public string ItemLine { get; set; }

        [JsonProperty("Item_Serial_No")]
        public string ItemSerialNo { get; set; }

        [JsonProperty("GL_Account_Dist")]
        public string GLAccountDist { get; set; }

        [JsonProperty("GL_Account_Dist_Text")]
        public string GLAccountDistText { get; set; }

        [JsonProperty("Cost_Center_Dist")]
        public string CostCenterDist { get; set; }

        [JsonProperty("Cost_Center_Dist_Text")]
        public string CostCenterDistText { get; set; }

        [JsonProperty("Profit_Center")]
        public string ProfitCenter { get; set; }

        [JsonProperty("Business_Area")]
        public string BusinessArea { get; set; }

        [JsonProperty("CO_Area")]
        public string COArea { get; set; }

        [JsonProperty("Order_Dist")]
        public string OrderDist { get; set; }

        [JsonProperty("WBS_Dist")]
        public string WBSDist { get; set; }

        [JsonProperty("Qty_Dist")]
        public double QtyDist { get; set; }

        [JsonProperty("Flag_Type")]
        public string FlagType { get; set; }
    }

    public class PRCentralizedRequest
    {
        [JsonProperty("Id")]
        public long Id { get; set; }

        [JsonProperty("PR_Number")]
        public string PrNumber { get; set; }

        [JsonProperty("Header_Note")]
        public string HeaderNote { get; set; }

        [JsonProperty("PR_Type")]
        public string PrType { get; set; }

        [JsonProperty("PR_Type_Text")]
        public string PrTypeText { get; set; }

        [JsonProperty("PR_Number_SAP")]
        public string PrNumberSAP { get; set; }

        [JsonProperty("Customer_Data_Activity")]
        public string CustomerDataActivity { get; set; }

        [JsonProperty("Plant_ID")]
        public string PlantID { get; set; }

        [JsonProperty("Plant_ID_Text")]
        public string PlantIDText { get; set; }

        [JsonProperty("IFRS16_Contract_Number")]
        public string IFRS16ContractNumber { get; set; }

        [JsonProperty("PR_Description")]
        public string PRDescription { get; set; }

        [JsonProperty("PR_Purpose")]
        public string PRPurpose { get; set; }

        [JsonProperty("Delivery_Address")]
        public string DeliveryAddress { get; set; }

        [JsonProperty("Total_Line")]
        public string TotalLine { get; set; }

        [JsonProperty("Request_Date")]
        public DateTime? RequestDate { get; set; }

        [JsonProperty("SN_Employee")]
        public string SNEmployee { get; set; }

        [JsonProperty("Request_Name")]
        public string RequestName { get; set; }

        [JsonProperty("Email")]
        public string Email { get; set; }

        [JsonProperty("Departement_Branch")]
        public string DepartementBranch { get; set; }

        [JsonProperty("Business_Area")]
        public string BusinessArea { get; set; }

        [JsonProperty("Note_For_Internal")]
        public string NoteForInternal { get; set; }

        [JsonProperty("Note_For_Vendor")]
        public string NoteForVendor { get; set; }

        [JsonProperty("Storage_Location")]
        public string StorageLocation { get; set; }

        [JsonProperty("Attactement")]
        public string Attactement { get; set; }

        [JsonProperty("Approval_Status")]
        public string ApprovalStatus { get; set; }

        [JsonProperty("Uploaded_Filename")]
        public string UploadedFilename { get; set; }

        [JsonProperty("FileUrl")]
        public string FileUrl { get; set; }

        [JsonProperty("SAP_Error")]
        public string SAPError { get; set; }

        [JsonProperty("Total_Amount")]
        public string TotalAmount { get; set; }

        [JsonProperty("Last_Approval_Date")]
        public DateTime? LastApprovalDate { get; set; }

        [JsonProperty("Is_Deleted")]
        public bool? IsDeleted { get; set; }

        [JsonProperty("Modified_Date")]
        public DateTime? ModifiedDate { get; set; }

        [JsonProperty("Modified_By")]
        public string ModifiedBy { get; set; } = string.Empty;

        [JsonProperty("EU_SN_Employee")]
        public string EUSNEmployee { get; set; }

        [JsonProperty("EU_Request_Name")]
        public string EURequestName { get; set; }

        [JsonProperty("EU_Email")]
        public string EUEmail { get; set; }

        [JsonProperty("EU_Departement_Branch")]
        public string EUDepartementBranch { get; set; }

        [JsonProperty("EU_Business_Area")]
        public string EUBusinessArea { get; set; }

        [JsonProperty("GL_Account")]
        public string GLAccount { get; set; }

        [JsonProperty("IsReviseAmount")]
        public int? IsReviseAmount { get; set; }

        [JsonProperty("IsModify")]
        public int? IsModify { get; set; }

        [JsonProperty("Items")]
        public List<PRCentralizedPRItem> Items { get; set; }

        [JsonProperty("__PARAM__")]
        public PRCentralizedRequestParam __PARAM__ { get; set; }
    }

    public class PRCentralizedLog
    {
        [JsonProperty("Role_Name")]
        public string Role_Name { get; set; }

        [JsonProperty("PIC_User")]
        public string PIC_User { get; set; }

        [JsonProperty("PIC_Name")]
        public string PIC_Name { get; set; }

        [JsonProperty("PIC_Email")]
        public string PIC_Email { get; set; }

        [JsonProperty("Position")]
        public string Position { get; set; }

        [JsonProperty("Approval_Status")]
        public string Approval_Status { get; set; }

        [JsonProperty("Comment")]
        public string Comment { get; set; }

        [JsonProperty("Entry_Date")]
        public DateTime Entry_Date { get; set; }
    }

    public class PRCentralizedEndpoint
    {
        public string ApprovalUrl { get; set; }

        public string docNo { get; set; }

        public List<PRCentralizedLog> log { get; set; }

        public string transactionStatus { get; set; }
    }
}
