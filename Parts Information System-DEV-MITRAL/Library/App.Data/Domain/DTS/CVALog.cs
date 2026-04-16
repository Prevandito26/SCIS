using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.DTS {
    [Table("dbo.CVALog")]
    public class CVALog {
        public long Id { get; set; }
        public string KeyCustom { get; set; }
        public string IO_OBJ { get; set; }
        public string CustName { get; set; }
        public string Sales1Name { get; set; }
        public string IO_NIT { get; set; }
        public string ZATWTB { get; set; }
        public string CVA { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set;}
    }
}
