using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{
    [Table("dbo.EmployeeAdditionalInfo")]
    public class EmployeeAdditionalInfo
    {
        [Key]
        public int EmployeeId { get; set; }
        [StringLength(4)]
        public string PlantId { get; set; }

    }
}
