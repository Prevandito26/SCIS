using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.MM;
using App.Data.DTO.EMP;
using Microsoft.SqlServer.Server;
using App.Data.DTO.SM;
using VCGLDTO = App.Data.DTO.MM.MMVCGLDTO;
using T024DTO = App.Data.DTO.MM.T024DTO;
using T006DTO = App.Data.DTO.MM.T006DTO;

namespace App.Data.Domain.MM
{
    public class RequestDeletionNonRequest
    {
        public string RowID { get; set; }
        public string SAPMMNumber { get; set; }
        public string Description { get; set; }
        public string Plant { get; set; }
        public string UOM { get; set; }
        public string Reason { get; set; }
    }

    public class GeneralResponses
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public GeneralContent Data { get; set; }

    }
    public class SAPAPIReturn
    {
        public string MATNR { get; set; }
        public string MSGTY { get; set; }
        public string MSGID { get; set; }
        public string MSGTX { get; set; }
    }

    public class EmployeeDisposisi
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
    public class EmailNotif
    {
        public string Message { get; set; }
        public bool Error { get; set; }
    }

    public class FileContent
    {
        public string FileName { get; set; }
        public string Urls { get; set; }
    }

    public class SLACreateNew
    {
        public string ReqDated { get; set; }
        public string LastDated { get; set; }
        public string Progress { get; set; }
    }

    public class SearchingRequestReport
    {
        public string CodeWorkflow { get; set; }
        public string MaterialDescription { get; set; }
        public string PurchasingGroup { get; set; }
        public string MaterialGroup { get; set; }
        public string UOM { get; set; }
        public string ValuationClass { get; set; }
        public string MaterialCategory { get; set; }
    }

    public class GeneralContent
    {
        public string CountYTD { get; set; }
        public string GuidanceDoc { get; set; }
        public string CountInProcess { get; set; }
        public string CountRejected { get; set; }
        public string CountCompleted { get; set; }
        public string ManufPartNumber { get; set; }
        public List<TPTMTDTO> ListTPTMT { get; set; }
        public List<T179DTOs> ListProdHirarki { get; set; }
        public List<DTO.MM.CEPCDTO> ListProfitCentre { get; set; }
        public ViewSLASAPLogDTO ViewSLASAP { get; set; }
        public List<ViewWorkflowMaterialGroupDTO> ViewListMatGroup { get; set; }

        public List<ViewSLASAPLogDTO> ListViewSLASAPExtend { get; set; }
        public List<ViewSLASAPLogDTO> ListViewSLASAPModify{ get; set; }
        public List<ViewSLASAPLogDTO> ListViewSLASAPDeletion{ get; set; }
        public List<ViewSLASAPLogDTO> ListViewSLASAPUndeletion{ get; set; }

        public ViewSAPModifyLogDTO DataSAPModify { get; set; }
        public List<Data.DTO.MM.SAPExtendLogDTO> SAPExtendListDTO { get; set; }
        public ViewSAPExtendLogDTO ViewDetaiLSAP { get; set; }
        public List<ViewSAPModifyLogDTO> ViewSAPModify { get; set; }

        public List<MMVCGLDTO> ViewListVCGL { get; set; }
        public string File { get; set; }
        public List<AvailabilityMMDTO> ListAvailabilityMMDTO{ get; set; }
        public List<AvailabilitySMDTO> ListAvailabilitySMDTO { get; set; }
        public List<ViewSAPExtendLogDTO> ViewSAPExtend{ get; set; }
         public ViewSAPExtendLogDTO ViewDetailSAPExtend { get; set; }

        public MMMaterialNumberDTO DetailMaterialNumber{ get; set; }

        public List<NewAvailabilityMMDTO> NewListAvailabilityMMDTO { get; set; }

        public List<MMReportSPDTO> ListMMSPReport{ get; set; }
        public List<MaterialGroupDTO> ListMaterialDTO{ get; set; }

        public List<MMHierarkiApproval> ListMMGroup { get; set; }
        public SLACreateNew SLACreate { get; set; }
        public int SAPCode { get; set; }
        public int Code { get; set; }
        public List<SLALogDatedViewDTO> SLADeletionView { get; set; }
        public List<SLALogDatedViewDTO> SLAModifyView{ get; set; }

        public List<SLALogDatedViewDTO> SLAUnDeletionView { get; set; }

        public List<MMDeletionNonRequestDTO> MMDeletionNonRequestDTO { get; set; }
        public MMDeletionNonRequestDTO DetailMMDeletionNonRequestDTO { get; set; }

        public List<MMDeletionNonRequestDTO> MMUnDeletionNonRequestDTO { get; set; }

        public EmailNotif EmailNotification { get; set; }
        public NewEmployeeMasterDTO EmployeeDetail { get; set; }
        public FileContent Files { get; set; }
        public bool Error { get; set; }
        public string RequestNumber { get; set; }
        public string WorkflowRole { get; set; }
       public string CheckSAP { get; set; }
        public SAPAPIReturn SAPReturn { get; set; }
        public EmployeeDisposisi EmployeeReasign { get; set; }
        public string Message { get; set; }
        public List<MMHierarkiApproval> ListHierarkiMM{ get; set; }

        public List<SKATDTO> ListSKAT{ get; set; }
        public List<T025TDTO> ListT025T{ get; set; }
        public List<MMWorkflowConfigDTO> ListMMWorkflowConfigView{ get; set; }

        public List<NewWorkflowConfigDTO> ListDisposisi { get; set; }
        public List<SplitEmailDisposisi> ListSourcing { get; set; }

        public List<MMWorkflowLogDTO> ListWorkflowLog{ get; set; }
        public List<ViewWorkflowLogDTO> ListViewWorkflowLog { get; set; }
        public List<T137DTO> ListIndustrySector{ get; set; }
        public List<SKA1DTO> ListSKA1{ get; set; }
        public List<ViewSKA1DTO> ViewListSKA1 { get; set; }

        public List<AccAssmtGrpMatDTO> ListAcct{ get; set; }
        public List<DTO.MM.CEPCDTO> ListCEPC{ get; set; }
        public List<DTO.MM.ESKNDTO> ListESKN{ get; set; }


        public MMRequestHeaderDTO DataMMRequestHeader { get; set; }
        public MMRequestDetailDTO DataMMRequestDetail { get; set; }


        public List<DTO.MM.MaterialTypeDTO> ListMaterial { get; set; }
        public List<DTO.MM.MaterialCategoryDTO> ListMaterialCategory { get; set; }
        public List<DTO.MM.MMItemCategoryGroupDTO> ListItemCategoryGroup{ get; set; }
        public List<DTO.MM.MMPlantDTO> ListMMPlant{ get; set; }
        public List<DTO.MM.MARADTO> ListMARA { get; set; }
        public List<T023DTO> ListT023{ get; set; }

        public List<DTO.MM.T001WDTO> ListT001W{ get; set; }
        public List<T024DTO> ListT024{ get; set; }
        public List<T006DTO> ListT006{ get; set; }
        public List<DTO.MM.LFA1DTO> ListLFA1{ get; set; }
        public List<MMRequestHeaderDTO> ListMMHeader{ get; set; }
        public MMRequestDetailDTO MMDetail{ get; set; }

        public List<MMRequestHeaderViewDTO> ListMMHeaderView { get; set; }
        public List<MMRequestHeaderViewDTONonRequest> ListMMHeaderViewNonRequest { get; set; }

        public List<MMRequestHeaderViewDTO> ListMMHeaderViewModify { get; set; }

        public List<MMRequestHeaderViewDTO> ListMMHeaderViewDeletion { get; set; }
        public List<MMRequestHeaderViewDTO> ListMMHeaderViewOnlyDeletion { get; set; }

        public List<MMRequestHeaderViewDTO> ListMMHeaderViewUnDeletion { get; set; }
        public List<MMRequestHeaderViewDTO> ListMMHAll{ get; set; }

        public MMRequestHeaderViewDTO DataMMHeaderView { get; set; }


        public DTO.EMP.EmployeeMasterDTO Employee { get; set; }

        public string SMRequestNumber { get; set; }

        public MMDashboardReportDTO DataDashboardMM { get; set; }

        public List<MMRequestTrend> ListMMReqTrend { get; set; }

        public List<MMReportView> ListMMReportView { get; set; }

    }
}
