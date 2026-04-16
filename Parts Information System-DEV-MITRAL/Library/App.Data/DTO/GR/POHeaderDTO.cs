using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class POHeaderDTO
    {
        public long Id { get; set; }
        public long IdPO { get; set; }
        public long IdRequest { get; set; }
        public string PO_Number { get; set; }
        public string PO_Date { get; set; }
        public string DeliveryDate { get; set; }
        public string PO_STATUS { get; set; }
        public string Shipment { get; set; }
        public string InvPostingDate { get; set; }
        public string GRDate { get; set; }
        public string DeliveryDocDate { get; set; }
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorNpwp { get; set; }
        public string Currency { get; set; }
        public string TermOfPayment { get; set; }
        public string SubTotal { get; set; }
        public string SubTotalTax10 { get; set; }
        public string PICName { get; set; }
        public string PICEmail { get; set; }
        public DateTime? PO_ReceiptDate { get; set; }
        public DateTime? PO_ReleaseDate { get; set; }
        public DateTime? PO_ConfirmedDate { get; set; }
        public DateTime? PO_ProcessedDate { get; set; }
        public DateTime? PO_DeliveryDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string POLineItem { get; set; }
        public string PurchasingGroup { get; set; }
        public string POType { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public string RevNo { get; set; }
        public string suratketerangantidakpotongpajak { get; set; }
        public string PurchasingDocType { get; set; }
        public string CreateBySAP { get; set; }
        public string PurchOrganization { get; set; }
        public string CompanyCode { get; set; }
        public string ADDRNUMBER { get; set; }
        public string RequestorSAP { get; set; }
        public string PR_Branch { get; set; }
        public double? PerformanceReview { get; set; }
        public string IsGR { get; set; }


        // start zenitlaena 2601282103 
        public int TotalRecords { get; set; }
        public int TotalFilteredRecords { get; set; }
        // end zenitlaena 2601282103

        //public int? FlowProcessStatusID { get; set; }
        //public string Status_PO { get; set; }
        //public string Confirmation { get; set; }
        //public DateTime? Confirmation_Date { get; set; }
        //public string Processing { get; set; }
        //public DateTime? Processing_Date { get; set; }
        //public string Delivering { get; set; }
        //public DateTime? Delivering_Date { get; set; }
        //public int CountHasUploadedBAST { get; set; }
        //public int CountNotUploadedBAST { get; set; }
        //public string GRPosting_Date { get; set; }
        //public string Delivery_Doc_Date { get; set; }
        //public int TotalNotGR { get; set; }
        //public int TotalHasGR { get; set; }
    }
}
