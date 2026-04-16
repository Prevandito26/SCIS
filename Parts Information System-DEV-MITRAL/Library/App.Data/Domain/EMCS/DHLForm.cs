using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace App.Data.Domain.EMCS
{
    public class DHLForm
    {
        public RateRequestForm RateRequestForm { get; set; }
        public RateResponse RateResponse { get; set; }
        public ShipmentRequestForm ShipmentRequestForm { get; set; }
        public ShipmentResponse ShipmentResponse { get; set; }
        public TrackShipmentRequestForm trackShipmentRequest { get; set; }
        public TrackShipmentRequestResponse trackShipmentRequestResponse { get; set; }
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
        public decimal Value;
    }

    public struct Dimensions
    {
        public decimal Length;
        public decimal Width;
        public decimal Height;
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

        [JsonConverter(typeof(SingleValueArrayConverter<Service>))]
        public List<Service> Service { get; set; }
    }

    public class Notification
    {
        [JsonProperty("@code")]
        public string Code { get; set; }
        public string Message { get; set; }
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
        public string CountryOfManufacture;
        public int Quantity;
        public double UnitPrice;
        public double CustomsValue;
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
        public RegistrationNumbers RegistrationNumbers;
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

    public class RegistrationNumbers
    {
        public List<RegistrationNumber> RegistrationNumber;
    }

    public class RegistrationNumber
    {
        public string NumberTypeCode;
        public string Number;
        public string NumberIssuerCountryCode;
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
        public decimal InsuredValue;
        public decimal Weight;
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
        public string ShipmentIdentificationNumber { get; set; }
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
        public string Message { get; set; }
    }

    //----------- Track Shipment Request ----------------------
    public class TrackShipmentRequestForm
    {
        public TrackShipmentRequest trackShipmentRequest { get; set; }
    }

    public class TrackShipmentRequest
    {
        public TrackingRequest trackingRequest { get; set; }
    }

    public class TrackingRequest
    {
        [JsonProperty(PropertyName = "TrackingRequest")]
        public TrackingRequest2 TrackingRequest2 { get; set; }
    }

    public class TrackingRequest2
    {
        public Request Request { get; set; }
        public AWBNumber AWBNumber { get; set; }
        public string LevelOfDetails { get; set; }
        public string PiecesEnabled { get; set; }
    }

    public class Request
    {
        public ServiceHeader ServiceHeader { get; set; }
    }

    public class AWBNumber
    {
        public string ArrayOfAWBNumberItem { get; set; }
    }

    public class ServiceHeader
    {
        public string MessageTime { get; set; }
        public string MessageReference { get; set; }
    }


    //----------- Track Shipment Response --------------------
    public class TrackShipmentRequestResponse
    {
        public TrackingResponse trackingResponse { get; set; }
    }

    public class TrackingResponse
    {
        [JsonProperty(PropertyName = "TrackingResponse")]
        public TrackingResponse2 TrackingResponse2 { get; set; }
    }

    public class TrackingResponse2
    {
        public Response Response { get; set; }
        public AWBInfo AWBInfo { get; set; }
    }

    public class AWBInfo
    {
        public ArrayOfAWBInfoItem ArrayOfAWBInfoItem { get; set; }
    }

    public class ArrayOfAWBInfoItem
    {
        public string AWBNumber { get; set; }
        public Status Status { get; set; }

        [JsonProperty(PropertyName = "ShipmentInfo")]
        public ShipmentInfoTrackResponse ShipmentInfo { get; set; }
        public Pieces Pieces { get; set; }
    }

    public class Pieces
    {
        public PieceInfo PieceInfo { get; set; }
    }

    public class PieceInfo
    {
        [JsonConverter(typeof(SingleValueArrayConverter<ArrayOfPieceInfoItem>))]
        public List<ArrayOfPieceInfoItem> ArrayOfPieceInfoItem { get; set; }
    }

    public class ArrayOfPieceInfoItem
    {
        public PieceDetails PieceDetails { get; set; }
        public PieceEvent PieceEvent { get; set; }
    }

    public class PieceDetails
    {
        public string AWBNumber { get; set; }
        public string LicensePlate { get; set; }
        public int PieceNumber { get; set; }
        public decimal Depth { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string PackageType { get; set; }
        public decimal DimWeight { get; set; }
        public string WeightUnit { get; set; }
    }

    public class PieceEvent
    {
        [JsonConverter(typeof(SingleValueArrayConverter<ArrayOfPieceEventItem>))]
        public List<ArrayOfPieceEventItem> ArrayOfPieceEventItem { get; set; }
    }

    public class ArrayOfPieceEventItem
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public ServiceEvent ServiceEvent { get; set; }
        public ServiceArea ServiceArea { get; set; }
        public ShipperReference ShipperReference { get; set; }
        public string Signatory { get; set; }
    }

    public class ServiceEvent
    {
        public string EventCode { get; set; }
        public string Description { get; set; }
    }

    public class ServiceArea
    {
        public string ServiceAreaCode { get; set; }
        public string Description { get; set; }
    }

    public class ShipmentInfoTrackResponse
    {
        public OriginServiceArea OriginServiceArea { get; set; }
        public DestinationServiceArea DestinationServiceArea { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public DateTime ShipmentDate { get; set; }
        public int Pieces { get; set; }
        public decimal Weight { get; set; }
        public string WeightUnit { get; set; }
        public string ServiceType { get; set; }
        public string ShipmentDescription { get; set; }

        [JsonProperty(PropertyName = "Shipper")]
        public ShipperTrackResponse Shipper { get; set; }
        public Consignee Consignee { get; set; }
        public ShipmentEvent ShipmentEvent { get; set; }
        public ShipperReference ShipperReference { get; set; }
    }

    public class ShipmentEvent
    {
        [JsonConverter(typeof(SingleValueArrayConverter<ArrayOfShipmentEventItem>))]
        public List<ArrayOfShipmentEventItem> ArrayOfShipmentEventItem { get; set; }
    }

    public class ArrayOfShipmentEventItem
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public ServiceEvent ServiceEvent { get; set; }
        public ServiceArea ServiceArea { get; set; }
        public string Signatory { get; set; }
    }

    public class ShipperReference
    {
        public string ReferenceID { get; set; }
    }

    public class Consignee
    {
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class ShipperTrackResponse
    {
        public string City { get; set; }
        public string Suburb { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class DestinationServiceArea
    {
        public string ServiceAreaCode { get; set; }
        public string Description { get; set; }
        public string FacilityCode { get; set; }
    }

    public class OriginServiceArea
    {
        public string ServiceAreaCode { get; set; }
        public string Description { get; set; }
    }

    public class Status
    {
        public string ActionStatus { get; set; }
        public Condition Condition { get; set; }
    }

    public class ArrayOfConditionItem
    {
        public int ConditionCode { get; set; }
        public string ConditionData { get; set; }
    }

    public class Condition
    {
        public ArrayOfConditionItem ArrayOfConditionItem { get; set; }
    }

    public class Response
    {
        [JsonProperty(PropertyName = "ServiceHeader")]
        public ServiceHeader2 ServiceHeader2 { get; set; }
    }

    public class ServiceHeader2
    {
        public DateTime MessageTime { get; set; }
        public string MessageReference { get; set; }
        public string LanguageCode { get; set; }
        public string LanguageScriptCode { get; set; }
        public string ServiceInvocationID { get; set; }
    }


}
