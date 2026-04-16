using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace App.Web.Models.EMCS
{
    public class DHLFormModel
    {
        public RateRequestForm RateRequestForm { get; set; }
        public RateResponse RateResponse { get; set; }
        public ShipmentRequestForm ShipmentRequestForm { get; set; }
        public ShipmentResponse ShipmentResponse { get; set; }
    }

    //----------- Rate Request --------------------------------
    public class RateRequestForm
    {
        public RateRequest RateRequest { get; set; }
    }

    public struct RateRequest
    {
        public string ClientDetails;
        public RequestedShipment RequestedShipment;
    }

    public struct RequestedShipment
    {
        public string DropOffType;
        public string ShipTimestamp;
        public string UnitOfMeasurement;
        public string Content;
        public string PaymentInfo;
        public string NextBusinessDay;
        public string Account;
        public Ship Ship;
        public Packages Packages;
    }

    public struct Packages
    {
        public List<RequestedPackage> RequestedPackages;
    }

    public struct RequestedPackage
    {
        [JsonProperty(PropertyName = "@number")]
        public int number;
        public Weight Weight;
        public Dimensions Dimensions;
    }

    public struct Weight
    {
        public int Value;
    }

    public struct Dimensions
    {
        public int Length;
        public int Width;
        public int Height;
    }

    public struct Ship
    {
        public Shipper Shipper;
        public Recipient Recipient;
    }

    public struct Shipper
    {
        public string City;
        public string PostalCode;
        public string CountryCode;
    }

    public struct Recipient
    {
        public string City;
        public string PostalCode;
        public string CountryCode;
    }


    //----------- Rate Response --------------------------------
    public class RateResponse
    {
        public List<Provider> Provider { get; set; }
    }

    public class Provider
    {
        [JsonProperty("@code")]
        public string Code { get; set; }
        public List<Notification> Notification { get; set; }
        public List<Service> Service { get; set; }
    }

    public class Notification
    {
        [JsonProperty("@code")]
        public string Code { get; set; }
        public object Message { get; set; }
    }

    public class Service
    {
        [JsonProperty("@type")]
        public string Type { get; set; }
        public TotalNet TotalNet { get; set; }
        public Charges Charges { get; set; }
        public DateTime DeliveryTime { get; set; }
        public DateTime CutoffTime { get; set; }
        public string NextBusinessDayInd { get; set; }
    }

    public class TotalNet
    {
        public string Currency { get; set; }
        public double Amount { get; set; }
    }

    public class Charges
    {
        public string Currency { get; set; }
        public List<Charge> Charge { get; set; }
    }

    public class Charge
    {
        public string ChargeType { get; set; }
        public double ChargeAmount { get; set; }
        public string ChargeCode { get; set; }
    }


    //------------- Shipment Request Form -----------------------
    public class ShipmentRequestForm
    {
        public ShipmentRequest ShipmentRequest { get; set; }
    }

    public struct ShipmentRequest
    {
        [JsonProperty(PropertyName = "RequestedShipment")]
        public RequestedShipmentShip RequestedShipment;
    }

    public struct RequestedShipmentShip
    {
        public ShipmentInfo ShipmentInfo;
        public string ShipTimestamp;
        public string PickupLocationCloseTime;
        public string SpecialPickupInstruction;
        public string PickupLocation;
        public string PaymentInfo;
        public InternationalDetail InternationalDetail;
        [JsonProperty(PropertyName = "Ship")]
        public ShipShipment Ship;
        [JsonProperty(PropertyName = "Packages")]
        public PackagesShipment Packages;
    }

    public class ShipmentInfo
    {
        public string DropOffType;
        public string ServiceType;
        public string Account;
        public string Currency;
        public string UnitOfMeasurement;
        public int PackagesCount;
        public string LabelType;
        public string LabelTemplate;
    }

    public class InternationalDetail
    {
        public Commodities Commodities;
        public string Content;
    }

    public class Commodities
    {
        public string Description;
    }

    public class ShipShipment
    {
        [JsonProperty(PropertyName = "Shipper")]
        public ShipperShipment Shipper;
        [JsonProperty(PropertyName = "Recipient")]
        public RecipientShipment Recipient;
    }

    public class ShipperShipment
    {
        public Contact Contact;
        public Address Address;
    }

    public class RecipientShipment
    {
        public Contact Contact;
        public Address Address;
    }

    public class Contact
    {
        public string PersonName;
        public string CompanyName;
        public string PhoneNumber;
        public string EmailAddress;
    }

    public class Address
    {
        public string StreetLines;
        public string City;
        public string PostalCode;
        public string CountryCode;
    }

    public class PackagesShipment
    {
        [JsonProperty(PropertyName = "RequestedPackages")]
        public List<RequestedPackageShipment> RequestedPackages;
    }

    public class RequestedPackageShipment
    {
        [JsonProperty("@number")]
        public int Number;
        public int InsuredValue;
        public int Weight;
        public Dimensions Dimensions;
        public string CustomerReferences;
    }


    //------------- Shipment Response -----------------------
    public class ShipmentResponse
    {
        [JsonProperty("Notification")]
        public List<NotificationResponse> Notification { get; set; }
        public PackagesResult PackagesResult { get; set; }
        public List<LabelImage> LabelImage { get; set; }
        public int ShipmentIdentificationNumber { get; set; }
        public string DispatchConfirmationNumber { get; set; }
    }

    public class LabelImage
    {
        public string LabelImageFormat { get; set; }
        public string GraphicImage { get; set; }
    }

    public class PackagesResult
    {
        public List<PackageResult> PackageResult { get; set; }
    }

    public class PackageResult
    {
        [JsonProperty("@number")]
        public string Number { get; set; }
        public string TrackingNumber { get; set; }
    }

    public class NotificationResponse
    {
        [JsonProperty("@code")]
        public string Code { get; set; }
        public object Message { get; set; }
    }

}