using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW
{
    [Table("dbo.DocumentStatusHistory")]
    public class DocumentStatusHistory
    {
        public int DocumentStatusHistoryId { get; set; }
        public string EmployeeId { get; set; }
        public int? DocumentId { get; set; }
        public string PositionName { get; set; }
        public int? Status { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; } = true;
        public virtual Document Document { get; set; }
    }
}
