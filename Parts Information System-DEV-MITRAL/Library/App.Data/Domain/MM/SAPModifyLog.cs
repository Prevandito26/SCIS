using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using App.Data.Domain.SAP;
using System.Web.UI.WebControls.WebParts;
namespace App.Data.Domain.MM
{
    [Table("dbo.SAPModifyLog")]
    public class SAPModifyLog
    {
        [Key]
        [Required]
        public long ModifyId{ get; set; }
        public long MarcId { get; set; }
        public string ModifyApprover { get; set; }
        public string ModifyRequestor { get; set; }
        public DateTime RequestedDated { get; set; }
        public string ModifyReason { get; set; }
        public DateTime? ApprovedDated { get; set; }
        public string WorkflowStatus { get; set; }
        public long WorkflowStatusCode { get; set; }
        public string MATNR { get; set; }
        public string BWKEY { get; set; }
        public string ValuationClass { get; set; }
        public string UOM { get; set; }
        public string MaterialDescription { get; set; }
        public string MaterialGroup { get; set; }
      
        
    }
}
