using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW
{
    [Table("dbo.FileAssignee")]
    public class FileAssignee
    {
        public int FileAssigneeId { get; set; }
        public string EmployeeId { get; set; }
        public int? FilesId { get; set; }
        public string PositionName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public Files Files { get; set; }
    }
}
