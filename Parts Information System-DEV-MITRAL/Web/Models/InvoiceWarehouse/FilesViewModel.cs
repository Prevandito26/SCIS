using App.Data.Domain.IW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class FilesViewModel
    {
        public int FilesId { get; set; }
        public int? DocumentId { get; set; }
        public int? Type { get; set; }
        public string TypeDescription { get; set; }
        public string FilesName { get; set; }
        public int FilesStatus { get; set; }
        public string FilesStatusDescription { get; set; }
        public string UpdatedByEmployeeId { get; set; }
        public string RevisedByEmployeeId { get; set; }
        public string RejectedByEmployeeId { get; set; }
        public string AssignedToEmployeeId { get; set; }
        public string RejectReason { get; set; }
        public string RevisedReason { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string VerifyByWarehousePic_EmployeeID { get; set; }
        public List<FilesStatusHistoryViewModel> FilesStatusHistory { get; set; }
    }
}