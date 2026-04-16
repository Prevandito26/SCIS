using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class ApprovalHierarchyDTO
    {
        public string Employee_Name { get; set; }
        public string Employee_Vendor { get; set; }
        public string Email { get; set; }
        public string Level { get; set; }
        public string Layer { get; set; }
        public string PurchasingGroup { get; set; }
    }
}
