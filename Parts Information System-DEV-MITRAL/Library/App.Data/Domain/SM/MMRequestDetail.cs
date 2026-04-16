using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain
{
    [Table("dbo.MMRequestDetail")]

    public class MMRequestDetail
    {
        [Key]
        [Required]
        public long ID { get; set; }
       public string RequestNumber { get; set; }
        public string ItemCategoryGroup{ get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string MMType { get; set; }
        public string AuthorizationGroup { get; set; }
        public string DistrChanel { get; set; }
        public string UOM { get; set; }
        public string TaxData { get; set; }
        public string Extend { get; set; }
        public string FileNames { get; set; }
        public string FileUrl { get; set; }
    }
}
