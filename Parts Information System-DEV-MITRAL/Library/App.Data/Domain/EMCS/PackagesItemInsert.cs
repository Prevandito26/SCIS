namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class PackagesItemInsert
    {
        [Key]
        public long Id { get; set; }
        public decimal? PackagesInsured { get; set; } /*ID REFERENCE*/
        public string CustReferences { get; set; }
    }
}
