using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.DTS {

    [Table("dbo.FieldCode")]
    public class FieldCode {
        public long Id { get; set; }
        public string Code { get; set; }
        public string FieldName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
