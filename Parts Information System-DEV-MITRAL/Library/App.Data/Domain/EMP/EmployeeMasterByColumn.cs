using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.EMP
{
    [Table("dbo.EmployeeMaster")]
    public class EmployeeMasterByColumn
    {
        [Key] public int EmployeeId { get; set; }
        [StringLength(80)] public string EmployeeName { get; set; }
    }
}