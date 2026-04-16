namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    public class SpShipmentDhlList
    {
        public long Id { get; set; }
        public string AwbNo { get; set; }
        public string ConsigneeName { get; set; }
        public DateTime BookingDate { get; set; }
        public string StatusViewByUser { get; set; }
    }
}
