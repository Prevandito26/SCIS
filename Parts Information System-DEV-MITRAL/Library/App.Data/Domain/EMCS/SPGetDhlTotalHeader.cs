namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class SPGetDhlTotalHeader
    {
        public decimal TotalUnitPrice { get; set; }
        public int TotalQuantity { get; set; }
        public string Currency { get; set; }
        public string IncoTerm { get; set; }
        public string Category { get; set; }
        public string CategoriItem { get; set; }
    }
}
