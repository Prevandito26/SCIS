using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.IW
{
    [Table("dbo.EmailAutomation")]
    public class EmailAutomation
    {
        [Key]
        public int ID { get; set; }

        public string Code { get; set; }
        public string Description { get; set; }
        public string Subject { get; set; }
        public string SubjectDefault { get; set; }
        public string Body { get; set; }
        public string BodyDefault { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string Name { get; set; }
        public int? RepeatAt { get; set; }
    }
}