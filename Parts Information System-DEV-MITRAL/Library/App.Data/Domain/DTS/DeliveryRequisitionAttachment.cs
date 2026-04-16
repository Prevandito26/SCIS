using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain
{
    [Table("dbo.DR_Attachment")]
    public class DeliveryRequisitionAttachment
    {
        public long ID { get; set; }

        public long DR_Id { get; set; }

        [StringLength(250)] public string DocumentType { get; set; }

        [StringLength(250)] public string DocumentName { get; set; }

        [StringLength(250)] public string FileName { get; set; }

        [StringLength(250)] public string DocumentURL { get; set; }

        public DateTime? CreatedAt { get; set; }

        [StringLength(50)] public string CreatedBy { get; set; }
    }
}