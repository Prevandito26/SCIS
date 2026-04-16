using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace App.Data.Domain.MM
{
    [Table("dbo.ESKN")]
    public class ESKN
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string SAKTO { get; set; }
    }
}
