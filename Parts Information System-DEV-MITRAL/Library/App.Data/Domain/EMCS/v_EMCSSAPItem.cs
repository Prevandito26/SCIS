using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.EMCS
{
    public class v_EMCSSAPItem
    {
        public long ID { get; set; }
        public long IdCl { get; set; }
        public long IdCipl { get; set; }
        public long IdCiplItem { get; set; }
        public string CiplNo { get; set; }
        public string IdNo { get; set; }
        public string Ccr { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? SubmitDate { get; set; }
        public DateTime? CiplApproveDate { get; set; }
        public string DescriptionOfGoods { get; set; }
        public string Category { get; set; }
        public string CategoryItem { get; set; }
        public string ExportType { get; set; }
        public string pe_rr_r_e { get; set; }
        public string Remarks { get; set; }
        public string PICName { get; set; }
        public string PICApprover { get; set; }
        public string PICDepartment { get; set; }
        public string PICBranch { get; set; }
        public string EdiNo { get; set; }
        public DateTime? EdiDate { get; set; }
        public string RGNo { get; set; }
        public DateTime? RGDate { get; set; }
        public string RGApproverName { get; set; }
        public DateTime? RGApproverDate { get; set; }
        public string ClNo { get; set; }
        public DateTime? CLDate { get; set; }
        public string CLApproverName { get; set; }
        public DateTime? CLApproverDate { get; set; }
        public string SsNo { get; set; }
        public DateTime? SSdate { get; set; }
        public string SlNo { get; set; }
        public DateTime SIDate { get; set; }
        public DateTime? EstimatedETD { get; set; }
        public DateTime? EstimatedETA { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneeCountry { get; set; }
        public string ConsigneePic { get; set; }
        public string ConsigneeEmail { get; set; }
        public string ConsigneeTelephone { get; set; }
        public string ConsigneeFax { get; set; }
        public string NotifyName { get; set; }
        public string NotifyAddress { get; set; }
        public string NotifyCountry { get; set; }
        public string NotifyPic { get; set; }
        public string NotifyEmail { get; set; }
        public string NotifyTelephone { get; set; }
        public string NotifyFax { get; set; }
        public string SoldToName { get; set; }
        public string SoldToAddress { get; set; }
        public string SoldToCountry { get; set; }
        public string SoldToPic { get; set; }
        public string SoldToEmail { get; set; }
        public string SoldToTelephone { get; set; }
        public string SoldToFax { get; set; }
        public string PortOfLoading { get; set; }
        public string PortOfDestination { get; set; }
        public string ShippingMethod { get; set; }
        public string ShippingTerms { get; set; }
        public string CargoType { get; set; }
        public string FCLCNTR { get; set; }
        public string FCLSEAL { get; set; }
        public string FCLType { get; set; }
        public decimal Quantity { get; set; }
        public string Uom { get; set; }
        public string Colly { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal Volume { get; set; }
        public string Currency { get; set; }
        public string WONumber { get; set; }
        public string PartNumber { get; set; }
        public string ExportSCInvoiceNumber { get; set; }
        public string ExportSCInvoiceCurrency { get; set; }
        public string ExportSCInvoiceTotalService { get; set; }
        public string ConsigneeInvoiceNumber { get; set; }
        public string ConsigneeCurrency { get; set; }
        public string ConsigneeTotalValue { get; set; }
        public string ConsigneeBalance { get; set; }
    }
}
