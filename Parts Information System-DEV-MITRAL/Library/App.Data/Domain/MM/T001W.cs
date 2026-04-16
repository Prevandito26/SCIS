using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.T001W")]

    public class T001W
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string WERKS { get; set; }
        public string NAME1 { get; set; }
        public string STRAS { get; set; }
        public string ORT01 { get; set; }
    }
}
