using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class InvoiceFilesViewModel
    {
        public int FilesId { get; set; }
        public int Type { get; set; }
        public string FilesName { get; set; }
        public int FilesStatus { get; set; }
    }
}