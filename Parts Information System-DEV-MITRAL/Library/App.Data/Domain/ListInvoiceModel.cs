using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain
{
    public class ListInvoiceModel
    {
        public string InvoiceNumber { get; set; }
    }
    public class ListInvoiceModelParam
    {
        public DataTable dt { get; set; }
    }
}
