namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class SpGetDhlRateList
    {
        public long Id { get; set; }
        public string ServiceType { get; set; }
        public string ChargeCode { get; set; }
        public string ChargeType { get; set; }
        public decimal ChargeAmount { get; set; }
    }
}
