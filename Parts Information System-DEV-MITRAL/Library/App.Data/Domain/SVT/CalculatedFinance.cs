namespace App.Data.Domain
{

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    public class CalculatedFinance
    {
       
        public string VendorId { get; set; }
        public int Usage { get; set; }
        public int TotalTrx { get; set; }
    }
}