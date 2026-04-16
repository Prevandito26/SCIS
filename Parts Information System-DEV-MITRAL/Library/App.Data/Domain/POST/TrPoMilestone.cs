using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.POST
{
    [Table("dbo.TrPOMilestone")]
    public partial class TrPoMilestone
    {
        public long Id { get; set; }
        public int MilestoneId { get; set; }
        public long IdRequest { get; set; }
        public string PO_Number { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
        public DateTime DueDate { get; set; }
        public int MilestoneStatus { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string DeletedBy { get; set; }
        
        public DateTime? DeletedOn { get; }
        
        // public string MilestoneName { get; set; }
    }
    
}