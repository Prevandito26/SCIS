using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace App.Web.Models.InvoiceWarehouse
{
    public class BaseResponseViewModel
    {
        public HttpStatusCode Code { get; set; } = HttpStatusCode.OK;
        public string Status { get; set; } = "Success";
        public string Messages { get; set; }
        public object Data { get; set; }
    }
}