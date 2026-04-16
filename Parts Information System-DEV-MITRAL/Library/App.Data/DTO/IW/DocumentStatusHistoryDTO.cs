using App.Data.Domain.IW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class DocumentStatusHistoryDTO
    {
        public int DocumentStatusHistoryId { get; set; }
        public string EmployeeId { get; set; }
        public string FullName { get; set; }
        public int? DocumentId { get; set; }
        public string PositionName { get; set; }
        public int? Status { get; set; }
        public string StatusDescription { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
