using System.Collections.Generic;

namespace App.Data.DTO.IW
{
    public class DashboardDataDto
    {
        public List<DashboardDataItemDto> NumberOfInvoice { get; set; }
        public List<DashboardDataItemDto> NumberOfInvoiceThousands { get; set; }
        public List<DashboardDataItemDto> LinesInvoiceCompleted { get; set; }
        public List<DashboardDataItemDto> LinesInvoiceSubmitToFinance { get; set; }
        public List<DashboardDataItemDto> PieInvoiceCompleted { get; set; }
        public decimal TotalNumberOfInvoice { get; set; }
        public decimal TotalNumberOfInvoiceThousands { get; set; }
    }

    public class DashboardDataItemDto
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public string ShortValue { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
    }

}