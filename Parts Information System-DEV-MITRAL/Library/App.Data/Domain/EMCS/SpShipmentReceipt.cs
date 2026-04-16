using System;

namespace App.Data.Domain.EMCS
{
    public class SpShipmentReceipt
    {
        public string ShipperCompany { get; set; }
        public string ShipperPerson { get; set; }
        public string ShipperAddress { get; set; }
        public string ShipperPostalCode { get; set; }
        public string ShipperCity { get; set; }
        public string ShipperCountry { get; set; }
        public string ShipperPhone { get; set; }
        public string ShipperEmail { get; set; }
        public string ReceipentCompany { get; set; }
        public string ReceipentPerson { get; set; }
        public string ReceipentAddress { get; set; }
        public string ReceipentPostalCode { get; set; }
        public string ReceipentCity { get; set; }
        public string ReceipentCountry { get; set; }
        public string ReceipentPhone { get; set; }
        public string ReceipentEmail { get; set; }
        public DateTime ShipmentDate { get; set; }
        public string WaybillNumber { get; set; }
        public string ServiceType { get; set; }
        public string YourOwnPackages { get; set; }
        public int NumberOfPiece { get; set; }
        public decimal Weight { get; set; }
        public decimal Dimensional { get; set; }
        public decimal Chargeable { get; set; }
        public decimal Insured { get; set; }
        public string TermsOfTrade { get; set; }
        public decimal DeclaredValue { get; set; }
        public string DutiesTaxes { get; set; }
        public string Dutiable { get; set; }
        public string EstimatedDelDate { get; set; }
        public string PromoCode { get; set; }
        public string PaymentType { get; set; }
        public string BillingAccount { get; set; }
        public string Duties { get; set; }
        public decimal ChargeAmount { get; set; }
        public string SpecialService { get; set; }
        public string Reference { get; set; }
        public string PickupRef { get; set; }
        public string DescriptionContens { get; set; }
    }
}
