using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.MMConfig
{
    public class MMWorkflowConfig
    {
        RoleWorkflow _RoleWorkflow = new RoleWorkflow();

        public string MMWorkflowStepOne()
        {
            return "MM Request Submitted By" + _RoleWorkflow.PurRep + "/" + _RoleWorkflow.UserHO;
        }
        public string MMWorkflowStepTwo()
        {
            return "Waiting For " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO+ " Review";
        }
        public string MMWorkflowStepTwoHalf()
        {
            return "PIC For CEG Review Have Been Changed";
        }
        public string MMWorkflowStepThree()
        {
            return "Rejected By " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO;
        }
        public string MMWorkflowStepThreeHalf()
        {
            return "End";
        }
        public string MMWorkflowStepFour()
        {
            return "Approved By " + _RoleWorkflow.CEG + "/" + _RoleWorkflow.BPO;
        }
        public string MMWorkflowStepFive()
        {
            return "Waiting For Assignment PIC for Verificator By " + _RoleWorkflow.SCCPLead;
        }
        public string MMWorkflowStepFiveHalf()
        {
            return "PIC Sourcing Lead Have Been Changed ";
        }

        public string MMWorkflowStepSix()
        {
            return "PIC For Verificator Have Been Chosen By " + _RoleWorkflow.SCCPLead;

        }
        public string MMWorkflowStepSeven()
        {
            return "Waiting For Sourcing Review";
        }
        public string MMWorkflowStepSevenReject()
        {
            return "Rejected By " + _RoleWorkflow.Sourcing;
        }
        public string MMWorkflowStepFiveReject()
        {
            return "Rejected By " + _RoleWorkflow.SCCPLead;
        }
        public string MMWorkflowStepSevenHalf()
        {
            return "PIC Sourcing Have Been Changed";
        }
       
        public string MMWorkflowStepSevena()
        {
            return "Sourcing Review : MM Already Exists";
        }
        public string MMWorkflowStepSevenb()
        {
            return "Sourcing Review : OK";
        }
        public string MMWorkflowStepEight()
        {
            return "Buyer SCCP Review";
        }
        public string MMWorkflowStepEightHalf()
        {
            return "PIC Buyer SCCP Have Been Changed";
        }
        public string MMWorkflowStepNine()
        {
            return "Completed";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepNineb()
        {
            return "Rejected By Buyer SCCP";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepTen()
        {
            return "Waiting For Deletion Review By Buyer SCCP";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepEleven()
        {
            return "Deletion Approved";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepElevenb()
        {
            return "Deletion Rejected";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepFourTeen()
        {
            return "Waiting For UnDeletion Review By Buyer SCCP";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepFiveTeen()
        {
            return "UnDeletion Approved";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepFiveTeenb()
        {
            return "UnDeletion Rejected";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepNineTeen()
        {
            return "Modify Rejected By Buyer SCCP";
            //return "MM Requested Have Been Created in SAP";
        }
        public string MMWorkflowStepTwenty()
        {
            return "Modify Approved By Buyer SCCP";
            //return "MM Requested Have Been Created in SAP";
        }
    }


    public class RoleWorkflow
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
