using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW.Request
{
    public class InvoiceWarehouseFilterRequest : BaseFilterRequest
    {
        public string InvoiceDateFrom { get; set; }
        public string InvoiceDateTo { get; set; }
        public string AmountFrom { get; set; }
        public string AmountTo { get; set; }
        public string SortBy { get; set; }
        public int[] StatusIds { get; set; }
        public int RateId { get; set; }
        public string UserRole { get; set; }
        public string UserID { get; set; }
        public bool IsCounter { get; set; } = false;
        public int BatchID { get; set; }
    }
}
