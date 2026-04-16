using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class UserDetailForViewReport
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PlantId { get; set; } = string.Empty;
        public string PlantDesc { get; set; } = string.Empty;
        public string BusinessAreaId { get; set; } = string.Empty;
        public string BusinessAreaDesc { get; set; } = string.Empty;
        public string Role { get; set; } = "Requestor"; //Only Admin, Branch Manager, and Requestor
    }
}
