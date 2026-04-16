using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.EMP
{
    [Table("dbo.EmployeeMaster")]
    public class EmployeeMaster
    {
        [Key] [Required] public int Employee_Id { get; set; }

        public string Employee_Name { get; set; }
        public string Department_Id { get; set; }
        public string Department_Name { get; set; }
        public string Location_Id { get; set; }
        public string Location_Name { get; set; }
        public string Branch_Id { get; set; }
        public string Business_Area { get; set; }
        public string Business_Area_Desc { get; set; }
        public string SAP_User_ID { get; set; }
        public string Email { get; set; }
        public int Superior_ID { get; set; }
        public string WorkflowRole { get; set; }
        public string Division_Name { get; set; }
        public string employee_xupj { get; set; }
        public string Position_Name { get; set; }
    }
}