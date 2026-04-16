using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.PR
{
    [Table("dbo.EmployeeMaster")]

    public class PREmployeeMaster
    {
        [Key]
        [Required]
        public int Employee_Id { get; set; }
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
        public int? Superior_ID { get; set; }
        public string Employee_Vendor {  get; set; }
        public string Employee_Xupj {  get; set; }
    }
}
