namespace App.Web.Models.InvoiceWarehouse
{
    public class FilesStatusHistoryViewModel
    {
        public int FilesStatusHistoryId { get; set; }
        public string EmployeeId { get; set; }
        public int? FilesId { get; set; }
        public string PositionName { get; set; }
        public int? Status { get; set; }
        public string Description { get; set; }
    }
}