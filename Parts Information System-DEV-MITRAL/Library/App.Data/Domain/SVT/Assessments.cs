namespace App.Data.Domain
{

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.Assessments")]
    public class Assessments
    {
        [NotMapped]
        public string buttons { get; set; }

        [Key]
        [Required]
        public int Id { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        public string BusinessArea { get; set; }

        public Branch Branch { get; set; }

        public DateTime StartPeriodDate { get; set; }

        public DateTime EndPeriodDate { get; set; }

        [StringLength(255)]
        [Display(Name = "Notes")]
        public string ApproveNotes { get; set; }

        [StringLength(255)]
        [Display(Name = "Notes")]
        public string ReviseNotes { get; set; }

        [StringLength(255)]
        [Display(Name = "Notes")]
        public string AckNotes { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        [StringLength(50)]
        public string InitiatedBy { get; set; }

        [StringLength(50)]
        public string ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [StringLength(50)]
        public string AcknowledgeBy { get; set; }

        public DateTime? AcknowledgeDate { get; set; }

        [StringLength(50)]
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int IsActive { get; set; }
        public string OpenedBy { get; set; }
        public DateTime? LastOpenedDate { get; set; }
        public string SubmitSRMBy { get; set; }
        public DateTime? SubmitSRMDate { get; set; }
        public List<AssessmentVendors> Vendors { get; set; }
    }
}
