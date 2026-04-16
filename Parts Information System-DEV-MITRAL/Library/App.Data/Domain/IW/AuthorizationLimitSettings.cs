using App.Data.Domain.POST;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.IW
{
    [Table("dbo.AuthorizationLimitSettings")]
    public partial class AuthorizationLimitSettings
    {
        public int ID { get; set; }
        public decimal? StartAmount { get; set; }
        public decimal? EndAmount { get; set; }
        public int Type { get; set; }
        public string EmployeeId { get; set; }
        public string Position { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
