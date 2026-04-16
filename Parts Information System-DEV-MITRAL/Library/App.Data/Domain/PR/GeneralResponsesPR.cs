using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.PR;
using App.Data.DTO.EMP;
using System.Security.Cryptography.X509Certificates;
using System.ComponentModel.DataAnnotations;
using App.Data.Domain.IW;
using App.Data.DTO.IW;

namespace App.Data.Domain.PR
{
    public class GeneralResponsesPR
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public GeneralContentPR Data { get; set; }

    }

    public class GeneralContentPR
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public string DataAPI { get; set; }
        public List<PRHeaderDB> GetPRHeaderData { get; set; }
        public List<PRItemDB> GetPRItemsData { get; set; }
        public List<PRItemDTO> GetPRItemData { get; set; }
        public List<PurchaseRequestTypeDTO> ListPurchaseRequestType { get; set; }
        public List<AccountAssignmentDTO> ListAccountAssignment { get; set; }
        public List<PlantIDDTO> ListPlantID { get; set; }
        public List<PurchasingGroupDTO> ListPurchasingGroup { get; set; }
        public List<PurchasingOrganizationDTO> ListPurchasingOrganization { get; set; }
        public List<MaterialGroupDTO> ListMaterialGroup { get; set; }
        public List<OrderIODTO> ListOrderIO { get; set; }
        public List<ValuationClassDTO> ListValuationClass { get; set; }
        public List<ItemCategoryDTO> ListItemCategory { get; set; }
        public List<GLAccountDTO> ListGLAccount { get; set; }
        public List<SourceOfSupplyDTO> ListSourceOfSupply { get; set; }
        public List<UOMDTO> ListUOM { get; set; }
        public List<CostCenterDTO> ListCostCenter { get; set; }
        public List<RTNDTO> ListRTN { get; set; }
        public List<WBSDTO> ListWBS { get; set; }
        public List<ServiceNumberDTO> ListServiceNumber { get; set; }
        public List<MaterialNumberDTO> ListMaterialNumber { get; set; }
        public List<PRHeaderDB> ListDataPR { get; set; }
        public List<PRItemDB> ListDataItemPR { get; set; }
        public List<PRApprovalLog> GetPRApprovalLogListData { get; set; }
        public List<FilesStatusHistoryDTO> GetPRWorkflowLogListData { get; set; }
        public List<PREmployeeMaster> Employee { get; set; }
        public List<AddressPointDTO> ListAddressPoint { get; set; }
        public List<ReportPrDTO> ListReportPr { get; set; }
        public List<SelectOptionPrDTO> ListSelectOption { get; set; }
        public List<ReportCardPrDTO> ListCardReport { get; set; }
        public ReportSpeedoPrDTO ListSpeedoReport { get; set; }
        public List<ReportTrendPrDTO> ListTrendPR { get; set; }
        public List<PRItemDistDB> ListDataItemDistPR { get; set; }
    }
}
