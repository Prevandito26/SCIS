using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.GR
{
    [Table("dbo.EmployeeMaster")]

    public class GREmployeeMaster
    {
        [Key]
        [Required]
        public int Employee_ID { get; set; }
        public string SAP_USER_ID { get; set; }

        public string Business_Area { get; set; }
        public string Business_Area_Desc { get; set; }
        public string Department_Id { get; set; }
        public string Department_Name { get; set; }
        public string Employee_Name { get; set; }
        public string Position_Name { get; set; }
        public string WorkflowRole { get; set; }
        public string Email { get;set; }
        public bool ?IsRequestor { get; set; }
    }
}
