using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.SPK
{
    [Table("mt_model", Schema = "dbo")]
    public class MtModel
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("Created_Date")]
        public DateTime? Created_Date { get; set; }

        [Column("Created_By")]
        public string Created_By { get; set; }

        [Column("Updated_Date")]
        public DateTime? Updated_Date { get; set; }

        [Column("Updated_By")]
        public string Updated_By { get; set; }

    }
}
