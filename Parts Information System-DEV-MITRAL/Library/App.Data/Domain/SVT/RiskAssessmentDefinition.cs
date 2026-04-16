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

    [Table("dbo.RiskAssessmentDefinition")]
    public class RiskAssessmentDefinition
    {
        [Required]
        public string risk { get; set; }
        [Required]
        public int score { get; set; }
        [Required]
        public string description { get; set; }
        [Required]
        public string defintion { get; set; }
        public string type { get; set; }
    }
}
