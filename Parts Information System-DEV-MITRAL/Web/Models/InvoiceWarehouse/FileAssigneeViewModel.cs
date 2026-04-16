using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class FileAssigneeViewModel
    {
        public int FileAssigneeId { get; set; }
        public string EmployeeId { get; set; }
        public int? Filesld { get; set; }
        public string PositionName { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}