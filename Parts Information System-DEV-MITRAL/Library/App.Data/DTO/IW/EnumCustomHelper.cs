using System;
using System.ComponentModel;
using System.Reflection;

namespace App.Data.DTO.IW
{
    public class EnumCustomHelper
    {
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();
        }

        public enum DocStatus
        {
            Rejected = -1,
            Draft = 0,
            Inprogress = 1,
            ActionNeeded = 2,

            //SubmittedToFinance = 3,
            Completed = 3
        }

        public enum FileStatus
        {
            [Description("Rejected")]
            Rejected = -1,
            [Description("Draft")]
            Draft = 0,
            [Description("In Progress")]
            Submitted = 1,
            [Description("In Progress")]
            Resubmitted = 2,
            [Description("In Progress")]
            WaitingForVerificationVendor = 3,
            [Description("In Progress")]
            NeedVerificationWarehousePic = 3,
            [Description("In Progress")]
            NeedApprovalYardLeader = 4,
            [Description("In Progress")]
            NeedApprovalWarehouseManager = 5,
            [Description("In Progress")]
            NeedApprovalDivHead = 6,
            [Description("In Progress")]
            NeedApprovalChief = 7,

            [Description("Action Needed - Revision Required")]
            ActionNeededRevisionRequired = 8,
            [Description("Action Needed - Waiting For Hard Copy")]
            ActionNeededWaitingHardCopy = 9,
            [Description("Submitted To Finance")]
            SubmittedToFinance = 10,
            [Description("Payment Complete")]
            PaymentCompleted = 11
        }

        public enum FilesType
        {
            Invoice = 1,
            BAST = 2,
            Others = 3
        }

        public enum SortBy
        {
            Newest,
            Oldest,
            Status,
            Lowest,
            Highest
        }

        public enum UserRoles
        {
            [Description("Vendor Warehouse")]
            IW_Vendor,
            [Description("Warehouse PIC")]
            IW_Warehouse_PIC,
            [Description("Yard Leader")]
            IW_Yard_Leader,
            [Description("Warehouse Manager")]
            IW_Warehouse_Manager,
            [Description("Division Head")]
            IW_Division_Head,
            [Description("Chief BOD")]
            IW_Chief_BOD,
            [Description("IW_Finance")]
            IW_Finance,
            [Description("Administrator")]
            IW_Admin
        }

        public enum InvoiceWarehouseStatus
        {
            [Description("Need Verification")]
            NeedVerification,
            [Description("Waiting For Revision")]
            WaitingForRevision,
            [Description("Rejected")]
            Rejected
        }

        public enum YardLeaderDocStatus
        {
            [Description("Need Approval")]
            NeedApproval,
            [Description("Waiting For Revision")]
            WaitingForRevision,
            [Description("Rejected")]
            Rejected
        }

        public enum SuperiorRole
        {
            [Description("XUPJ21APA")] // arif prawira 
            DivHead,
            [Description("XUPJ21ARA")] // Ali Ridho Alhabsyi
            Chief,
            [Description("XUPJ21RHI")] // Rachmat Sobari Hamami
            BOD,
        }

        public enum AuthorizationLimitSettingsType
        {
            Between = 1,
            Above = 2,
            Below = 3
        }

        public enum StatusDescriptionReport
        {
            [Description("Need Verification")]
            NeedVerification,
            [Description("Need Approval")]
            NeedApproval,
            [Description("Action Needed - Revision Required")]
            ActionNeededRevison,
            [Description("Action Needed - Waiting For Hard Copy")]
            ActionNeededHardCopy,
            [Description("Submitted To Finance")]
            SubmittedToFinance,
            [Description("Completed")]
            Completed,
            [Description("Rejected")]
            Rejected
        }
    }
}