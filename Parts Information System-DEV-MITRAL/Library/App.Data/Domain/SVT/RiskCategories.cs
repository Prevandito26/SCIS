namespace App.Data.Domain
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.RiskCategory")]
    public class RiskCategories
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string Description { get; set; }
        public string Rank { get; set; }
        public double Score { get; set; }
    }
}
