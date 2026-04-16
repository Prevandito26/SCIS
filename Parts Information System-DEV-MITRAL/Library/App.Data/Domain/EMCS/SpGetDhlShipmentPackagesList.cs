namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    public class SpGetDhlShipmentPackagesList
    {
        public long Number { get; set; }
        public decimal InsuredValue { get; set; }
        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string CustomerReferences { get; set; }
        public string CiplNumber { get; set; }
        public string CaseNumber { get; set; }
    }
}
