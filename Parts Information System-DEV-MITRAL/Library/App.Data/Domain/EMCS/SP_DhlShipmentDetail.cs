using System;

namespace App.Data.Domain.EMCS
{
    public class SPDhlShipmentDetail
    {
        public long Id { get; set; }
        public string PaymentInfo { get; set; }
        public string Account { get; set; }
        public string Currency { get; set; }
        public int PackagesCount { get; set; }
        public DateTime? ShipTimestamp { get; set; }
        public string PickupLocation { get; set; }
        public string PickupLocTime { get; set; }
        public string SpcPickupInstruction { get; set; }
        public string CommoditiesDesc { get; set; }
        public string IdentifyNumber { get; set; }
        public string ConfirmationNumber { get; set; }
        public int PackagesQty { get; set; }
        public decimal PackagesPrice { get; set; }
        public string AccountText { get; set; }
    }
}
