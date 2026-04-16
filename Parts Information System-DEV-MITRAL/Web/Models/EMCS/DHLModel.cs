using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace App.Web.Models.EMCS
{
    public class DHLModel
    {
        public string ClientDetails { get; set; }
        public string DropOffType { get; set; }
        public string ShipTimestamp { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string Content { get; set; }
        public string PaymentInfo { get; set; }
        public string NextBusinessDay { get; set; }
        public string Account { get; set; }
        public string ShipperPersonName { get; set; }
        public string ShipperCompanyName { get; set; }
        public string ShipperPhoneNumber { get; set; }
        public string ShipperEmailAddress { get; set; }
        public string ShipperStreetLines { get; set; }
        public string ShipperCity { get; set; }
        public string ShipperPostalCode { get; set; }
        public string ShipperCountryCode { get; set; }
        public string RecipientPersonName { get; set; }
        public string RecipientCompanyName { get; set; }
        public string RecipientPhoneNumber { get; set; }
        public string RecipientEmailAddress { get; set; }
        public string RecipientStreetLines { get; set; }
        public string RecipientCity { get; set; }
        public string RecipientPostalCode { get; set; }
        public string RecipientCountryCode { get; set; }
        public List<RequestedPackagePrm> RequestedPackages { get; set; }
        public string ServiceType { get; set; }
        public string Currency { get; set; }
        public int PackagesCount { get; set; }
        public string LabelType { get; set; }
        public string LabelTemplate { get; set; }
        public string PickupLocationCloseTime { get; set; }
        public string SpecialPickupInstruction { get; set; }
        public string PickupLocation { get; set; }
        public string CommoditiesDescription { get; set; }
        public string CommoditiesContent { get; set; }
    }

    public class RequestedPackagePrm
    {
        [JsonProperty(PropertyName = "@number")]
        public int Number { get; set; }
        public int InsuredValue { get; set; }
        public int Weight { get; set; }
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string CustomerReferences { get; set; }
    }
}