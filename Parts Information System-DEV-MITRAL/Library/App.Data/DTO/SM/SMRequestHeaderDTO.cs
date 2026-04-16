using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SM
{
    public class SMRequestHeaderDTO
    {
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }
        public string StatusWorkflow { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string SMNumber { get; set; }
        public string JenisSM { get; set; }
        public bool IsDisposisiSCCP { get; set; }
        public bool IsDisposisiBuyerSCCP { get; set; }
        public string PICBuyerSCCP { get; set; }
        public string PICSourcing { get; set; }
        public bool IsDisposisiSourcing { get; set; }
        public string ModifyApprover { get; set; }
        public string DeletionApprover { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsModified { get; set; }

    }


    public class SMRequestHeaderViewDTO
    {
        public string RequestNumber { get; set; }
        public string RequestDate { get; set; }
        public string StatusWorkflowDesc { get; set; }
        public string ApprovalStatus { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }
        public string WorkflowStatus { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? ModifyDated { get; set; }
        public string ModifiedBy { get; set; }
        public string SAPSMNumber { get; set; }
        public string SAPStatus { get; set; }
        public string JenisMM { get; set; }
        public bool IsDisposisiSCCP { get; set; }
        public bool IsDisposisiBuyerSCCP { get; set; }
        public string PICBuyerSCCP { get; set; }
        public string PICSourcing { get; set; }
        public bool IsDisposisiSourcing { get; set; }
        public string SlaRequest { get; set; }
        //----
        public string ReasonForDeletion { get; set; }
        public string ModifyApprover { get; set; }
        public string DeletionApprover { get; set; }
        public string PurposeModify { get; set; }
        public string PurposeDeletion { get; set; }
        public string RequestType { get; set; }
        public string WorkflowCode { get; set; }
        public string ServiceDescription { get; set; }
        public string Purpose { get; set; }


    }

    public class SMReportView : SMRequestHeaderViewDTO
    {
        public virtual SMRequestDetail SMReportDetailView { get; set; }
        public string Dept { get; set; }
        public string CEG { get; set; }
        public DateTime? DateCEG { get; set; }
        public int? LeadTimeCEG { get; set; }
        public string SourcingLead { get; set; }
        public DateTime? DateSL { get; set; }
        public int? LeadTimeSL { get; set; }
        public string Sourcing { get; set; }
        public DateTime? DateSourcing { get; set; }
        public int? LeadTimeSourcing { get; set; }
        public string Buyer { get; set; }
        public DateTime? DateBuyer { get; set; }
        public int? LeadTimeBuyer { get; set; }
    }

    public class WorkflowLogLeadTime
    {
        public int LeadTime { get; set; }
        public DateTime? Date { get; set; }
    }

}
