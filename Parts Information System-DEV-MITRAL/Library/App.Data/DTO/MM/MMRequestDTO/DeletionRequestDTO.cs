using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM.MMRequestDTO
{
    public class DeletionRequestDTO
    {
        public string RequestNumber { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
    }
}
