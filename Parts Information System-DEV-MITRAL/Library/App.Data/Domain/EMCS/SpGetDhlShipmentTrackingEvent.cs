namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class SpGetDhlShipmentTrackingEvent
    {
        public string EventDate { get; set; }
        public string EventTime { get; set; }
        public string EventDesc { get; set; }
        public string SvcAreaDesc { get; set; }
    }
}
