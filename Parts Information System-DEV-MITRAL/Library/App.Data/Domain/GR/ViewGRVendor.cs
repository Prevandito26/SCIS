using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.GR
{
    [Table("dbo.ViewGRVendor")]
    public class ViewGRVendor
    {
        [Key]
        [Required]
        public string VendorId { get; set; }
        public string VendorName { get; set; }
    }
}
