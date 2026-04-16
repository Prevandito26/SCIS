using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.DTO.POST
{
    [Table("dbo.TrPOMilestone")]
    public partial class TrPoMilestoneDto
    {
        public int Id { get; set; }
        public int MilestoneId { get; set; }
        public int IdRequest { get; set; }
        public string PO_Number { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public double Percentage { get; set; }
        public DateTime DueDate { get; set; }
        public string MilestoneStatus { get; set; }
        public string MilestoneName { get; set; }
        public DateTime? ActualDate { get; set; }
        public decimal? ActualAmount { get; set; }
    }

    public partial class UpdateRequestMilestone
    {
        public int Id { get; set; }
        public int MilestoneId { get; set; }
        public string PONumber { get; set; }
    }
    
    public partial class MilestoneInfo
    {
        public long Id { get; set; }
        public int MilestoneId { get; set; }
        public int MilestoneStatus { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public partial class MilestoneText
    {
        public int PoNumber { get; set; }
        public string Text { get; set; }
    }

    public partial class ResponseActualPlan
    {
        public long Id { get; set; }
        public int IdRequest { get; set; }
        public int MilestoneId { get; set; }
        public int MilestoneStatus { get; set; }
        public decimal Percentage { get; set; }
        public string PoNumber { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public decimal? ActualAmount { get; set; }
        public DateTime? ActualDate { get; set; }
    }

}