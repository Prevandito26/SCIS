using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class UserBranchDTO
    {
        public int Id { get; set; }
        public string LanId { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }
        public string Branchs { get; set; }
        public string BranchCode { get; set; }
    }
}
