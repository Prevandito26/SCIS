using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMLogModify")]
    public class MMLogModify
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
