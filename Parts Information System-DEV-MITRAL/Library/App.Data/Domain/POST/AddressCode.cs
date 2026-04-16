using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST {
    [Table("dbo.AddressCode")]
    public class AddressCode {
        public long ID { get; set; }
        public string AddressNumber { get; set; }
        public string Name { get; set; }
        public string PIC { get; set; }
        public string Street { get; set; }
        public string AddCode { get; set; }
        public string AddressCodeDesc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
