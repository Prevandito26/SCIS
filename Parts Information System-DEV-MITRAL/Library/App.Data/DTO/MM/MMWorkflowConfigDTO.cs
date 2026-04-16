using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MMGroupChangeReq
    {
        public string Reason { get; set; }
        public string RequestNumber { get; set; }
        public string MaterialGroup { get; set; }
    }
    public class MMHierarkiApproval
    {
        public int Id { get; set; }
        public string MaterialGroup { get; set; }
        public string Descriptions { get; set; }
        public string CEG { get; set; }
        public string SourcingLead { get; set; }
        public string DisposisiSourcingLead{ get; set; }

        public string EmailSourcing { get; set; }
        public string DisposisiEmailSourcing { get; set; }
        public string BuyerSCCP { get; set; }
        public string DisposisiBuyerSCCP { get; set; }
        public string ValuationClass { get; set; }
    }

    public class MaterialGroupDTO
    {
        public string MaterialGroupID { get; set; }
        public string MaterialDesc { get; set; }
    }

    public class ViewWorkflowMaterialGroupDTO
    {
        public long Id { get; set; }
        public string MaterialGroup { get; set; }
        public string Descriptions { get; set; }

        public string CEG { get; set; }
        public string SourcingLead { get; set; }
        public string DisposisiSourcingLead { get; set; }
        public string EmailSourcing { get; set; }
        public string DisposisiEmailSourcing { get; set; }
        public string BuyerSCCP { get; set; }
        public string DisposisiBuyerSCCP { get; set; }
        public string ValuationClass { get; set; }
    }
    public class MMWorkflowConfigDTO
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string WorkflowRole { get; set; }
        public string IsRequestor { get; set; }

    }
}
