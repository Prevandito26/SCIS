using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMSAPLog")]
    public class MMSAPLog
    {
        [Key]
        [Required]
        public long LogID { get; set; }
        public long TipeRequest { get; set; }
        public string Env { get; set; }
        public string UrlSAP { get; set; }
        public bool isError { get; set; }
        public string Messagess { get; set; }
        public string Payload { get; set; }
        public string RequestNumber { get; set; }
        public DateTime LogDated { get; set; }
        public string PayloadReturn { get; set; }

    }
}
