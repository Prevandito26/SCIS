using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.DTS {
    [Table("dbo.ReviseLog")]
    public class ReviseLog {
        public long Id { get; set; }
        public long HeaderId { get; set; }
        public string KeyCustom { get; set; }
        public string FieldCode { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
