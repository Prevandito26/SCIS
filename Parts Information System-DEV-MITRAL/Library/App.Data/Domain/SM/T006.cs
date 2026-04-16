using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.T006")]

    public class T006
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MSEHI { get; set; }
        public string DIMID { get; set; }
    }
}
