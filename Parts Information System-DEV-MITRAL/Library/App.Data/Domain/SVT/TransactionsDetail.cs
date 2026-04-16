namespace App.Data.Domain
{

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.TransactionDetail")]
    public class TransactionDetail
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string VendorId { get; set; }
        public string CompanyCode { get; set; }
        public string BusinessArea { get; set; }
        public string DocumentNumber { get; set; }
        public string ClearingDocument { get; set; }
        public DateTime Date { get; set; }
        public string Text { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Vendors Vendor { get; set; }
        public Branch Branch{ get; set; }

    }
}
