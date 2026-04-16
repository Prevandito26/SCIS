using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class RespondModel<T>
    {
        public int draw { get; set; }
        public int recordsTotal { get; set; }
        public int recordsFiltered { get; set; }
        public List<T> data { get; set; }
    }
}