using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.GR
{
    [Table("dbo.GRTr")]
    public class GRTrDB
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public long IdPO { get; set; }
        public long IdRequest { get; set; }
        public long IdItem { get; set; }
        public long IdPR { get; set; }
        public string GRNumber { get; set; }
        public string GRNumberCancel { get; set; }
        public string DeliveryNote { get; set; }
        public DateTime DocDate { get; set; }
        public string POItem { get; set; }
        public double QtyGR { get; set; }
        public bool SHE { get; set; }
        public int Quality { get; set; }
        public int Delivery { get;set; }
        public int PriceCompetitiveness { get; set; }
        public int VendorResponseTime { get; set; }
        public int SafetyComplance { get; set; }
        public string SerialNumber { get; set; }
        public double? PerformanceReview { get; set; }
        public string IsCancel { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? CanceledAt { get; set; }
        public string LineItem { get; set; }
    }
}
