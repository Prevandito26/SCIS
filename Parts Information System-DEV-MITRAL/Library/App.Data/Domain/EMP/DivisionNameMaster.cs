using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.EMP
{
    [Table("dbo.EmployeeMaster")]
    public class DivisionNameMaster
    {
        [Key] [StringLength(50)] public string DivisionName { get; set; }
    }
}