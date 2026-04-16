using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMRequestHeaderDTO
    {
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }
        public string ModifyApprover { get; set; }
        public string DeletionApprover { get; set; }
        public string StatusWorkflow { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string MMNumber { get; set; }
        public string JenisMM { get; set; }
        public bool IsDisposisiSCCP { get; set; }
        public bool IsDisposisiBuyerSCCP { get; set; }
        public string PICBuyerSCCP { get; set; }
        public string PICSourcing { get; set; }
        public bool IsDisposisiSourcing { get; set; }
        public string ApprovalStatus { get; set; }
        public string SAPNumber { get; set; }
    }


    public class MMRequestHeaderViewDTO
    {
        public string ReasonForDeletion { get; set; }
        public string RequestNumber { get; set; }
        public string RequestDate { get; set; }
        public string ModifyApprover { get; set; }
        public string DeletionApprover { get; set; }
        public string PurposeModify { get; set; }

        public string PurposeDeletion { get; set; }


        public string RequestType { get; set; }
        public string StatusWorkflowDesc { get; set; }
        public string WorkflowCode { get; set; }
        public string ApprovalStatus { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string MaterialDescription { get; set; }
        public string Purpose { get; set; }
        public string Approver { get; set; }
        public string WorkflowStatus { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string SAPMMNumber { get; set; }
        public string JenisMM { get; set; }
        public bool IsDisposisiSCCP { get; set; }
        public bool IsDisposisiBuyerSCCP { get; set; }
        public string PICBuyerSCCP { get; set; }
        public string PICSourcing { get; set; }
        public bool IsDisposisiSourcing { get; set; }
    }

    public class MMRequestHeaderViewDTONonRequest
    {
        public string RequestNumber { get; set; }
        public string ReasonForDeletion { get; set; }
        public string RequestDate { get; set; }
        public string ModifyApprover { get; set; }
        public string DeletionApprover { get; set; }
        public string PurposeModify { get; set; }

        public string PurposeDeletion { get; set; }


        public string RequestType { get; set; }
        public string StatusWorkflowDesc { get; set; }
        public string WorkflowCode { get; set; }
        public string ApprovalStatus { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string MaterialDescription { get; set; }
        public string Purpose { get; set; }
        public string Approver { get; set; }
        public string WorkflowStatus { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string SAPMMNumber { get; set; }
        public string JenisMM { get; set; }
        public bool IsDisposisiSCCP { get; set; }
        public bool IsDisposisiBuyerSCCP { get; set; }
        public string PICBuyerSCCP { get; set; }
        public string PICSourcing { get; set; }
        public bool IsDisposisiSourcing { get; set; }
    }

    public class MMReportView : MMRequestHeaderViewDTO
    {
        public virtual MMRequestDetail MMReportDetailView { get; set; }
    }
}
