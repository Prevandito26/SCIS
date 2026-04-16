using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class BatchesDTO
    {
        public int BatchID { get; set; }
        public string Title { get; set; }
        public int? TotalInvoice { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
