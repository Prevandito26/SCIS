using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class POToGR
    {
        // Define the object type that matches your JSON structure
        public string poNumber { get; set; }
        public int IdPO { get; set; }
        public int IdRequest { get; set; }
        public int IdItem { get; set; }
        public int IdPR { get; set; }
        // Add other properties if needed

    }
}
