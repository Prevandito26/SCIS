using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.SVT
{
    public class BranchStatusAssessmentDTO
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public string IsCompleted { get; set; }
        public string BusinessArea { get; set; }
    }
}
