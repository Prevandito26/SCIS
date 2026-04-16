using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.SMLogModify")]
    public class SMLogModify
    {
        [Key]
        [Required]
        public long LogModifyId { get; set; }
        public string Datas { get; set; }
        public string RequestNumber { get; set; }

        public DateTime LogDated { get; set; }
        public string LoggedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
