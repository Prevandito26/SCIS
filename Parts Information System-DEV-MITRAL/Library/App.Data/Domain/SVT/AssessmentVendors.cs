namespace App.Data.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Runtime.InteropServices;


    [Table("dbo.AssessmentVendors")]
    public class AssessmentVendors
    {
        //[NotMapped]
        public string Name { get; set; }
        [NotMapped]
        public int AssessmentId { get; set; }
        //public Assessments Assessments { get; set; }
        //public Vendors Vendors { get; set; }

        [Key]
        [Required]
        public int Id { get; set; }
        public string VendorId { get; set; }
        public decimal TransactionAmount { get; set; }

        public string TransactionCategory { get; set; }
        public int? IndustryCode { get; set; }
        public double? VPRScore{ get; set; }
        public DateTime? VPREvaluateDate { get; set; }
        public string VPRFile { get; set; }
        public string VPRResult { get; set; }
        public double? TotPerformScore { get; set; }
        public string TotPerformResult{ get; set; }
        public string RCASafety { get; set; }
        public double? RCAScore { get; set; }
        public long? RCAOLI{ get; set; }
        public string RCAOLIDesc{ get; set; }
        public double? RCAOLIScore { get; set; }
        public string RCASL { get; set; }
        public double? RCASLScore { get; set; }
        public long? RCABU { get; set; }
        public string RCABUDesc { get; set; }
        public double? RCABUScore{ get; set; }
        public double? RCAIC{ get; set; }
        public double? RCAICScore{ get; set; }
        public double? TotalScore{ get; set; }
        public string RiskAssessment{ get; set; }
        public string CreatedBy{ get; set; }
        public DateTime? CreatedDate{ get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string ReplaceNote { get; set; }
        public int? VendorIdBefore { get; set; }
        public int? PSVIdBefore { get; set; }
        public DateTime? ReplaceDate { get; set; }
        public string ReplaceBy { get; set; }
        public int IsActive{ get; set; }
    }
}