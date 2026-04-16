using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{

    public class NewEmployeeMasterDTO
    {
      
        public string Employee_ID { get; set; }
            public string SAP_USER_ID { get; set; }

            public string Business_Area { get; set; }
        public string Business_Area_Desc { get; set; }
        public string Department_Id { get; set; }
        public string Department_Name { get; set; }
        public string Employee_Name { get; set; }
        public string Position_Name { get; set; }
        public string WorkflowRole { get; set; }
        public string Email { get; set; }
        public bool IsRequestor { get; set; }

    }
}
