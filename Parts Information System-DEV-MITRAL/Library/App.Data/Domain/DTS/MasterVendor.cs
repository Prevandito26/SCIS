using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain
{
    [Table("dbo.MasterVendor")]
    public class MasterVendor
    {
        public long Id { get; set; }

        [StringLength(255)] public string VendorName { get; set; }

        [StringLength(50)] public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }
        public bool? IsActive { get; set; }
        public string PicName { get; set; }
        public string PicContact { get; set; }
        public string PicEmail { get; set; }
    }
}