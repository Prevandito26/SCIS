namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    public class SpGetDhlShipmentItemList
    {
        public long Id { get; set; }
        public string CiplNo { get; set; }
        public string CaseNumber { get; set; }
        public int Qty { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Volume { get; set; }
        public decimal Weight { get; set; }
        public decimal Insured { get; set; }
        public string CustReferences { get; set; }

    }
}
