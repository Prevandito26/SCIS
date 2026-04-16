using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.SMConfig
{
    public class SMWorkflowConfig
    {
        SMRoleWorkflow _RoleWorkflow = new SMRoleWorkflow();

        public string SMWorkflowStepOne()
        {
            return "SM Request Submitted By" + _RoleWorkflow.PurRep + "/" + _RoleWorkflow.UserHO;
        }
        public string SMWorkflowStepTwo()
        {
            return "Waiting For " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO+ " Review";
        }
        public string SMWorkflowStepThree()
        {
            return "Rejected By " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO;
        }
        public string SMWorkflowStepThreeHalf()
        {
            return "End";
        }
        public string SMWorkflowStepFour()
        {
            return "Approved By " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO;
        }
        public string SMWorkflowStepFive()
        {
            return "Waiting For Assignment PIC for Verificator By " + _RoleWorkflow.SCCPLead;
        }
        public string SMWorkflowStepFiveHalf()
        {
            return "PIC Sourcing Lead Have Been Changed ";
        }

        public string SMWorkflowStepSix()
        {
            return "PIC For Verificator Have Been Chosen By " + _RoleWorkflow.SCCPLead;

        }
        public string SMWorkflowStepSeven()
        {
            return "Waiting For Sourcing Review";
        }
        public string SMWorkflowStepSevenReject()
        {
            return "Rejected By " + _RoleWorkflow.Sourcing;
        }
        public string SMWorkflowStepSevenHalf()
        {
            return "PIC Sourcing Have Been Changed";
        }
       
        public string SMWorkflowStepSevena()
        {
            return "Sourcing Review : SM Already Exists";
        }
        public string SMWorkflowStepSevenb()
        {
            return "Sourcing Review : OK";
        }
        public string SMWorkflowStepEight()
        {
            return "Buyer SCCP Review";
        }
        public string SMWorkflowStepEightHalf()
        {
            return "PIC Buyer SCCP Have Been Changed";
        }
        public string SMWorkflowStepNine()
        {
            return "Completed";
            //return "MM Requested Have Been Created in SAP";
        }

        public string SMWorkflowRejectBuyer()
        {
            return "Rejected By " + _RoleWorkflow.BuyerSCCP ;
        }
        public string SMWorkflowRejectSCCP()
        {
            return "Rejected By " + _RoleWorkflow.SCCPLead;
        }
        public string SMWorkflowStepTen()
        {
            return "Waiting For Deletion Review By Buyer SCCP";
        }
        public string SMWorkflowStepEleven()
        {
            return "Deletion Approved";
        }
        public string SMWorkflowStepElevenb()
        {
            return "Deletion Rejected";
        }
        public string SMWorkflowStepFourTeen()
        {
            return "Waiting For UnDeletion Review By Buyer SCCP";
        }
        public string SMWorkflowStepFifTeen()
        {
            return "UnDeletion Approved";
        }
        public string SMWorkflowStepFiveTeenb()
        {
            return "UnDeletion Rejected";
        }
        public string SMWorkflowStepNineTeen()
        {
            return "Modify Rejected By Buyer SCCP";
        }
        public string SMWorkflowStepTwenty()
        {
            return "Modify Approved By Buyer SCCP";
        }
        public string SMWorkflowStepTwentyEight()
        {
            return "Waiting For Modify Review By Buyer SCCP";
        }
    }


    public class SMRoleWorkflow
    {
        public string UserHO = "User (HO)";
        public string PurRep = "PurRep (Branc)";
        public string CEG = "CEG";
        public string BPO = "BPO";
        public string SCCPLead = "SCCP Lead";
        public string Sourcing = "Sourcing";
        public string BuyerSCCP = "Buyer SCCP";
    }
}
