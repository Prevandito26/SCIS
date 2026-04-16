using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class Search
    {
        public string value { get; set; }
        public bool regex { get; set; }
    }

    public class Filter
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class Order
    {
        public int column { get; set; }
        public string dir { get; set; }
    }

    public class Column
    {
        public string data { get; set; }
        public string name { get; set; }
        public string value { get; set; }
        public bool searchable { get; set; }
        public bool orderable { get; set; }
        public Search search { get; set; }
    }

    public class DatatableRequestModel
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public Filter[] filters { get; set; }
        public Search search { get; set; }
        public Column[] columns { get; set; }
        public Order[] orders { get; set; }
    }
}