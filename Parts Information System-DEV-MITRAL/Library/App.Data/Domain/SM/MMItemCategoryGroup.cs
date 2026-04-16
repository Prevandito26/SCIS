using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMItemCategoryGroup")]
    public class MMItemCategoryGroup
    {
        [Key]
        [Required]
        public long ID { get; set; }
        public string Prefix { get; set; }
        public string Descriptions { get; set; }
    }
}
