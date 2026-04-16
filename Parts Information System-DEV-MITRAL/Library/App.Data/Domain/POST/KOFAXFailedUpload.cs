using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace App.Data.Domain.POST
{
    [Table("dbo.KOFAXUploadLog")]
    public class KOFAXUploadLog
    {
        [Key]
        public long LogId { get; set; }
        public long AttachmentId { get; set; }
        public string ErrorMessage { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class KofaxFinanceEmail
    {
        public int Id { get; set; }
        public string PurchasingGroup { get; set; } = string.Empty;
        public string InvoiceSendTo { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string BussinesArea { get; set; } = string.Empty;
    }

    public class KOFAXSendAttachmentTEMP
    {
        public long ID { get; set; }
        public long RequestID { get; set; }
        public long ItemID { get; set; }
        public string FileName { get; set; }
        public string FileNameOri { get; set; }
        public string CodeAttachment { get; set; }
        public string Path { get; set; }
        public System.DateTime? ApproveDateFinance { get; set; }
        public System.DateTime UploadedDate { get; set; }
        public string UploadedBy { get; set; }
        public bool IsActive { get; set; }
        public string Name { get; set; }
        public int? MilestoneId { get; set; }
        public string Progress { get; set; }
        public string DocType { get; set; }
        public bool IsRejected { get; set; }
        public bool IsApprove { get; set; }
        public string Notes { get; set; }
        public string QtyPartial { get; set; }
        public int? FlowID { get; set; }
        public int? FlowProcessID { get; set; }
        public int? FlowProcessStatusID { get; set; }
        public bool? IsApproveTax { get; set; }
        public string rejectnote { get; set; }
        public bool? IsSendKOFAX { get; set; }
        public string FileNameKOFAX { get; set; }
        public string ApproverInvoice { get; set; }
        public string PO_Number { get; set; }
    }
}
