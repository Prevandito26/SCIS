using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Spatial;
namespace App.Data.Domain
{
    [Table("dbo.PRHeader")]

    public class PRHeaderDB
    {
        [Key]
        [Required]
        public long Id { get; set; }
        [StringLength(500)]
        public string PrNumber { get; set; }
        [StringLength(500)]
        public string HeaderNote { get; set; }
        [StringLength(500)]
        public string PrType { get; set; }
        [StringLength(500)]
        public string PrNumberSAP { get; set; }
        [StringLength(500)]
        public string CustomerDataActivity { get; set; }
        [StringLength(500)]
        public string PlantID { get; set; }
        [StringLength(500)]
        public string IFRS16ContractNumber { get; set; }
        [StringLength(500)]
        public string PRDescription { get; set; }
        [StringLength(500)]
        public string PRPurpose { get; set; }
        [StringLength(500)]
        public string DeliveryAddress { get; set; }
        [StringLength(500)]
        public string TotalLine { get; set; }
        public DateTime? RequestDate { get; set; }
        [StringLength(500)]
        public string SNEmployee { get; set; }
        [StringLength(500)]
        public string RequestName { get; set; }
        [StringLength(500)]
        public string Email { get; set; }
        [StringLength(500)]
        public string DepartementBranch { get; set; }
        [StringLength(500)]
        public string BusinessArea { get; set; }
        [StringLength(500)]
        public string NoteForInternal { get; set; }
        [StringLength(500)]
        public string NoteForVendor { get; set; }
        [StringLength(500)]
        public string StorageLocation { get; set; }
        [StringLength(500)]
        public string Attactement { get; set; }
        [StringLength(500)]
        public string ApprovalStatus { get; set; }
        [StringLength(500)]
        public string UploadedFilename { get; set; }
        [StringLength(500)]
        public string SAPError { get; set; }
        [StringLength(500)]
        public string TotalAmount { get; set; }
        public DateTime? LastApprovalDate { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
        [StringLength(500)]
        public string EUSNEmployee { get; set; }
        [StringLength(500)]
        public string EURequestName { get; set; }
        [StringLength(500)]
        public string EUEmail { get; set; }
        [StringLength(500)]
        public string EUDepartementBranch { get; set; }
        [StringLength(500)]
        public string EUBusinessArea { get; set; }
        [StringLength(500)]
        public string GLAccount { get; set; }

        public int? isReviseAmount { get; set; }

        public int? isModify { get; set; }

        public string LogCAP { get; set; }
    }
}
