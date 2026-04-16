using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class EmployeeDTO
    {
        public Guid Id { get; set; }
        public int Employee_Id { get; set; }
        public string Employee_Name { get; set; }
        public string Employee_xupj { get; set; }
        public string Email { get; set; }
    }
}
