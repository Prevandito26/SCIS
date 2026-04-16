using App.Data.Domain.EMP;
using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using NPOI.SS.UserModel;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;

namespace App.Service.InvoiceWarehouse
{
    public interface IDocumentHelper
    {
        List<DocumentDTO> GetDocumentList(InvoiceWarehouseFilterRequest param);

        List<DocumentDTO> GetDocumentListWarehousePIC(InvoiceWarehouseFilterRequest param);

        List<DocumentDTO> GetDocumentListYardLeader(InvoiceWarehouseFilterRequest param);

        List<DocumentDTO> GetDocumentListWarehouseManager(InvoiceWarehouseFilterRequest param);

        List<DocumentDTO> GetDocumentListDivisionHead(InvoiceWarehouseFilterRequest param);

        List<DocumentDTO> GetDocumentListChiefBod(InvoiceWarehouseFilterRequest param);

        DocumentDTO GetDocumentById(int DocumetID);

        List<DocumentDTO> GetDocumentByInvoiceNumber(string number);

        List<DocumentDTO> GetDocumentByTaxFacture(string number);

        DocumentDTO InsertOrUpdate(InsertRequest param);

        bool UpdateStatusDocument(int documentId, bool status);

        IWorkbook GenerateExcelDocumentList(InvoiceWarehouseFilterRequest param,bool isReport = false);

        EmployeeMaster GetEmployeeMaster(string userId);

        bool UpdateFileStatusPartial(UpdateFileStatusPartialRequest param);

        DocumentDTO UpdateFilesRevisionNote(UpdateFileRevisionNote param);

        bool UpdateFileStatus(UpdateFileStatusAllRequest param);

        bool ApproveStatusAll(UpdateFileStatusAllRequest param);

        List<IWUserAccessDto> GetListUserByRoleName(string roleName);

        IWUserAccessDto GetUserByid(string userId);

        List<FileAssigneeDTO> GetFileAssignees(string userId);

        string FilterUserRole(string userRoles);

        DashboardDataDto GenerateDashboardData();

        List<int> SendHardCopy(List<SendHardCopyRequest> paramsRequest);

        List<DisplayValueDto> GetListIONumbers(int limit, string searchTerm);

        List<DisplayValueDto> GetListGlAccounts(int limit,string searchTerm);

        List<DisplayValueDto> GetListCostCenters(int limit, string searchTerm);

        List<DocumentStatusHistoryDTO> GetHistoryDocumentByDocumentId(int documentId);
        
        bool SendEmailIW(string code, long documentId, List<string> receipents, string subject, string body, Attachment attachment = null);

        List<IWUserAccessDto> GetListUserByid(List<string> userIds);

        List<DocumentDTO> GetDocumentListForReport(InvoiceWarehouseFilterRequest param);

        bool SendEmailInfoBacth(string userId, int bacthId);

        List<FilesStatusHistoryDTO> GetHistoryFilesByDocumentId(int documentId);
        List<DocumentStatusHistoryDTO> GetLogHistory(int documentId);

        byte[] DownloadMultipleFileAsZip(int documentId);
        List<AuthorizationLimitSettingsDTO> GetAuthLimitList();
        List<AuthLimitDTO> GetMasterAuthLimitList();
        CurrencyDTO GetCurrencyRate();

        int UpdateAuthLimit(AuthLimitRequest param);
        DocumentDTO GetDocumentByDocNumber(string DocumentNumber);

        string GetFileName(int fileId);

        Task<List<FilesStatusHistoryDTO>> GetApprovalMatrixFromCentralized(string documentNumber);
        IWUserAccessDto GetUserByEmail(string email);
        
    }
}