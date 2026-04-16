using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using App.Data.DTO.PR;

namespace App.Data.DTO.IW
{
    public class TPOPCentralizedRequestParam
    {
        [JsonProperty("WarehousePIC")]
        public string WarehousePIC { get; set; }

        [JsonProperty("YardLeader")]
        public List<YardLeaderItem> YardLeader { get; set; }
    }

    public class YardLeaderItem
    {
        [JsonProperty("XUPJ")]
        public string XUPJ { get; set; }
    }

    public class TPOPCentralizedDocumentStatusHistory
    {
        [JsonProperty("Id")]
        public long Id { get; set; }

        [JsonProperty("Document_ID")]
        public int DocumentID { get; set; }

        [JsonProperty("Status")]
        public int Status { get; set; }

        [JsonProperty("Status_Description")]
        public string StatusDescription { get; set; }

        [JsonProperty("Created_Date")]
        public DateTime? CreatedDate { get; set; }

        [JsonProperty("Created_By")]
        public string CreatedBy { get; set; }

        [JsonProperty("Comment")]
        public string Comment { get; set; }

        [JsonProperty("Is_Active")]
        public bool? IsActive { get; set; }
    }

    public class TPOPCentralizedPricingDetail
    {
        [JsonProperty("Id")]
        public long Id { get; set; }

        [JsonProperty("Document_ID")]
        public int DocumentID { get; set; }

        [JsonProperty("Item_Code")]
        public string ItemCode { get; set; }

        [JsonProperty("Item_Description")]
        public string ItemDescription { get; set; }

        [JsonProperty("Quantity")]
        public decimal? Quantity { get; set; }

        [JsonProperty("Unit_Price")]
        public decimal? UnitPrice { get; set; }

        [JsonProperty("Total_Price")]
        public decimal? TotalPrice { get; set; }

        [JsonProperty("Tax_Rate")]
        public decimal? TaxRate { get; set; }

        [JsonProperty("Tax_Amount")]
        public decimal? TaxAmount { get; set; }

        [JsonProperty("Is_Active")]
        public bool? IsActive { get; set; }
    }

    public class TPOPCentralizedFiles
    {
        [JsonProperty("ID")]
        public long ID { get; set; }

        [JsonProperty("FileName")]
        public string FileName { get; set; }

        [JsonProperty("FileNameOri")]
        public string FileNameOri { get; set; }

        [JsonProperty("FileCategory")]
        public string FileCategory { get; set; }

        [JsonProperty("FileType")]
        public string FileType { get; set; }

        [JsonProperty("Url")]
        public string Url { get; set; }
    }

    public class TPOPCentralizedRequest
    {
        [JsonProperty("Document_ID")]
        public int DocumentID { get; set; }

        [JsonProperty("User_Id")]
        public string UserId { get; set; }

        [JsonProperty("DocumentNumber")] //Document_Number
        public string DocumentNumber { get; set; }

        [JsonProperty("Transaction_Type")]
        public string TransactionType { get; set; }

        [JsonProperty("Invoice_Number")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("Invoice_Date")]
        public DateTime? InvoiceDate { get; set; }

        [JsonProperty("Contract_Number")]
        public string ContractNumber { get; set; }

        [JsonProperty("GL_Account_Id")]
        public string GLAccountld { get; set; }

        [JsonProperty("Cost_Center_Id")]
        public string CostCenterld { get; set; }

        [JsonProperty("IO_Number_Id")]
        public string IONumberId { get; set; }

        [JsonProperty("Total_Amount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("Total_Amount_Tax")]
        public decimal? TotalAmountTax { get; set; }

        [JsonProperty("Status")]
        public int Status { get; set; }

        [JsonProperty("Status_Description")]
        public string StatusDescription { get; set; }

        [JsonProperty("Status_Description_Warehouse_PIC")]
        public string StatusDescriptionWarehousePIC { get; set; }

        [JsonProperty("Status_Description_Report")]
        public string StatusDescriptionReport { get; set; }

        [JsonProperty("Created_Date")]
        public DateTime? CreatedDate { get; set; }

        [JsonProperty("Created_By")]
        public string CreatedBy { get; set; }

        [JsonProperty("Updated_Date")]
        public DateTime? UpdatedDate { get; set; }

        [JsonProperty("Updated_By")]
        public string UpdatedBy { get; set; }

        [JsonProperty("Is_Active")]
        public bool? IsActive { get; set; }

        [JsonProperty("Faktur_Pajak_Number")]
        public string FakturPajakNumber { get; set; }

        [JsonProperty("Company_Name")]
        public string CompanyName { get; set; }

        [JsonProperty("Type_Send_Hard_Copy")]
        public int? TypeSendHardCopy { get; set; }

        [JsonProperty("Recipient_Name")]
        public string RecipientName { get; set; }

        [JsonProperty("AWB_Number")]
        public string AWBNumber { get; set; }

        [JsonProperty("Expedition_Service")]
        public string ExpeditionService { get; set; }

        [JsonProperty("Delivery_Date")]
        public DateTime? DeliveryDate { get; set; }

        [JsonProperty("Courier_Name")]
        public string CourierName { get; set; }

        [JsonProperty("Batch_ID")]
        public int? BatchID { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Clearing_Number")]
        public string ClearingNumber { get; set; }

        [JsonProperty("Clearing_Date")]
        public DateTime? ClearingDate { get; set; }

        [JsonProperty("Tax_Value")]
        public decimal? TaxValue { get; set; }

        [JsonProperty("Total_Amount_Base_Tax")]
        public decimal? TotalAmountBaseTax { get; set; }

        [JsonProperty("Wht_Tax")]
        public decimal? WhtTax { get; set; }

        [JsonProperty("Total_Amount_Wht_Tax")]
        public decimal? TotalAmountWhtTax { get; set; }

        [JsonProperty("Document_Status_History")]
        public List<TPOPCentralizedDocumentStatusHistory> DocumentStatusHistory { get; set; }

        [JsonProperty("Pricing_Detail")]
        public List<TPOPCentralizedPricingDetail> PricingDetail { get; set; }

        [JsonProperty("Invoice_Files")]
        public List<TPOPCentralizedFiles> InvoiceFiles { get; set; }
        [JsonProperty("BAST_Files")]
        public List<TPOPCentralizedFiles> BASTFiles { get; set; }
        [JsonProperty("Others_Files")]
        public List<TPOPCentralizedFiles> OthersFiles { get; set; }

        [JsonProperty("__PARAM__")]
        public TPOPCentralizedRequestParam __PARAM__ { get; set; }
    }

    public class TPOPCentralizedLog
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

    public class TPOPCentralizedEndpoint
    {         
        public string ApprovalUrl { get; set; }

        public string docNo { get; set; }

        public PRCentralizedLog log { get; set; }

        public string transactionStatus { get; set; }
        
    }
}
