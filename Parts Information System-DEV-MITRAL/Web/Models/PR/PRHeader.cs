using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace App.Web.Models.PR
{
    public class PRHeader
    {
        public long Id { get; set; } 
        public string PrNumber { get; set; }
        public string HeaderNote { get; set; }
        public string PrType { get; set; }
        public string PrNumberSAP { get; set; }
        public string CustomerDataActivity { get; set; }
        public string PlantID { get; set; }
        public string IFRS16ContractNumber { get; set; }
        public string PRDescription { get; set; }
        public string PRPurpose { get; set; }
        public string DeliveryAddress { get; set; }
        public string TotalLine { get; set; }
        public string RequestDate { get; set; }
        public string SNEmployee { get; set; }
        public string RequestName { get; set; }
        public string Email { get; set; }
        public string DepartementBranch { get; set; }
        public string BusinessArea { get; set; }
        public string NoteForInternal { get; set; }
        public string NoteForVendor { get; set; }
        public string StorageLocation { get; set; }
        public string Attactement { get; set; }
        public string ApprovalStatus { get; set; }
        public string TotalAmount { get; set; }
    }
}
