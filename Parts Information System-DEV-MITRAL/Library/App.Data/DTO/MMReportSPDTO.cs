using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO
{
    public class MMReportSPDTO
    {
        public string RequestNumber { get; set; }
        public string RequestDate { get; set; }
        public string RequestorName { get; set; }
        public string StatusWorkflow { get; set; }
        public string MMNumber { get; set; }
        public string PurchasingGroup { get; set; }
        public string MaterialGroup { get; set; }
        public string MaterialGroupDescription { get; set; }
        public string Approver { get; set; }
        public string PICSourcing { get; set; }
        public string ApprovalStatus { get; set; }
        public string SAPStatus { get; set; }
        public string CodeWorkflow { get; set; }
        public string MaterialDescription { get; set; }
        public string UOM { get; set; }
        public string ValuationClass { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyDated { get; set; }
        public string DeletionApprover { get; set; }
        public string PlantCode { get; set; }
        public string MaterialCategory { get; set; }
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
