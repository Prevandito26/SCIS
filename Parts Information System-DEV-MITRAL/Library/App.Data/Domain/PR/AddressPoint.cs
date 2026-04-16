using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.PR
{
    [Table("dbo.M_ADMCL")]
    public class PRAddressPoint
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string COUNTRY { get; set; }
        [StringLength(500)]
        public string REGION { get; set; }
        [StringLength(500)]
        public string SORT1 { get; set; }
        [StringLength(500)]
        public string SORT2 { get; set; }
        [StringLength(500)]
        public string MC_NAME1 { get; set; }
        [StringLength(500)]
        public string MC_CITY1 { get; set; }
        [StringLength(500)]
        public string MC_STREET { get; set; }
        [StringLength(500)]
        public string ADDR_GROUP { get; set; }
        [StringLength(500)]
        public string ADDRNUMBER { get; set; }
        [StringLength(500)]
        public string NAME1 { get; set; }
        [StringLength(500)]
        public string STREET { get; set; }
        [StringLength(500)]
        public string CITY1 { get; set; }
        [StringLength(500)]
        public string PERS_ADDR { get; set; }
        
        public string ETL_DATE { get; set; }
    }
}
