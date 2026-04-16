using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.IW
{
    [Table("dbo.IONumbers")]
    public  class IONumber
    {
        [Key]
        public string AUFNR { get; set; }
        public string Description { get; set; }
    }
}