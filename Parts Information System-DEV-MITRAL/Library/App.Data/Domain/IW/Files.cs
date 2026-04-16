using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW
{
    [Table("dbo.Files")]
    public class Files
    {
        public int FilesId { get; set; }
        public int? DocumentId { get; set; }
        public int? Type { get; set; }
        public string FilesName { get; set; }
        public int FilesStatus { get; set; }
        public string UpdatedByEmployeeId { get; set; }
        public string RevisedByEmployeeId { get; set; }
        public string RejectedByEmployeeId { get; set; }
        public string AssignedToEmployeeId { get; set; }
        public string RejectReason { get; set; }
        public string RevisedReason { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; } = true;
        public string VerifyByWarehousePic_EmployeeID { get; set; }
        public  Document Document { get; set; }
        public List<FilesStatusHistory> FilesStatusHistory { get; set; }
        public List<FileAssignee> FileAssignee {  get; set; }
    }
}
