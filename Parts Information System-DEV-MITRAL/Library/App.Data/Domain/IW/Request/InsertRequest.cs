using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW.Request
{
    public class BaseRequest
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserRole { get; set; }
        public string EmployeePosition { get; set; }
    }
    public class InsertRequest : BaseRequest
    {
        public  string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string FakturPajakNumber { get; set; }
        public string ContractNumber { get; set; }
        public string CompanyName { get; set; }
        public List<PricingDetailsRequest> PricingDetails { get; set; }
        public List<FilesRequest> FilesRequest { get; set; }
        public string InsertAs { get; set; }
        public int DocumentID { get; set; }
        
        public decimal? WhtTax { get; set; }
        public decimal? TotalAmountWhtTax { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? TotalAmountBaseTax { get; set; }
        public decimal? TotalAmountTax { get; set; }
    }

    public class PricingDetailsRequest
    {
        public string Description { get; set; }
        public int Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public string IONumber { get; set; }
        public string GLAccount { get; set; }
        public string CostCenter { get; set; }
        public int PricingDetailId { get; set; }

    }

    public class FilesRequest
    {
        public int Type { get; set; }
        public int FilesId { get; set; }
        public string FilesName { get; set; }
        public int FilesStatus { get; set; }
        public string RevisedReason { get; set; }
        public string RejectReason { get; set; }
        public List<string> AssigntoYardLeaderIds { get; set; }
    }

    public class UpdateFileStatusPartialRequest : BaseRequest
    {
        public int FilesId { get; set; }
        public int FilesStatus { get; set; }
        public string RevisedByEmployeeId { get; set; }
        public string RevisedReason { get; set; }
        public string RejectReason { get; set; }
    }

    public class UpdateFileStatusAllRequest : BaseRequest
    {
        public int DocumentID { get; set; }
        public string Description { get; set; }
        public List<PricingDetailsRequest> PricingDetail { get; set; }
        public List<FilesRequest> Files {  get; set; }
        public List<DocumentIds> DocumentIDs {  get; set; }
    }

    public class DocumentIds
    {
        public int Id { get; set; }
    }

    public class UpdateFileRevisionNote : BaseRequest
    {
        public int DocumentID { get; set; }
        public List<FilesRequest> Files { get; set; }
    }

    public class SendHardCopyRequest : BaseRequest
    {
        public int DocumentID { get; set; }
        public int? TypeSendHardCopy { get; set; }
        public string RecipientName { get; set; }
        public string AWBNumber { get; set; }
        public string ExpeditionService { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string DeliveryDateString { get; set; }
        public string CourierName { get; set; }
    }

    public class GetInvoiceFinanceRequest : BaseRequest {
        public int? BatchID { get; set; }
        public int? DocumentID { get; set; }
        public int? ID { get; set; }
        public string TabStatus { get; set; }
    }
}
