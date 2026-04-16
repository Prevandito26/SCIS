using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.DTO.POST
{
    [Table("dbo.TrGRMilestone")]
    public partial class TrGRMilestone
    {
        public long Id { get; set; }
        public int MilestoneId { get; set; }
        public string EBELN { get; set; }
        public string BELNR { get; set; }
        public int EBELP { get; set; }
        public DateTime BUDAT { get; set; }
        public decimal WRBTR { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
    
}