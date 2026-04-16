using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace App.Data.Domain.EMCS
{
    public class DHL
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
        public string RegistrationNumberCode { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegistrationNumberCountryCode { get; set; }
        public string RecipientPersonName { get; set; }
        public string RecipientCompanyName { get; set; }
        public string RecipientPhoneNumber { get; set; }
        public string RecipientEmailAddress { get; set; }
        public string RecipientStreetLines { get; set; }
        public string RecipientCity { get; set; }
        public string RecipientPostalCode { get; set; }
        public string RecipientCountryCode { get; set; }
        public string PICPersonName { get; set; }
        public string PICPhoneNumber { get; set; }
        public string PICEmailAddress { get; set; }
        public string PICStreetLines { get; set; }
        public List<RequestedPackagePrm> RequestedPackages { get; set; }
        public string ServiceType { get; set; }
        public string Currency { get; set; }
        public int PackagesCount { get; set; }
        public int PackagesQty { get; set; }
        public double PackagesPrice { get; set; }
        public string LabelType { get; set; }
        public string LabelTemplate { get; set; }
        public string PickupLocationCloseTime { get; set; }
        public string SpecialPickupInstruction { get; set; }
        public string PickupLocation { get; set; }
        public string CommoditiesDescription { get; set; }
        public string CommoditiesCountryOfManufacture { get; set; }
        public int CommoditiesQuantity { get; set; }
        public double CommoditiesUnitPrice { get; set; }
        public double CommoditiesCustomsValue { get; set; }
        public string CommoditiesContent { get; set; }
        public Int64 DHLShipmentID { get; set; }
        public string LevelOfDetails { get; set; }
        public string PiecesEnabled { get; set; }
        public string MessageReference { get; set; }
        public string MessageTime { get; set; }
        public string AWBNumber { get; set; }
        public string[] Referrence { get; set; }
        public Int64 DHLTrackingShipmentID { get; set; }
        public double TotalNet { get; set; }
        public List<ServiceChargesPrm> ServiceCharges { get; set; }
        public string DeliveryTime { get; set; }
        public string CutoffTime { get; set; }
        public string TrackingStat { get; set; }
        public Int64 DHLLogRequestID { get; set; }
    }

    public class RequestedPackagePrm
    {
        [JsonProperty(PropertyName = "@number")]
        public int Number { get; set; }
        public decimal InsuredValue { get; set; }
        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string CustomerReferences { get; set; }
        public string CiplNumber { get; set; }
        public string CaseNumber { get; set; }
    }

    public class ServiceChargesPrm
    {
        public string ChargeCode { get; set; }
        public string ChargeType { get; set; }
        public double ChargeAmount { get; set; }
    }
}
