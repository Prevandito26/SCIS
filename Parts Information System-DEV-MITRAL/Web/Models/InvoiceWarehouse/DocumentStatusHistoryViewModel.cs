using System;

namespace App.Web.Models.InvoiceWarehouse
{
    public class DocumentStatusHistoryViewModel
    {
        public int DocumentStatusHistoryId { get; set; }
        public string EmployeeId { get; set; }
        public int? DocumentId { get; set; }
        public string PositionName { get; set; }
        public int? Status { get; set; }
        public string StatusDescription { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}