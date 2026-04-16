using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.T362")]
    public class T362
    {
        [Key]
        public string ASTYP { get; set; }
        public string ASTYP_ORG { get; set; }
        public string NUMKE { get; set; }
        public string NUMKI { get; set; }
        public string ENVOP { get; set; }
        public string KKREF { get; set; }
        public string ETL_DATE { get; set; }
    }
}
