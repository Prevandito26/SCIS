using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRApprovalLog")]

    public class PRApprovalLog
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(100)]
        public string PRNumber { get; set; }
        [StringLength(255)]
        public string Email { get; set; }
        [StringLength(255)]
        public string Employee_Vendor { get; set; }
        [StringLength(255)]
        public string Employee_Name { get; set; }
        [StringLength(255)]
        public string StatusApproval { get; set; }
        public int StepApproval { get; set; }
        [StringLength(255)]
        public string RejectedNote { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        
    }
}
