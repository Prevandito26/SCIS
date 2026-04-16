using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.POST
{
    [Table("dbo.LogUser")]
    public class LogUser
    {
        [Key] public long LogUserId { get; set; }
        public string UserId { get; set; }
        public string Role { get; set; }
        public string UserType { get; set; }
        public string Sid { get; set; }
        public string Saspxauth { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string PONO { get; set; }
    }
    
}