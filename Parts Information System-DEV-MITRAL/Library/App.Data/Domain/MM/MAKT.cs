using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace App.Data.Domain.MM
{
    [Table("dbo.MAKT")]
    public class MAKT
    {
        public string ID { get; set; }
        public string SPRAS { get; set; }
        public string MAKTX { get; set; }
        public string MAKTG { get; set; }
        
    }
}
