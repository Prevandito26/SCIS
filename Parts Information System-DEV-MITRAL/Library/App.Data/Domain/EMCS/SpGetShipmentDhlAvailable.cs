namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class SpGetShipmentDhlAvailable
    {
        [Key]
        public long Id { get; set; }
        public string CiplNo { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneeCountry { get; set; }
        public string ConsigneeTelephone { get; set; }
        public string ConsigneePic { get; set; }
        public string ConsigneeEmail { get; set; }
    }
}
